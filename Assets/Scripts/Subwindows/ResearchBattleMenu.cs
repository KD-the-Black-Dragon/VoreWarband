// Added by the VoreWar mercenary-company conversion fork.
// 2026-11-28: Offer high-VOR research battles with their simulated battlefield sizes.
// 2026-11-28: Offer refreshed isolated battle setups with their simulated battlefield sizes.
// 2026-11-28: Offer isolated, reproducible campaign battle research setups.
// See CHANGES.md and License.txt for the fork change record and GPL-3.0 terms.
using System;
using OdinSerializer;
using UnityEngine;
using UnityEngine.UI;

public sealed class ResearchBattleMenu : MonoBehaviour
{
    static WorldConfig previousConfig;
    GameObject overlay;
    StartMode owner;

    internal static void AddMenuButton(StartMode start)
    {
        if (start.UI.transform.Find("Research Battles Button") != null) return;
        var controller = start.GetComponent<ResearchBattleMenu>() ?? start.gameObject.AddComponent<ResearchBattleMenu>();
        controller.owner = start;
        var go = UITheme.Node("Research Battles Button", start.UI.transform);
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(1, .5f);
        rect.sizeDelta = new Vector2(300, 58); rect.anchoredPosition = new Vector2(-25, 0);
        var background = UITheme.Surface(go, UITheme.Control, true);
        var button = go.AddComponent<Button>(); button.targetGraphic = background; UITheme.StyleSelectable(button);
        var label = UITheme.Label(go.transform, "Test Battles", 0, 0, 300, 58, 24);
        label.alignment = TextAnchor.MiddleCenter;
        button.onClick.AddListener(controller.Open);
    }

    void Open()
    {
        if (overlay != null) return;
        overlay = new GameObject("Test Battles", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        overlay.transform.SetParent(transform, false);
        var canvas = overlay.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 250;
        var scaler = overlay.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 800); scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        var backdrop = UITheme.Node("Backdrop", overlay.transform); UITheme.Stretch(backdrop.GetComponent<RectTransform>()); UITheme.Surface(backdrop, UITheme.Background);
        var panel = UITheme.Node("Test battle panel", overlay.transform);
        var rect = panel.GetComponent<RectTransform>(); rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f); rect.sizeDelta = new Vector2(1000, 620);
        UITheme.Surface(panel, UITheme.Panel, true);
        UITheme.Label(panel.transform, "Test Battles", 35, 25, 930, 45, 30);
        UITheme.Label(panel.transform, "Experimental predators have +30 VOR. Your campaign and high scores are not changed.", 35, 85, 930, 50, 20);
        AddCase(panel.transform, 1, "Mid-level challenge", "Four level-3 company members face six; the AI won with one loss.", 155);
        AddCase(panel.transform, 2, "Powerful boss", "Four level-3 company members face five; the AI lost this battle.", 265);
        AddCase(panel.transform, 3, "Experienced company", "Eight level-10 company members face eight; the AI won with one loss.", 375);
        MakeButton(panel.transform, "Back", 375, 530, 250, 56, Close);
    }

    void AddCase(Transform parent, int number, string title, string detail, int top)
    {
        MakeButton(parent, "Setup " + number, 35, top, 200, 70, () => Launch(number));
        UITheme.Label(parent, title, 260, top, 700, 32, 23);
        UITheme.Label(parent, detail, 260, top + 35, 700, 32, 18);
    }

    static void MakeButton(Transform parent, string title, float x, float y, float width, float height, Action action)
    {
        var go = UITheme.Node(title, parent); UITheme.Place(go.GetComponent<RectTransform>(), x, y, width, height);
        var surface = UITheme.Surface(go, UITheme.Control, true);
        var button = go.AddComponent<Button>(); button.targetGraphic = surface; UITheme.StyleSelectable(button);
        button.onClick.AddListener(() => action());
        var label = UITheme.Label(go.transform, title, 0, 0, width, height, 22); label.alignment = TextAnchor.MiddleCenter;
    }

    void Launch(int number)
    {
        if (State.GameManager.SoundManager.WaitForAudio(() => Launch(number))) return;
        var asset = Resources.Load<TextAsset>("ResearchBattles/round4-" + number);
        if (asset == null) { State.GameManager.CreateMessageBox("This test battle is unavailable."); return; }
        try
        {
            var campaign = CompanyCampaignSave.Decode(asset.bytes);
            previousConfig = Config.World;
            Config.World = SerializationUtility.DeserializeValue<WorldConfig>(SerializationUtility.SerializeValue(previousConfig, DataFormat.Binary), DataFormat.Binary);
            Config.World.AutoScaleTactical = number == 2;
            if (number != 2) { Config.World.TacticalSizeX = 16; Config.World.TacticalSizeY = 16; }
            Close();
            owner.CompanySaveView.StartResearchBattle(campaign);
        }
        catch (Exception ex)
        {
            RestoreConfig();
            State.GameManager.CreateMessageBox("Could not start this test battle: " + ex.Message);
        }
    }

    void Close() { if (overlay != null) { overlay.SetActive(false); Destroy(overlay); overlay = null; } }
    internal static void RestoreConfig() { if (previousConfig != null) { Config.World = previousConfig; previousConfig = null; } }
}
