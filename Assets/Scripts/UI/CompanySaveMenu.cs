// Added by the VoreWar mercenary-company conversion fork.
// 2026-12-04: Replace save pagination with a virtualized scrollable list.
// 2026-11-13: Prepare the empty save browser at startup without reading save files.
// 2026-11-13: Keep save-selection controls stable and outline the selected entry.
// 2026-11-06: Load summary catalogs in the background and reuse them while paging/hovering.
// 2026-11-05: Ellipsize long save-list captions while preserving full preview details (spec 38 phase C).
// 2026-11-03: Unified named Save/Load browser, progress previews, confirmations and Ironman controls (spec 19).
// See CHANGES.md and License.txt for GPL-3.0 terms; inherited notices remain applicable.
using System;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

internal sealed class CompanySaveMenu : MonoBehaviour
{
    static CompanySaveMenu instance;
    internal static bool IsVisible => instance != null && instance.window != null && instance.window.activeSelf;
    GameObject window, panel;
    CompanyCampaignView view;
    List<CompanySaveSlots.Entry> entries;
    CompanySaveSlots.Entry selected;
    readonly Dictionary<string, GameObject> selectionFrames = new Dictionary<string, GameObject>();
    Text preview, status;
    InputField nameField;
    string saveName = "Manual save";
    bool returnToMenu, confirming, preparedEmpty;
    ScrollRect saveScroll;
    readonly Button[] saveRows = new Button[10];
    readonly CompanySaveSlots.Entry[] visibleEntries = new CompanySaveSlots.Entry[10];
    readonly GameObject[] saveFrames = new GameObject[10];
    Task<List<CompanySaveSlots.Entry>> catalog;
    Task<string> saving;
    string catalogError;
    internal static void Prepare(CompanyCampaignView owner)
    {
        if (instance != null) return;
        instance = State.GameManager.gameObject.AddComponent<CompanySaveMenu>();
        instance.view = owner;
        instance.entries = new List<CompanySaveSlots.Entry>();
        instance.Render();
        instance.window.SetActive(false);
        instance.preparedEmpty = true;
    }
    internal static void Show(CompanyCampaignView owner)
    {
        if (instance == null) instance = State.GameManager.gameObject.AddComponent<CompanySaveMenu>();
        if (IsVisible) return;
        instance.view = State.GameManager.CompanyBattle == null ? owner : State.GameManager.CompanyBattle.View;
        instance.returnToMenu = State.GameManager.Menu.UIPanel.activeSelf;
        State.GameManager.Menu.UIPanel.SetActive(false);
        instance.selected = null; instance.BeginCatalog();
    }
    CompanyCampaign Current => State.GameManager.CompanyBattle != null ? State.GameManager.CompanyBattle.Campaign : view != null && view.HasActiveCompany ? view.Campaign : null;
    bool CanSave => Current != null && !Current.Ironman && !Current.Ended && (!Current.InBattle || State.GameManager.TacticalMode.CanSaveCompanyBattle);
    internal static void QuickSave()
    {
        var battle = State.GameManager.CompanyBattle;
        var owner = battle == null ? CompanyCampaignView.ActiveView : battle.View;
        if (owner == null || (battle == null && !owner.HasActiveCompany)) { State.GameManager.CreateMessageBox("Manual saving is available in a company campaign."); return; }
        var state = battle == null ? owner.Campaign : battle.Campaign;
        if (state.Ironman) { State.GameManager.CreateMessageBox("Ironman uses autosaves only."); return; }
        if (battle != null)
        {
            if (!State.GameManager.TacticalMode.CanSaveCompanyBattle) { State.GameManager.CreateMessageBox("Wait until your side is ready to act before saving."); return; }
        }
        try { if (battle != null) battle.Capture(); ObserveQuickSave(CompanySaveWorker.Manual(state, "Quicksave")); }
        catch (Exception ex) { State.GameManager.CreateMessageBox("Save failed: " + ex.Message); }
    }
    static async void ObserveQuickSave(Task<string> result)
    {
        try { await result; } catch { } // The worker's nonblocking notice reports failures.
    }
    void BeginCatalog()
    {
        string directory = CompanyCampaignSave.DefaultDirectory;
        entries = new List<CompanySaveSlots.Entry>(); catalogError = null;
        catalog = Task.Run(() => CompanySaveSlots.List(directory));
        if (preparedEmpty && Current == null && saving == null)
        {
            preparedEmpty = false;
            window.SetActive(true);
            status.text = "Reading saved games…";
        }
        else
        {
            preparedEmpty = false;
            Render();
        }
    }
    void Render()
    {
        if (window == null)
        {
            window = UITheme.Node("Save Load", transform);
            var canvas = window.AddComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 200;
            var scaler = window.AddComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 800); scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            window.AddComponent<GraphicRaycaster>();
            var dim = UITheme.Node("Dimmer", window.transform); UITheme.Stretch(dim.GetComponent<RectTransform>()); UITheme.Surface(dim, new Color(0, 0, 0, .7f));
            panel = UITheme.Node("Saved games", window.transform);
            var rect = panel.GetComponent<RectTransform>(); rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f); rect.sizeDelta = new Vector2(1140, 700);
            UITheme.Surface(panel, UITheme.Panel, true);
        }
        window.SetActive(true);
        foreach (Transform child in panel.transform) { child.gameObject.SetActive(false); Destroy(child.gameObject); }
        selectionFrames.Clear();
        if (selected != null) selected = entries.FirstOrDefault(e => e.Path == selected.Path);
        if (selected == null) selected = entries.FirstOrDefault();
        Label("Save / Load Game", 24, 18, 1090, 40, 28);
        Label(Current == null ? "Choose a saved game." : Current.Ironman ? "Ironman: autosaves only. The latest valid save is restored automatically." : "Save the current company or load another saved game.", 24, 66, 1090, 40, 17);
        preview = Label("", 680, 126, 430, 350, 19);
        RefreshPreview();
        BuildSaveList();
        Button("Load", 680, 500, 200, 44, () => Confirm("Load this saved game? Unsaved progress will be replaced.", "Load", () =>
        {
            string path = selected.Path;
            // Read/validate before closing the active battle or installing another company.
            var candidate = CompanyCampaignSave.LoadForResume(path);
            Close(false); view.LoadCheckpoint(path, candidate);
        }), selected != null);
        Button("Delete", 896, 500, 200, 44, () => Confirm(selected.Summary.Ironman ? "Delete this Ironman company and its recovery saves?" : "Delete this saved game and its backup copies?", "Delete", () =>
        {
            bool activeIronman = Current != null && Current.Ironman && Current.Id == selected.Summary.Id;
            CompanySaveSlots.Delete(selected);
            if (activeIronman)
            {
                Close(false);
                if (State.GameManager.CompanyBattle != null) State.GameManager.CompanyBattle.AbandonForLoad();
                view.ReturnToMainMenu();
            }
            else { selected = null; BeginCatalog(); }
        }), selected != null);
        Label("Save name", 24, 566, 420, 25, 16);
        var go = UITheme.Node("Save name", panel.transform); go.SetActive(false); UITheme.Place(go.GetComponent<RectTransform>(), 24, 596, 420, 38);
        UITheme.Surface(go, UITheme.Control, true); nameField = go.AddComponent<InputField>();
        nameField.textComponent = UITheme.Label(go.transform, "", 8, 2, 404, 34, 18);
        nameField.text = saveName; nameField.characterLimit = 64; nameField.interactable = CanSave;
        nameField.onValueChanged.AddListener(value => saveName = value);
        go.SetActive(true);
        Button("Save", 464, 596, 180, 38, Save, CanSave && saving == null);
        Button("Close", 896, 596, 200, 38, () => Close(true));
        status = Label(saving != null ? "Saving…" : catalog != null ? "Reading saved games…" : catalogError != null ? catalogError : entries.Count == 0 ? "No saved games yet." : "Select a save or hover over it to view company progress.", 24, 650, 1072, 36, 16);
    }
    void BuildSaveList()
    {
        var viewport = UITheme.Node("Save list", panel.transform);
        UITheme.Place(viewport.GetComponent<RectTransform>(), 24, 122, 635, 390);
        UITheme.Surface(viewport, new Color(0, 0, 0, 0)); viewport.AddComponent<RectMask2D>();
        saveScroll = viewport.AddComponent<ScrollRect>(); saveScroll.viewport = viewport.GetComponent<RectTransform>();
        saveScroll.horizontal = false; saveScroll.vertical = true; saveScroll.inertia = false;
        saveScroll.movementType = ScrollRect.MovementType.Clamped; saveScroll.scrollSensitivity = 36;
        var content = UITheme.Node("Save rows", viewport.transform);
        UITheme.Place(content.GetComponent<RectTransform>(), 0, 0, 620, Mathf.Max(390, entries.Count * 45));
        saveScroll.content = content.GetComponent<RectTransform>();
        var track = UITheme.Node("Save scrollbar", panel.transform);
        UITheme.Place(track.GetComponent<RectTransform>(), 650, 122, 12, 390); UITheme.Surface(track, UITheme.Background);
        var handle = UITheme.Node("Handle", track.transform); UITheme.Stretch(handle.GetComponent<RectTransform>());
        var bar = track.AddComponent<Scrollbar>(); bar.handleRect = handle.GetComponent<RectTransform>();
        bar.targetGraphic = UITheme.Surface(handle, UITheme.Accent); bar.direction = Scrollbar.Direction.BottomToTop;
        UITheme.StyleSelectable(bar); saveScroll.verticalScrollbar = bar;
        saveScroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
        for (int i = 0; i < saveRows.Length; i++)
        {
            int slot = i;
            var button = Button("", 0, 0, 620, 40, () => { if (visibleEntries[slot] != null) SelectEntry(visibleEntries[slot]); });
            button.transform.SetParent(content.transform, false);
            var frame = UITheme.Node("Selected save", button.transform); UITheme.Stretch(frame.GetComponent<RectTransform>());
            var gold = new Color32(255, 215, 70, 255);
            SelectionEdge(frame.transform, 0, 0, 620, 2, gold); SelectionEdge(frame.transform, 0, 38, 620, 2, gold);
            SelectionEdge(frame.transform, 0, 2, 2, 36, gold); SelectionEdge(frame.transform, 618, 2, 2, 36, gold);
            saveRows[i] = button; saveFrames[i] = frame;
            var trigger = button.gameObject.AddComponent<EventTrigger>();
            var enter = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
            enter.callback.AddListener(_ => { var entry = visibleEntries[slot]; if (entry != null) preview.text = entry.Name + "\n\n" + entry.Details; });
            trigger.triggers.Add(enter);
            var exit = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
            exit.callback.AddListener(_ => RefreshPreview()); trigger.triggers.Add(exit);
        }
        saveScroll.onValueChanged.AddListener(_ => UpdateSaveRows());
        saveScroll.verticalNormalizedPosition = 1;
        UpdateSaveRows();
    }
    void UpdateSaveRows()
    {
        if (saveScroll == null || saveScroll.content == null) return;
        int first = Math.Max(0, Math.Min(Math.Max(0, entries.Count - 1), (int)(saveScroll.content.anchoredPosition.y / 45)));
        selectionFrames.Clear();
        for (int i = 0; i < saveRows.Length; i++)
        {
            int index = first + i; var button = saveRows[i];
            var entry = index < entries.Count ? entries[index] : null;
            visibleEntries[i] = entry; button.gameObject.SetActive(entry != null);
            if (entry == null) continue;
            UITheme.Place(button.GetComponent<RectTransform>(), 0, index * 45, 620, 40);
            button.GetComponentInChildren<Text>().text = entry.Name + " — " + entry.Summary.Leader + " — Day " + entry.Summary.Day + (entry.Summary.Kind == 3 ? "" : " [Autosave]");
            FitSaveCaption(button);
            saveFrames[i].SetActive(selected != null && selected.Path == entry.Path);
            selectionFrames[entry.Path] = saveFrames[i];
        }
    }
    void SelectEntry(CompanySaveSlots.Entry entry)
    {
        selected = entry;
        foreach (var frame in selectionFrames) frame.Value.SetActive(frame.Key == entry.Path);
        if (entry.Summary.Kind == 3)
        {
            saveName = entry.Name;
            if (nameField != null) nameField.text = saveName;
        }
        RefreshPreview();
    }
    void SelectionEdge(Transform parent, float x, float y, float width, float height, Color color)
    {
        var edge = UITheme.Node("Selection border", parent);
        UITheme.Place(edge.GetComponent<RectTransform>(), x, y, width, height);
        UITheme.Surface(edge, color).raycastTarget = false;
    }
    void Save()
    {
        if (!CanSave) throw new InvalidOperationException("Saving is unavailable until a stable player action boundary.");
        Action save = () =>
        {
            if (State.GameManager.CompanyBattle != null) State.GameManager.CompanyBattle.Capture();
            saving = CompanySaveWorker.Manual(Current, saveName); Render(); status.text = "Saving…";
        };
        if (entries.Any(e => e.Summary.Id == Current.Id && e.Summary.Kind == 3 && string.Equals(e.Name, saveName.Trim(), StringComparison.OrdinalIgnoreCase)))
            Confirm("Replace the saved game named " + saveName + "?", "Save", save);
        else save();
    }
    void Confirm(string message, string action, Action callback)
    {
        if (confirming) return;
        confirming = true;
        var box = State.GameManager.CreateDialogBox();
        foreach (var canvas in box.GetComponentsInChildren<Canvas>(true)) canvas.sortingOrder = 1000;
        box.SetData(() => { confirming = false; Try(callback); }, action, "Cancel", message, () => confirming = false);
    }
    void RefreshPreview() { if (preview != null) preview.text = selected == null ? "No saved game selected." : selected.Name + "\n\n" + selected.Details; }
    static void FitSaveCaption(Button button)
    {
        var label = button.GetComponentInChildren<Text>();
        label.horizontalOverflow = HorizontalWrapMode.Overflow;
        string caption = label.text;
        int length = caption.Length;
        while (label.preferredWidth > label.rectTransform.rect.width && length > 0)
            label.text = caption.Substring(0, --length) + "…";
    }
    Text Label(string words, float x, float y, float width, float height, int size) { return UITheme.Label(panel.transform, words, x, y, width, height, size); }
    Button Button(string words, float x, float y, float width, float height, Action action, bool enabled = true)
    {
        var go = UITheme.Node(words, panel.transform); go.SetActive(false); UITheme.Place(go.GetComponent<RectTransform>(), x, y, width, height);
        UITheme.Surface(go, UITheme.Control, true); var button = go.AddComponent<Button>(); UITheme.StyleSelectable(button);
        button.interactable = enabled; button.onClick.AddListener(() => Try(action));
        var label = UITheme.Label(go.transform, words, 6, 2, width - 12, height - 4, 17); label.alignment = TextAnchor.MiddleCenter; go.SetActive(true); return button;
    }
    void Try(Action action) { try { action(); } catch (Exception ex) { if (status != null) status.text = ex.Message; else State.GameManager.CreateMessageBox(ex.Message); } }
    void Close(bool restoreMenu)
    {
        window.SetActive(false);
        if (restoreMenu && returnToMenu) State.GameManager.Menu.UIPanel.SetActive(true);
        else State.GameManager.CloseMenu();
    }
    void Update()
    {
        if (saving != null && saving.IsCompleted)
        {
            string result = saving.IsCanceled ? "Save cancelled." : saving.IsFaulted ? "Save failed: " + saving.Exception.GetBaseException().Message : "Game saved.";
            saving = null;
            if (IsVisible) { BeginCatalog(); status.text = result; }
        }
        if (catalog != null && catalog.IsCompleted)
        {
            if (catalog.IsFaulted) catalogError = "Could not read saves: " + catalog.Exception.GetBaseException().Message;
            else entries = catalog.Result;
            catalog = null;
            if (IsVisible) Render();
        }
        if (IsVisible && !confirming && !State.GameManager.ActiveInput && Input.GetButtonDown("Menu")) Close(true);
    }
}
