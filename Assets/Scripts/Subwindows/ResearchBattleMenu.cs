// Added by the VoreWar mercenary-company conversion fork.
// 2026-12-07: Offer focused Mantis comparison battles.
// 2026-12-01: Offer new repeated AI-loss encounters using revised vore and carrying rules.
// 2026-12-01: Offer repeated AI-loss encounters for human challenge research.
// 2026-11-30: Offer calibrated summon, group-magic and animal research battles.
// 2026-11-30: Offer generated-force, enemy-ability and predator-rescue research battles.
// 2026-11-30: Open recorded campaign battles with their saved tactical state and settings.
// 2026-11-30: Offer weapon ability research battles on both sides.
// 2026-11-29: Offer mixed-animal progression research battles.
// 2026-11-29: Offer two varied summon and absorption research battles.
// 2026-11-29: Offer matched high-level mage utility research battles.
// 2026-11-29: Offer progressively stronger opposition in research battles.
// 2026-11-29: Offer varied focus-fire research battles.
// 2026-11-28: Offer high-VOR research battles with their simulated battlefield sizes.
// 2026-11-28: Offer refreshed isolated battle setups with their simulated battlefield sizes.
// 2026-11-28: Offer isolated, reproducible campaign battle research setups.
// See CHANGES.md and License.txt for the fork change record and GPL-3.0 terms.
using System;
using System.IO;
using System.Reflection;
using OdinSerializer;
using UnityEngine;
using UnityEngine.UI;

public sealed class ResearchBattleMenu : MonoBehaviour
{
    static WorldConfig previousConfig;
    GameObject overlay;
    StartMode owner;
    InputField recordingPath;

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
        UITheme.Label(panel.transform, "Experimental battles. Your campaign and high scores are not changed.", 35, 85, 930, 50, 20);
        AddCase(panel.transform, 1, "Opening squad", "Three level-1 company members against a level-1 Mantis.", 140);
        AddCase(panel.transform, 2, "Even levels", "Three level-3 company members against a level-3 Mantis.", 215);
        AddCase(panel.transform, 3, "Tougher Mantis", "Three level-3 company members against a level-5 Mantis.", 290);
        UITheme.Label(panel.transform, "Battle recording file", 35, 365, 400, 30, 19);
        var input = UITheme.Node("Recording path", panel.transform);
        UITheme.Place(input.GetComponent<RectTransform>(), 35, 400, 690, 45);
        var surface = UITheme.Surface(input, UITheme.Control, true);
        recordingPath = input.AddComponent<InputField>(); recordingPath.targetGraphic = surface; UITheme.StyleSelectable(recordingPath);
        recordingPath.textComponent = UITheme.Label(input.transform, "", 8, 2, 674, 41, 18);
        recordingPath.textComponent.alignment = TextAnchor.MiddleLeft;
        var placeholder = UITheme.Label(input.transform, "Paste the path to a .vwbattle file", 8, 2, 674, 41, 18);
        placeholder.alignment = TextAnchor.MiddleLeft; placeholder.color = UITheme.Muted; recordingPath.placeholder = placeholder;
        MakeButton(panel.transform, "Play recording", 740, 400, 225, 45, LaunchRecording);
        MakeButton(panel.transform, "Open recordings folder", 35, 465, 300, 45, OpenRecordingsFolder);
        MakeButton(panel.transform, "Back", 375, 530, 250, 56, Close);
    }

    void OpenRecordingsFolder()
    {
        try
        {
            string directory = Path.Combine(Path.GetDirectoryName(CompanyCampaignSave.DefaultDirectory), "Battle Recordings");
            Directory.CreateDirectory(directory);
            Application.OpenURL(new Uri(Path.GetFullPath(directory)).AbsoluteUri);
        }
        catch (Exception ex) { State.GameManager.CreateMessageBox("Could not open the recordings folder: " + ex.Message); }
    }

    internal static CompanyBattleRecording ReadRecording(string path)
    {
        if (string.IsNullOrWhiteSpace(path) || !string.Equals(Path.GetExtension(path), ".vwbattle", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Choose a .vwbattle recording.");
        var recording = SerializationUtility.DeserializeValue<CompanyBattleRecording>(File.ReadAllBytes(path), DataFormat.Binary);
        if (recording == null || recording.Format != 1 || recording.Campaign == null || recording.WorldSettings == null || recording.ContentToggles == null)
            throw new InvalidDataException("This battle recording is incomplete or uses an unsupported format.");
        if (!recording.Campaign.InBattle || recording.Campaign.Battle == null || recording.Campaign.Battle.Tactical == null)
            throw new InvalidDataException("This recording has no saved tactical battle.");
        return recording;
    }

    internal static WorldConfig RecordingConfig(CompanyBattleRecording recording, WorldConfig current)
    {
        var config = SerializationUtility.DeserializeValue<WorldConfig>(SerializationUtility.SerializeValue(current, DataFormat.Binary), DataFormat.Binary);
        foreach (var setting in recording.WorldSettings)
        {
            var field = typeof(WorldConfig).GetField(setting.Key, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (field == null || !(field.FieldType.IsPrimitive || field.FieldType.IsEnum || field.FieldType == typeof(string)) ||
                (setting.Value != null && !field.FieldType.IsInstanceOfType(setting.Value)))
                throw new InvalidDataException("This recording uses an incompatible setting: " + setting.Key);
            field.SetValue(config, setting.Value);
        }
        config.Toggles = new System.Collections.Generic.Dictionary<string, bool>(recording.ContentToggles);
        return config;
    }

    void LaunchRecording()
    {
        string path = (recordingPath.text ?? "").Trim().Trim('"');
        if (State.GameManager.SoundManager.WaitForAudio(LaunchRecording)) return;
        try
        {
            var recording = ReadRecording(path);
            var config = RecordingConfig(recording, Config.World);
            previousConfig = Config.World; Config.World = config;
            owner.CompanySaveView.StartRecordedBattle(recording.Campaign);
            Close();
        }
        catch (Exception ex)
        {
            RestoreConfig();
            State.GameManager.CreateMessageBox("Could not open this battle recording: " + ex.Message);
        }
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
        var asset = Resources.Load<TextAsset>("ResearchBattles/round15-" + number);
        if (asset == null) { State.GameManager.CreateMessageBox("This test battle is unavailable."); return; }
        try
        {
            var campaign = CompanyCampaignSave.Decode(asset.bytes);
            previousConfig = Config.World;
            Config.World = SerializationUtility.DeserializeValue<WorldConfig>(SerializationUtility.SerializeValue(previousConfig, DataFormat.Binary), DataFormat.Binary);
            Config.World.AutoScaleTactical = false;
            Config.World.TacticalSizeX = 16; Config.World.TacticalSizeY = 16;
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
