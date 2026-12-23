// Modified for the VoreWar mercenary-company conversion.
// 2026-12-22: Return removable equipment when a member is dismissed.
// 2026-12-18: Let the leader switch between active and reserve in the company roster.
// 2026-12-11: Show the leader's injuries in the company roster.
// 2026-12-11: Show drag instructions and live drop positions on automation priorities.
// 2026-12-11: Add per-member automatic level-up priorities with drag-and-drop ordering.
// 2026-12-07: Show unlocks through the ninth weapon tier.
// 2026-12-07: Show notices when old injuries develop.
// 2026-12-06: Add campaign difficulty selection and score display.
// See CHANGES.md for the fork's change record and License.txt for GPL-3.0 terms.
// Modified for the VoreWar mercenary-company conversion.
// 2026-12-06: Apply selected leader focus through the starting-loadout rules.
// 2026-12-05: Revise campaign balance, recovery and player feedback from playtesting.
// See CHANGES.md for the fork's change record and License.txt for GPL-3.0 terms.
// Modified for the VoreWar mercenary-company conversion.
// 2026-12-04: Improve campaign progression, leader AP, and contract estimates.
// 2026-12-03: Offer direct weapon assignment and describe instant training.
// 2026-12-02: Show trainer portraits and offer immediate armor assignment.
// 2026-12-01: List universal training and assign it directly to company members.
// 2026-12-01: Offer universal skill training and show trained skills on member status pages.
// 2026-11-30: Move spell learning to the trainer and assign purchases directly to characters.
// 2026-11-29: Apply the campaign's battle-recording preference.
// 2026-11-25: Include accumulated damage in the member injury overview.
// 2026-11-20: Show recruit innate spells and their quoted recruitment value.
// 2026-11-13: Reduce roster header spacing and move paging to the panel's lower edge.
// 2026-11-13: Unify member navigation and support company appearance customization.
// 2026-11-12: Remove redundant leader-creation instructions.
// 2026-11-12: Remove redundant company, recruitment and wage explanations.
// 2026-11-12: Hide unavailable debt and level actions and leader injury displays.
// 2026-11-12: Vertically center leader-name and nickname input text.
// 2026-11-12: Remove redundant dismissal and merchant text.
// 2026-11-12: Set management button availability before the buttons are displayed.
// 2026-11-13: Label the character Background view and navigation consistently.
// 2026-11-13: Hide the company leader's Backstory button.
// 2026-11-13: Resolve current names and pronouns when showing generated backgrounds.
// 2026-11-12: Show recruit and company traits, character status and a separate backstory view.
// 2026-11-09: Track page revisions so background history loads cannot overwrite later navigation (40E performance review).
// 2026-11-09: Show only the rotating, reputation-eligible spellbooks stocked by the current town.
// 2026-11-08: Show the renamed armor categories and support baseline Tier 0 merchant weapons.
// 2026-11-08: Use the campaign company name as the roster heading (40E UI follow-up).
// 2026-11-08: Collect a company name when creating a campaign (spec 40E).
// 2026-11-07: Show projected Grudge wage growth before approving a level-up (spec 40D).
// 2026-11-06: Keep action rollback in memory and remove action-level autosave work.
// Added by the VoreWar mercenary-company conversion fork.
// 2026-11-05: Fit long roster summaries with adaptive row paging and readable debt buttons (spec 38 phase C).
// 2026-11-05: Expose leader upkeep repayment and pre-commit level-up wage previews (spec 38 phase B).
// 2026-11-04: Apply approved injury tiers, base-STR HP, healing ceilings and recovery rules (spec 33).
// 2026-11-04: Categorized merchant stock and current-equipment comparisons (spec 34 slice 4).
// 2026-11-04: Show reputation tier availability and itemized equipment-inclusive hiring quotes (spec 34 slice 5).
// 2026-11-01: Leader creator, recruitment, canonical roster/debt and nine-slot commerce views (specs 07–08).
// 2026-11-01: Host mission/result views, preserve clear deadline decisions and exclude enemy-only natural weapons from shops (specs 09–10).
// 2026-11-01: Use singular species names in creation, recruitment and company views (09–10 feedback).
// 2026-11-01: Expose saved injury counts and detailed recovery/treatment from the canonical roster and former-member inspection (spec 11).
// 2026-11-01: Give actual departures a distinct OK-only notice with no payment actions or waiting reassurance (spec 11 feedback).
// 2026-11-02: Keep expired-contract acknowledgments separate from wage-payment decisions (spec 12).
// 2026-11-02: Show XP progress toward the next level rather than lifetime totals (spec 13 feedback).
// 2026-11-02: Keep town services alongside their pages and surface roster XP/readiness with direct level-up actions (spec 14).
// 2026-11-02: Enlarge and center paper-doll previews while compensating for their renderer offset (portrait feedback).
// 2026-11-02: Correct portrait magnification/alignment after visual feedback (spec 15D).
// 2026-11-03: Present the leader creator as a blue single-screen layout with species dropdown (spec 18).
// 2026-11-03: Forward prototype checkpoint browsing to the named save/load interface (spec 19).
// 2026-11-03: Frame company/town pages and roster rows without moving text or paper dolls (spec 28).
// 2026-11-03: Inset and shorten member-row buttons so they clear the accepted roster frames (spec 28 feedback).
// See CHANGES.md for the fork change record and License.txt for GPL-3.0 terms.
// 2026-11-03: Implement four active stats and agreed combat rules (spec 29).
using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

internal sealed class CompanyManagementUI
{
    readonly CompanyCampaignView view;
    int pageRevision;
    internal readonly GameObject Page;
    internal int PageRevision { get { return pageRevision; } }
    CompanyCharacter draft;
    CompanyCampaign draftWorld;
    CustomizerPanel creator;
    int offset, rosterOffset;
    bool townLayout;
    Transform listContent;
    float listTop;
    readonly Dictionary<string, float> listPositions = new Dictionary<string, float>();
    int shopCategory = -1;
    int trainerCategory;
    public CompanyManagementUI(CompanyCampaignView owner, Transform parent)
    { view = owner; Page = view.Panel("People and economy", parent); }
    CompanyCampaign State { get { return view.Campaign; } }
    internal bool IsCreatingLeader { get { return draft != null && creator != null && creator.gameObject.activeInHierarchy; } }
    internal void ResumeCreator() { Creator(); }
    internal void Clear(string title, bool townServices = false, bool campaign = true)
    {
        pageRevision++;
        listContent = null;
        townLayout = townServices;
        view.ShowManagement(townServices, campaign);
        foreach (Transform child in Page.transform) { child.gameObject.SetActive(false); UnityEngine.Object.Destroy(child.gameObject); }
        view.Box(Page.transform, "Management surface", townServices ? 238 : 20, 82,
            townServices ? 1022 : 1240, campaign ? 558 : 654, UITheme.Panel).transform.SetAsFirstSibling();
        view.Label(Page.transform, title, townServices ? 250 : 30, 90, townServices ? 980 : 1180, 42, 25);
    }
    float ContentX(float x) { return townLayout ? 250 + (x - 30) * .81f : x; }
    float ContentWidth(float w) { return townLayout ? w * .81f : w; }
    internal void BeginList(string key, float top, float height, float contentHeight)
    {
        var viewport = view.Panel("Scrollable list", Page.transform);
        view.Place(viewport, 0, top, 1250, height);
        UITheme.Surface(viewport, new Color(0, 0, 0, 0));
        viewport.AddComponent<RectMask2D>();
        var scroll = viewport.AddComponent<ScrollRect>();
        scroll.viewport = viewport.GetComponent<RectTransform>(); scroll.horizontal = false; scroll.vertical = true;
        scroll.inertia = false; scroll.movementType = ScrollRect.MovementType.Clamped; scroll.scrollSensitivity = 36;
        var content = view.Panel("Entries", viewport.transform);
        view.Place(content, 0, 0, 1230, Mathf.Max(height, contentHeight));
        scroll.content = content.GetComponent<RectTransform>();
        var track = view.Panel("Scrollbar", Page.transform);
        view.Place(track, 1235, top, 14, height); UITheme.Surface(track, UITheme.Background);
        var handle = view.Panel("Handle", track.transform); UITheme.Stretch(handle.GetComponent<RectTransform>());
        var bar = track.AddComponent<Scrollbar>(); bar.handleRect = handle.GetComponent<RectTransform>();
        bar.targetGraphic = UITheme.Surface(handle, UITheme.Accent); bar.direction = Scrollbar.Direction.BottomToTop;
        UITheme.StyleSelectable(bar); scroll.verticalScrollbar = bar; scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
        float position; scroll.verticalNormalizedPosition = listPositions.TryGetValue(key, out position) ? position : 1f;
        scroll.onValueChanged.AddListener(value => listPositions[key] = value.y);
        listContent = content.transform; listTop = top;
    }
    internal void EndList() { listContent = null; }
    Transform DrawingParent { get { return listContent == null ? Page.transform : listContent; } }
    float DrawingY(float y) { return listContent == null ? y : y - listTop; }
    internal void Text(string text, float x, float y, float w, float h, int size = 18)
    { view.Label(DrawingParent, text, ContentX(x), DrawingY(y), ContentWidth(w), h, size); }
    internal void Button(string text, float x, float y, float w, Action callback, bool enabled = true)
    { view.Action(DrawingParent, text, ContentX(x), DrawingY(y), ContentWidth(w), callback, enabled); }
    void RosterButton(string text, float x, float y, float width, Action callback, bool enabled = true)
    {
        var button = view.Action(DrawingParent, text, ContentX(x + 3), DrawingY(y), ContentWidth(width - 6), callback, enabled);
        var rect = button.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(rect.sizeDelta.x, 34);
        var label = button.GetComponentInChildren<Text>();
        label.rectTransform.sizeDelta = new Vector2(rect.sizeDelta.x - 6, 28);
        label.resizeTextForBestFit = true;
        label.resizeTextMinSize = 12;
        label.resizeTextMaxSize = label.fontSize;
    }
    void Portrait(CompanyCharacter character, float x, float y, float scale = .9f)
    {
        var go = view.Panel("Character portrait", DrawingParent); view.Place(go, ContentX(x) + 38, DrawingY(y) + 22 + 30 * scale, 0, 0);
        go.transform.localScale = new Vector3(scale, scale, 1);
        var display = go.AddComponent<UIUnitSprite>();
        display.Name = view.Label(go.transform, "", 0, 0, 1, 1);
        display.SetIndex(-1);
        var actor = new Actor_Unit(character.Unit); actor.UpdateBestWeapons(); display.UpdateSprites(actor);
        foreach (var image in go.GetComponentsInChildren<Image>()) image.raycastTarget = false;
    }
    void RosterRow(float y, float height)
    {
        // Backplates stay behind every paper doll, including parts extending beyond one row.
        view.Box(DrawingParent, "Roster surface", ContentX(24), DrawingY(y - 3), ContentWidth(1192), height,
            UITheme.Row).transform.SetSiblingIndex(1);
    }
    void Change(Action operation, Action redraw)
    {
        try { view.Mutate(operation); }
        catch { redraw(); throw; } // Refresh the page after a rejected action.
        redraw();
    }
    public void StartCreator(bool ironman, string companyName, bool recordBattleStarts, CompanyDifficulty difficulty)
    {
        if (CompanyEconomy.Sapients.Length == 0) throw new InvalidOperationException(SpeciesPolicy.UnavailableMessage);
        companyName = (companyName ?? "").Trim();
        if (companyName.Length > 64) throw new InvalidOperationException("Company names can be up to 64 characters.");
        draftWorld = CompanyCampaign.Generate(BitConverter.ToInt32(Guid.NewGuid().ToByteArray(), 0), ironman);
        draftWorld.Difficulty = difficulty;
        draftWorld.RecordBattleStarts = recordBattleStarts;
        draftWorld.CompanyName = CompanyHistoryStore.CompanyName(companyName);
        MakeDraft(CompanyEconomy.Sapients[0]);
    }
    void MakeDraft(Race race)
    {
        int focus = race == Race.Avians ? 1 : race == Race.Lizards ? 2 : 0;
        draft = CompanyEconomy.Create(draftWorld, race, focus, true);
        Creator();
    }
    void Focus(int value)
    {
        CompanyEconomy.ChangeLeaderFocus(draftWorld, draft, value);
        Creator();
    }
    void Creator()
    {
        Clear("Create your company leader", false, false);
        // Cover the unused campaign heading band while this standalone creator is visible.
        var background = view.Panel("Leader creation background", Page.transform);
        view.Place(background, 0, 0, 1280, 744);
        UITheme.Surface(background, UITheme.Background);
        Text("Create your company leader", 20, 16, 1240, 42, 25);
        var races = CompanyEconomy.Sapients;
        Button("Melee focus", 880, 96, 120, () => Focus(0));
        Button("Ranged focus", 1010, 96, 120, () => Focus(1));
        Button("Magic focus", 1140, 96, 120, () => Focus(2));
        Text("Current focus: " + new[] { "Melee", "Ranged", "Magic" }[draft.Focus] + ".", 880, 150, 380, 90, 15);
        // Clone the existing appearance controls; never activate the retired recruitment mode.
        var original = global::State.GameManager.Recruit_Mode.CustomizerUI;
        var clone = UnityEngine.Object.Instantiate(original.gameObject, Page.transform);
        view.Place(clone, 0, 0, 1280, 800); clone.transform.localScale = Vector3.one;
        clone.SetActive(true); creator = clone.GetComponent<CustomizerPanel>();
        foreach (var button in clone.GetComponentsInChildren<Button>(true))
        {
            button.onClick = new Button.ButtonClickedEvent();
            if (button.gameObject != creator.DisplayedSprite.Name.gameObject) button.gameObject.SetActive(false);
        }
        creator.DisplayedSprite.SetIndex(-1);
        creator.Gender.onValueChanged = new TMP_Dropdown.DropdownEvent();
        creator.Gender.onValueChanged.AddListener(_ => { if (creator.CompanyCustomizer != null) creator.CompanyCustomizer.ChangeGender(); });
        foreach (var field in new[] { creator.Nominative, creator.Accusative, creator.PronominalPossessive, creator.PredicativePossessive, creator.Reflexive })
        {
            field.onValueChanged = new TMP_InputField.OnChangeEvent();
            field.onEndEdit = new TMP_InputField.SubmitEvent();
            field.onEndEdit.AddListener(_ => { if (creator.CompanyCustomizer != null) creator.CompanyCustomizer.ChangePronouns(); });
        }
        creator.Quantification.onValueChanged = new TMP_Dropdown.DropdownEvent();
        creator.Quantification.onValueChanged.AddListener(_ => { if (creator.CompanyCustomizer != null) creator.CompanyCustomizer.ChangePronouns(); });
        creator.CompanyCustomizer = new UnitCustomizer(draft.Unit, creator);
        foreach (var canvas in clone.GetComponentsInChildren<Canvas>(true)) canvas.overrideSorting = false;
        var presentation = new CompanyLeaderCreatorView(creator, Page.transform, races, draft.Unit.Race, MakeDraft);
        creator.CompanyLayout = presentation.Refresh;
        presentation.Refresh();
        Text("Leader name", 420, 625, 440, 24, 16);
        var nameGo = view.Panel("Leader name", Page.transform); view.Place(nameGo, 420, 650, 440, 38);
        UITheme.Surface(nameGo, UITheme.Control, true);
        var nameField = nameGo.AddComponent<InputField>();
        UITheme.StyleSelectable(nameField);
        nameField.textComponent = view.Label(nameGo.transform, draft.Unit.Name, 8, 2, 424, 34, 18);
        nameField.textComponent.alignment = TextAnchor.MiddleLeft;
        nameField.characterLimit = 100; nameField.text = draft.Unit.Name;
        nameField.onEndEdit.AddListener(value => { draft.Unit.Name = value.Trim(); creator.DisplayedSprite.Name.text = draft.Unit.Name; });
        var nameButton = creator.DisplayedSprite.Name.GetComponent<Button>();
        nameButton.onClick = new Button.ButtonClickedEvent();
        nameButton.onClick.AddListener(nameField.ActivateInputField);
        Button("Confirm leader and begin", 420, 704, 280, () =>
        {
            draft.Unit.Name = nameField.text.Trim();
            if (string.IsNullOrWhiteSpace(draft.Unit.Name)) throw new InvalidOperationException("Choose a leader name first.");
            var before = CompanySnapshot.Take(draftWorld);
            try { CompanyEconomy.Begin(draftWorld, draft); draftWorld.Validate(); }
            catch
            {
                CompanySnapshot.Restore(draftWorld, before);
                draft.Employment = CompanyEmployment.Candidate; draft.TownId = null;
                throw;
            }
            view.Install(draftWorld); draft = null; draftWorld = null;
        });
        Button("Cancel", 710, 704, 150, view.ShowSetup);
        foreach (var button in Page.GetComponentsInChildren<Button>(true))
            if (button.transform.parent == Page.transform) UITheme.StylePopup(button.gameObject);
    }
    CompanyTown Town()
    {
        var town = State.Towns.Find(t => t.Tile == State.Position);
        if (town == null) throw new InvalidOperationException("Visit a town first.");
        return town;
    }
    public void Recruit(int page = 0)
    {
        offset = Math.Max(0, page); var town = Town(); Clear("Recruitment — " + town.Name, true);
        var offers = CompanyEconomy.Offers(State, town).ToArray();
        offset = 0;
        BeginList("recruits", 155, 410, offers.Length * 70);
        for (int i = 0; i < offers.Length; i++)
        {
            var c = offers[i]; int y = 155 + i * 70;
            RosterRow(y, 67);
            Portrait(c, 30, y, .65f);
            Text(c.Unit.Name + " — " + SpeciesPolicy.DisplayName(c.Unit.Race) + "  Lv" + c.Unit.Level + "  " + CompanyEconomy.Wage(State, c) + "/week" +
                (c.Employment == CompanyEmployment.Former ? " [Former member]" : "") + "\nTraits: " + TraitNames(c.Unit) + "\n" + HireQuote(c), 130, y, 700, 66, 14);
            int price = CompanyEconomy.HirePrice(State, c);
            Button("Details", 850, y, 150, () => CandidateDetails(c.Id));
            Button("Hire: " + price, 1020, y, 190, () => Change(() => CompanyEconomy.Hire(State, c, town), () => Recruit(offset)), State.Gold >= price && !State.Busy);
        }
        EndList();
    }
    public void Company(int page = -1)
    {
        if (page >= 0) rosterOffset = page;
        Clear(CompanyHistoryStore.CompanyName(State.CompanyName));
        var roster = State.Members.Select(m => State.Characters.Find(c => c.Id == m.CharacterId)).ToArray();
        var summaries = roster.Select(RosterSummary).ToArray();
        var settings = new TextGenerationSettings
        {
            font = Resources.GetBuiltinResource<Font>("Arial.ttf"), fontSize = 15, lineSpacing = 1,
            richText = true, scaleFactor = 1, generationExtents = new Vector2(605, 0),
            horizontalOverflow = HorizontalWrapMode.Wrap, verticalOverflow = VerticalWrapMode.Overflow
        };
        var generator = new TextGenerator();
        int rowHeight = Math.Max(78, (int)Math.Ceiling(summaries.Select(s => generator.GetPreferredHeight(s, settings)).DefaultIfEmpty(0).Max()) + 6);
        rosterOffset = 0;
        BeginList("company", 140, 478, roster.Length * rowHeight);
        for (int i = 0; i < roster.Length; i++)
        {
            var c = roster[i]; var member = State.Members.Find(m => m.CharacterId == c.Id); int y = 140 + i * rowHeight;
            RosterRow(y, rowHeight - 3);
            bool leader = c.Id == State.LeaderId, ready = c.Unit.HasEnoughExpToLevelUp();
            Portrait(c, 30, y, .75f);
            Text(summaries[i], 112, y, 605, rowHeight - 5, 15);
            RosterButton(member.Reserve ? "Reserve" : "Active", 735, y, 130, () => Change(() => member.Reserve = !member.Reserve, () => Company()), !State.InBattle && !State.Busy);
            RosterButton("Status", 880, y, 140, () => MemberStatus(c.Id));
            if (ready) RosterButton("Level up!", 1035, y, 180, () => ChooseLevel(c.Id, true), !State.Busy);
            if (leader ? State.UpkeepDebt > 0 : c.Debt > 0)
                RosterButton(leader ? "Pay Upkeep" : "Pay " + c.Debt, 735, y + 40, 130,
                () => Change(() => { if (leader) CompanyEconomy.PayUpkeep(State); else CompanyEconomy.Pay(State, c); }, () => Company()),
                !State.Ended && (leader ? State.UpkeepDebt > 0 && State.Gold >= State.UpkeepDebt : c.Debt > 0 && State.Gold >= c.Debt));
        }
        EndList();
    }

    string RosterSummary(CompanyCharacter c)
    {
        bool leader = c.Id == State.LeaderId;
        string progress = c.Unit.CurrentLevelExperience.ToString("0.#") + "/" + c.Unit.CurrentLevelExperienceRequired;
        string status = "XP " + progress + (c.Unit.HasEnoughExpToLevelUp() ? " <color=#F4D47B>LEVEL UP READY</color>" : "");
        return c.Unit.Name + " — " + SpeciesPolicy.DisplayName(c.Unit.Race) + " Lv" + c.Unit.Level + (leader ? " [Leader]" : "") +
            "\nHP " + c.Unit.Health + "/" + c.Unit.MaxHealth + (CompanyInjuries.DamageTier(c.Unit) > 0 ? " [" + CompanyInjuries.DamageName(c.Unit) + "]" : "") + " | " + status +
            "\nInjuries " + c.Unit.Injuries.Count(CompanyInjuries.Temporary) + (leader ? " | " : " | Old " + c.Unit.Injuries.Count(injury => !CompanyInjuries.Temporary(injury)) + " | ") +
            (leader ? "Upkeep " + CompanyEconomy.Upkeep(State) + "/week | Debt " + State.UpkeepDebt +
                (State.UpkeepDebt > 0 ? " (due in " + Math.Max(0, State.UpkeepDueDay - State.ElapsedDays) + " days)" : "") :
                "Wage " + CompanyEconomy.Wage(State, c) + "/week | Debt " + c.Debt) + "\nTraits: " + TraitNames(c.Unit);
    }

    static string TraitNames(Unit unit)
    {
        var names = unit.GetTraits.Distinct().Select(TraitsMethods.DisplayName).ToArray();
        return names.Length == 0 ? "None" : string.Join(", ", names);
    }

    static string TraitDescription(Traits trait)
    { return TraitsMethods.DisplayName(trait) + ": " + (HoveringTooltip.GetTraitData(trait) ?? "").Replace('\n', ' '); }

    internal void MemberNavigation(string id, string current)
    {
        var c = State.Characters.Find(x => x.Id == id);
        if (c == null) return;
        string[] names = { "Status", "Customize", "Equipment", "Traits", "Injuries", "Automation", "Background", "Level up" };
        Action[] actions = { () => MemberStatus(id), () => Customize(id), () => Member(id), () => MemberTraits(id),
            () => view.Recovery.Injuries(id), () => Automation(id), () => Backstory(id, false), () => ChooseLevel(id) };
        for (int i = 0; i < names.Length; i++)
        {
            if (i == 6 && id == State.LeaderId) continue;
            if (i == 5 && c.Unit.HasEnoughExpToLevelUp()) continue;
            if (i == 7 && !c.Unit.HasEnoughExpToLevelUp()) continue;
            int index = i;
            Button(names[i], 30 + i * 150, 590, 140, actions[index], names[i] != current && (i != 1 && i != 5 && i != 7 || !State.Busy));
        }
    }

    void Automation(string id)
    {
        var c = State.Characters.Find(x => x.Id == id);
        if (c == null || c.Unit.HasEnoughExpToLevelUp()) { MemberStatus(id); return; }
        Clear(c.Unit.Name + " — automation");
        var toggleGo = view.Panel("Automatic level-ups", Page.transform);
        view.Place(toggleGo, 310, 160, 25, 25);
        var surface = UITheme.Surface(toggleGo, UITheme.Control, true);
        var toggle = toggleGo.AddComponent<Toggle>(); toggle.targetGraphic = surface;
        var mark = view.Panel("Check", toggleGo.transform); view.Place(mark, 5, 5, 15, 15);
        toggle.graphic = mark.AddComponent<Image>(); toggle.isOn = c.AutomaticLevelUps;
        toggle.interactable = !State.Busy && !c.Unit.HasEnoughExpToLevelUp();
        UITheme.StyleCheckmark(toggle); UITheme.StyleSelectable(toggle);
        toggle.onValueChanged.AddListener(value => { if (!State.Busy && !c.Unit.HasEnoughExpToLevelUp()) c.AutomaticLevelUps = value; });
        Text("Enable automatic level-ups", 350, 155, 500, 35, 18);
        Text("Highest Priority", 125, 230, 170, 38, 16);
        Text("Lowest Priority", 125, 455, 170, 38, 16);
        Text("Hold-click and drag to rearrange the boxes.", 790, 230, 370, 70, 17);
        var priority = CompanyEconomy.LevelPriority(State, c);
        var rows = new RectTransform[priority.Length];
        var marker = view.Panel("Drop position", Page.transform);
        view.Place(marker, 770, 220, 10, 55);
        var markerImage = UITheme.Surface(marker, UITheme.Accent);
        markerImage.raycastTarget = false;
        marker.SetActive(false);
        for (int i = 0; i < priority.Length; i++)
        {
            int index = i;
            var row = view.Panel("Priority " + i, Page.transform);
            view.Place(row, 310, 220 + i * 75, 450, 55);
            rows[i] = row.GetComponent<RectTransform>();
            UITheme.Surface(row, UITheme.Control, true);
            var label = view.Label(row.transform, WarbandStats.Name(priority[i]), 10, 5, 430, 45, 18);
            label.alignment = TextAnchor.MiddleCenter;
            var drag = row.AddComponent<CompanyPriorityDrag>();
            drag.Page = Page.GetComponent<RectTransform>();
            drag.CanDrag = () => !State.Busy && !c.Unit.HasEnoughExpToLevelUp();
            drag.Preview = destination =>
            {
                marker.SetActive(destination >= 0);
                if (destination >= 0) marker.GetComponent<RectTransform>().anchoredPosition = new Vector2(770, -(220 + destination * 75));
                var order = Enumerable.Range(0, priority.Length).ToList();
                if (destination >= 0) { order.Remove(index); order.Insert(destination, index); }
                for (int position = 0; position < order.Count; position++)
                    if (order[position] != index)
                        rows[order[position]].anchoredPosition = new Vector2(310, -(220 + position * 75));
            };
            drag.Completed = destination =>
            {
                if (destination >= 0 && destination < priority.Length && destination != index)
                {
                    var reordered = priority.ToList(); var stat = reordered[index];
                    reordered.RemoveAt(index); reordered.Insert(destination, stat); c.LevelPriority = reordered.ToArray();
                }
                Automation(id);
            };
        }
        MemberNavigation(id, "Automation");
    }

    public void MemberStatus(string id)
    {
        var c = State.Characters.Find(x => x.Id == id); if (c == null) throw new InvalidOperationException("Member is unavailable.");
        Clear(c.Unit.Name + " — status");
        bool leader = id == State.LeaderId;
        var member = State.Members.Find(m => m.CharacterId == id);
        string progress = c.Unit.CurrentLevelExperience.ToString("0.#") + "/" + c.Unit.CurrentLevelExperienceRequired;
        Text(SpeciesPolicy.DisplayName(c.Unit.Race) + "  Lv" + c.Unit.Level + (leader ? "  [Leader]" : "") + (member != null && member.Reserve ? "  [Reserve]" : "  [Active]") +
            "\nHP " + c.Unit.Health + "/" + c.Unit.MaxHealth + "  |  XP " + progress +
            (c.Unit.HasEnoughExpToLevelUp() ? "  |  LEVEL UP READY" : "") + "\n" + Stats(c.Unit) +
            (leader ? "\nUpkeep " + CompanyEconomy.Upkeep(State) + "/week | Debt " + State.UpkeepDebt :
                "\nWage " + CompanyEconomy.Wage(State, c) + "/week | Debt " + c.Debt), 30, 145, 430, 130, 17);
        Text("Traits\n" + TraitNames(c.Unit) + (c.Unit.UniversalSkills != null && c.Unit.UniversalSkills.Count > 0 ? "\n\nUniversal skills\n" + string.Join(", ", c.Unit.UniversalSkills.Select(CompanyEquipment.UniversalName).ToArray()) : ""), 30, 305, 420, 200, 16);
        Portrait(c, 602, 230, 2f);
        Text(leader ? (CompanyInjuries.DamageTier(c.Unit) == 0 ? "" : "Injuries\n" + CompanyInjuries.DamageName(c.Unit)) :
            "Injuries\n" + CompanyInjuries.Summary(c.Unit) + "\n\n" +
            (CompanyInjuries.DamageTier(c.Unit) > 0 ? CompanyInjuries.DamageName(c.Unit) + "\n" : "") +
            (c.Unit.Injuries.Count == 0 && CompanyInjuries.DamageTier(c.Unit) == 0 ? "None" :
            string.Join("\n", c.Unit.Injuries.Select(CompanyInjuries.Name).ToArray())), 860, 145, 340, 360, 15);
        MemberNavigation(id, "Status");
    }

    void MemberTraits(string id, int page = 0)
    {
        var c = State.Characters.Find(x => x.Id == id); if (c == null) throw new InvalidOperationException("Member is unavailable.");
        Clear(c.Unit.Name + " — traits");
        var traits = c.Unit.GetTraits.Distinct().ToArray();
        BeginList("traits-" + id, 145, 335, Math.Max(335, traits.Length * 80));
        for (int i = 0; i < traits.Length; i++) Text(TraitDescription(traits[i]), 30, 145 + i * 80, 1150, 76, 16);
        if (traits.Length == 0) Text("None", 30, 145, 1150, 35, 16);
        EndList();
        if (c.Unit.UniversalSkills != null && c.Unit.UniversalSkills.Count > 0) Text("Universal skills: " + string.Join(", ", c.Unit.UniversalSkills.Select(CompanyEquipment.UniversalName).ToArray()), 30, 495, 1150, 35, 16);
        MemberNavigation(id, "Traits");
    }

    void Customize(string id)
    {
        var c = State.Characters.Find(x => x.Id == id); if (c == null) throw new InvalidOperationException("Member is unavailable.");
        Clear(c.Unit.Name + " — customize");
        var area = view.Panel("Appearance customization", Page.transform);
        view.Place(area, 0, 0, 1280, 590);
        var original = global::State.GameManager.Recruit_Mode.CustomizerUI;
        var clone = UnityEngine.Object.Instantiate(original.gameObject, area.transform);
        view.Place(clone, 0, 0, 1280, 800); clone.transform.localScale = Vector3.one;
        clone.SetActive(true); var panel = clone.GetComponent<CustomizerPanel>();
        foreach (var button in clone.GetComponentsInChildren<Button>(true))
        {
            button.onClick = new Button.ButtonClickedEvent();
            if (button.gameObject != panel.DisplayedSprite.Name.gameObject) button.gameObject.SetActive(false);
        }
        panel.DisplayedSprite.SetIndex(-1);
        panel.Gender.onValueChanged = new TMP_Dropdown.DropdownEvent();
        panel.Gender.onValueChanged.AddListener(_ => { if (panel.CompanyCustomizer != null) panel.CompanyCustomizer.ChangeGender(); });
        foreach (var field in new[] { panel.Nominative, panel.Accusative, panel.PronominalPossessive, panel.PredicativePossessive, panel.Reflexive })
        {
            field.onValueChanged = new TMP_InputField.OnChangeEvent();
            field.onEndEdit = new TMP_InputField.SubmitEvent();
            field.onEndEdit.AddListener(_ => { if (panel.CompanyCustomizer != null) panel.CompanyCustomizer.ChangePronouns(); });
        }
        panel.Quantification.onValueChanged = new TMP_Dropdown.DropdownEvent();
        panel.Quantification.onValueChanged.AddListener(_ => { if (panel.CompanyCustomizer != null) panel.CompanyCustomizer.ChangePronouns(); });
        panel.CompanyCustomizer = new UnitCustomizer(c.Unit, panel);
        foreach (var canvas in clone.GetComponentsInChildren<Canvas>(true)) canvas.overrideSorting = false;
        var presentation = new CompanyLeaderCreatorView(panel, area.transform, new[] { c.Unit.Race }, c.Unit.Race, null, false);
        panel.CompanyLayout = presentation.Refresh; presentation.Refresh();
        view.Label(area.transform, "Name", 420, 490, 440, 24, 16);
        var nameGo = view.Panel("Name", area.transform); view.Place(nameGo, 420, 515, 440, 38);
        UITheme.Surface(nameGo, UITheme.Control, true);
        var fieldName = nameGo.AddComponent<InputField>(); UITheme.StyleSelectable(fieldName);
        fieldName.textComponent = view.Label(nameGo.transform, c.Unit.Name, 8, 2, 424, 34, 18);
        fieldName.textComponent.alignment = TextAnchor.MiddleLeft; fieldName.characterLimit = 100; fieldName.text = c.Unit.Name;
        fieldName.onEndEdit.AddListener(value => { if (!string.IsNullOrWhiteSpace(value)) c.Unit.SetName(value.Trim()); else fieldName.text = c.Unit.Name; });
        var nameButton = panel.DisplayedSprite.Name.GetComponent<Button>();
        nameButton.onClick = new Button.ButtonClickedEvent(); nameButton.onClick.AddListener(fieldName.ActivateInputField);
        MemberNavigation(id, "Customize");
    }

    void Backstory(string id, bool candidate)
    {
        var c = State.Characters.Find(x => x.Id == id); if (c == null) throw new InvalidOperationException("Character is unavailable.");
        Clear(c.Unit.Name + " — Background", candidate);
        var viewport = view.Panel("Background text viewport", Page.transform);
        view.Place(viewport, ContentX(30), 150, ContentWidth(1100), 360);
        UITheme.Surface(viewport, new Color(0, 0, 0, 0));
        viewport.AddComponent<RectMask2D>();
        var scroll = viewport.AddComponent<ScrollRect>();
        scroll.viewport = viewport.GetComponent<RectTransform>();
        scroll.horizontal = false; scroll.vertical = true; scroll.inertia = false;
        scroll.movementType = ScrollRect.MovementType.Clamped; scroll.scrollSensitivity = 32;
        var text = view.Label(viewport.transform, CompanyBiography.Display(c), 0, 0, ContentWidth(1100), 360, 18);
        text.horizontalOverflow = HorizontalWrapMode.Wrap; text.verticalOverflow = VerticalWrapMode.Overflow;
        text.rectTransform.sizeDelta = new Vector2(ContentWidth(1100), Mathf.Max(360, text.preferredHeight + 12));
        scroll.content = text.rectTransform;
        var track = view.Panel("Background scrollbar", Page.transform);
        view.Place(track, ContentX(1140), 150, 14, 360);
        UITheme.Surface(track, UITheme.Background);
        var handle = view.Panel("Handle", track.transform);
        UITheme.Stretch(handle.GetComponent<RectTransform>());
        var bar = track.AddComponent<Scrollbar>();
        bar.handleRect = handle.GetComponent<RectTransform>(); bar.targetGraphic = UITheme.Surface(handle, UITheme.Accent);
        bar.direction = Scrollbar.Direction.BottomToTop; UITheme.StyleSelectable(bar);
        scroll.verticalScrollbar = bar;
        scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
        if (candidate) Button("Recruit details", 30, 535, 210, () => CandidateDetails(id));
        else MemberNavigation(id, "Background");
    }

    public void Member(string id)
    {
        var c = State.Characters.Find(x => x.Id == id); if (c == null) throw new InvalidOperationException("Member is unavailable.");
        Clear(c.Unit.Name + " — equipment");
        Text("HP " + c.Unit.Health + "/" + c.Unit.MaxHealth + " | Debt " + c.Debt + " | Next weekly wage " + CompanyEconomy.Wage(State, c) + " | XP " + c.Unit.CurrentLevelExperience.ToString("0.#") + "/" + c.Unit.CurrentLevelExperienceRequired + "\n" + Stats(c.Unit), 30, 136, 1170, 75);
        for (int i = 0; i < 9; i++)
        {
            int slot = i; var item = c.Unit.Items[i]; int x = 30 + (i / 5) * 610, y = 220 + (i % 5) * 57;
            Text(((CompanySlot)i) + ": " + (item == null ? "Empty" : item.Name), x, y, 375, 45, 17);
            if (slot < (int)CompanySlot.Spell1)
                Button(item == null ? "Equip" : "Change / remove", x + 385, y, 200, () => Slot(c.Id, slot), !State.InBattle && !State.Busy);
        }
        if (c.Id != State.LeaderId) Button("Dismiss", 30, 535, 160, () => ConfirmDismiss(c.Id), !State.Busy);
        MemberNavigation(id, "Equipment");
    }
    static string Stats(Unit unit)
    {
        return string.Join("  ", WarbandStats.Active.Select(stat => WarbandStats.ShortName(stat) + " " + unit.GetStat(stat)).ToArray());
    }
    void ChooseLevel(string id, bool fromCompany = false)
    {
        var c = State.Characters.Find(x => x.Id == id);
        if (c.LevelChoices == null) view.Mutate(() => CompanyEconomy.LevelChoices(State, c));
        Clear(c.Unit.Name + " has reached Level " + (c.Unit.Level + 1));
        int oldWage = CompanyEconomy.Wage(State, c), newWage = CompanyEconomy.WageForNextLevel(State, c);
        Text(Stats(c.Unit) + "\nWeekly wage " + oldWage + " → " + newWage + " from the next regular payday.", 30, 135, 760, 60, 18);
        Portrait(c, 860, 145, 1.8f);
        Text("Select an attribute to increase:", 30, 205, 700, 30, 18);
        var choices = c.LevelChoices ?? new Stat[0];
        for (int i = 0; i < choices.Length; i++)
        {
            Stat stat = choices[i];
            Button(WarbandStats.Name(stat), 30 + i % 4 * 285, 245 + i / 4 * 70, 270,
                () => Change(() => CompanyEconomy.Level(State, c, stat),
                    () => { if (c.Unit.HasEnoughExpToLevelUp()) ChooseLevel(id, fromCompany); else if (fromCompany) Company(); else MemberStatus(id); }), !State.Busy);
        }
        MemberNavigation(id, "Level up");
    }
    void CandidateDetails(string id, int traitPage = 0)
    {
        var c = State.Characters.Find(x => x.Id == id); Clear(c.Unit.Name + " — " + SpeciesPolicy.DisplayName(c.Unit.Race), true);
        Portrait(c, 1070, 150, 1.6f);
        var traits = c.Unit.GetTraits.Distinct().ToArray(); traitPage = Math.Max(0, Math.Min(traitPage, Math.Max(0, (traits.Length - 1) / 3 * 3)));
        Text(Stats(c.Unit) + "\n" + CompanyInjuries.Summary(c.Unit) + "\n" + HireQuote(c), 30, 145, 970, 75, 16);
        Text("Traits", 30, 220, 970, 30, 20);
        BeginList("candidate-traits-" + id, 250, 200, traits.Length * 70);
        if (traits.Length == 0) Text("None", 30, 250, 970, 35, 15);
        for (int i = 0; i < traits.Length; i++) Text(TraitDescription(traits[i]), 30, 250 + i * 70, 970, 66, 15);
        EndList();
        Button("Background", 380, 460, 160, () => Backstory(id, true));
        Button("Injuries", 550, 460, 160, () => CandidateInjuries(id));
        Text("Equipment: " + string.Join(", ", c.Unit.Items.Where(item => item != null).Select(item => item.Name).ToArray()) +
            (c.Unit.InnateSpells == null || c.Unit.InnateSpells.Count == 0 ? "" : "\nInnate: " + string.Join(", ", c.Unit.InnateSpells.Where(s => SpellList.SpellDict.ContainsKey(s)).Select(s => SpellList.SpellDict[s].Name).ToArray())), 30, 515, 960, 40, 15);
        int price = CompanyEconomy.HirePrice(State, c);
        Button("Recruitment", 30, 570, 180, () => Recruit(offset));
        Button("Hire: " + price, 1020, 570, 190, () => Change(() => CompanyEconomy.Hire(State, c, Town()), () => Recruit(offset)), State.Gold >= price && !State.Busy);
    }
    void CandidateInjuries(string id, int page = 0)
    {
        var c = State.Characters.Find(x => x.Id == id); if (c == null) throw new InvalidOperationException("Candidate is unavailable.");
        Clear(c.Unit.Name + " — injuries", true);
        var injuries = c.Unit.Injuries.ToArray();
        page = Math.Max(0, Math.Min(page, Math.Max(0, (injuries.Length - 1) / 4 * 4)));
        Text(CompanyInjuries.Summary(c.Unit), 30, 145, 1100, 45, 17);
        BeginList("candidate-injuries-" + id, 205, 280, injuries.Length * 70);
        if (injuries.Length == 0) Text("No injuries.", 30, 205, 1100, 40, 16);
        for (int i = 0; i < injuries.Length; i++) Text(CompanyInjuries.Description(injuries[i]), 30, 205 + i * 70, 1100, 66, 16);
        EndList();
        Button("Recruit details", 360, 500, 190, () => CandidateDetails(id));
    }
    string HireQuote(CompanyCharacter c)
    { return "Gear " + CompanyEquipment.GearPrice(c.Unit) + (c.RecruitInnateSpellCost > 0 ? " | Innate spell " + c.RecruitInnateSpellCost : "") + " | Advance wages " + CompanyEconomy.AdvanceWages(State, c) + " | Debt " + c.Debt; }
    void ConfirmDismiss(string id)
    {
        var c = State.Characters.Find(x => x.Id == id); Clear("Dismiss " + c.Unit.Name + "?");
        Text("Removable equipment stays with the company. They keep their spells, training, and any debt owed.", 30, 170, 1150, 100);
        Button("Confirm dismissal", 30, 320, 250, () => Change(() => CompanyEconomy.Dismiss(State, c), () => Company()));
        Button("Cancel", 300, 320, 180, () => Member(id));
        MemberNavigation(id, "");
    }
    void Slot(string id, int slot, int page = 0)
    {
        var c = State.Characters.Find(x => x.Id == id); Clear(c.Unit.Name + " — " + (CompanySlot)slot);
        var bag = State.Inventory.Where(item => CompanyEquipment.CanPlace(item, slot) && !State.Characters.Any(who => who.Unit.Items.Contains(item))).ToArray();
        BeginList("equipment-" + id + "-" + slot, 175, 330, bag.Length * 63);
        for (int i = 0; i < bag.Length; i++)
        {
            Item item = bag[i]; int y = 175 + i * 63;
            Text(item.Name + " — " + CompanyEquipment.Summary(item), 30, y, 900, 55);
            Button("Equip", 1010, y, 180, () => Change(() => CompanyEquipment.Equip(State, c, item, slot), () => Member(id)));
        }
        EndList();
        Button("Remove current", 30, 520, 220, () => Change(() => CompanyEquipment.Equip(State, c, null, slot), () => Member(id)), c.Unit.Items[slot] != null);
        Button("Loadout", 640, 520, 160, () => Member(id));
        Text("Equipped: " + (c.Unit.Items[slot] == null ? "Empty" : c.Unit.Items[slot].Name + " — " + CompanyEquipment.Summary(c.Unit.Items[slot])), 30, 135, 1150, 38, 16);
        MemberNavigation(id, "");
    }
    public void Shop(int page = 0)
    {
        Town(); Clear("Merchant", true);
        var categories = new[] { "All", "Helmet", "Tunic", "Greaves", "Bracers", "Accessory", "Melee Weapon", "Ranged Weapon" };
        for (int i = 0; i < categories.Length; i++)
        {
            int category = i - 1;
            var button = view.Action(Page.transform, categories[i], ContentX(30 + i % 5 * 235), 140 + i / 5 * 43, ContentWidth(220), () => { shopCategory = category; Shop(); });
            view.Place(button.gameObject, ContentX(30 + i % 5 * 235), 140 + i / 5 * 43, ContentWidth(220), 36);
            if (category == shopCategory) UITheme.Surface(button.gameObject, UITheme.Section, true);
        }
        var definitions = CompanyEquipment.Available(State).Where(d => d.Slot != CompanySlot.Spell1 && (shopCategory < 0 || (int)d.Slot == shopCategory)).ToArray();
        page = 0;
        BeginList("shop-" + shopCategory, 235, 280, definitions.Length * 54);
        for (int i = 0; i < definitions.Length; i++)
        {
            var d = definitions[i]; int y = 235 + i * 54;
            string tierLabel = d.Tier == 0 ? "Tier 0 (Baseline)" : "Tier " + new[] { "I", "II", "III" }[d.Tier - 1];
            Text(d.Name + " — " + CompanyEquipment.SlotName(d.Slot) + " | " + tierLabel + "\n" + CompanyEquipment.Summary(d.Create()), 30, y, 910, 52, 15);
            Button("Buy " + d.Cost, 1010, y, 180, () =>
            {
                if ((int)d.Slot <= (int)CompanySlot.Ranged) ShopAssign(d.Id, page);
                else Change(() => CompanyEquipment.Buy(State, d.Id), () => Shop(page));
            }, State.Gold >= d.Cost && !State.Busy);
        }
        if (definitions.Length == 0) Text("No items in this category.", 30, 240, 1100, 40);
        EndList();
        Button("Sell spare gear", 390, 520, 220, () => Sell());
        int tier = CompanyEquipment.UnlockedTier(State.Reputation);
        Text(tier < 9 ? "Next gear tier: reputation " + CompanyEquipment.RequiredReputation(tier + 1) : "All gear tiers available", 30, 565, 1170, 24, 16);
    }
    void ShopAssign(string id, int shopPage, int page = 0)
    {
        Town(); var definition = CompanyEquipment.Find(id); Clear("Buy " + definition.Name, true);
        var roster = State.Members.Select(m => State.Characters.Find(c => c.Id == m.CharacterId)).Where(c => c != null).ToArray();
        page = 0;
        BeginList("shop-assign-" + id, 155, 350, roster.Length * 86);
        for (int i = 0; i < roster.Length; i++)
        {
            var character = roster[i]; int y = 155 + i * 86;
            Portrait(character, 30, y, .6f);
            var best = WarbandStats.Active.OrderByDescending(stat => character.Unit.GetStat(stat)).Take(2)
                .Select(stat => stat + " " + character.Unit.GetStat(stat));
            Text(character.Unit.Name + " | " + SpeciesPolicy.DisplayName(character.Unit.Race) + " | Level " + character.Unit.Level + " | " + string.Join(" | ", best.ToArray()) + "\nEquipped: " + (character.Unit.Items[(int)definition.Slot]?.Name ?? "Empty"), 135, y, 740, 75, 16);
            Button("Buy and equip", 950, y, 200,
                () => Change(() => CompanyEquipment.BuyAndEquip(State, id, character), () => Shop(shopPage)),
                !State.Busy && State.Gold >= definition.Cost);
        }
        EndList();
        Button("Buy to inventory", 390, 520, 230,
            () => Change(() => CompanyEquipment.Buy(State, id), () => Shop(shopPage)), !State.Busy && State.Gold >= definition.Cost);
        Button("Cancel", 640, 520, 160, () => Shop(shopPage));
    }
    public void Trainer(int page = 0)
    {
        var town = Town(); Clear("Trainer", true);
        var categories = new[] { "Warrior Spells", "Archer Spells", "Mage Spells", "Universal Skills" };
        for (int i = 0; i < categories.Length; i++)
        {
            int category = i;
            Button(categories[i], 30 + i * 250, 140, 230, () => { trainerCategory = category; Trainer(); });
        }
        if (trainerCategory == 3)
        {
            var skills = CompanyEquipment.UniversalIds.Where(id => CompanyEquipment.UniversalUnlocked(State, id)).ToArray();
            page = 0;
            BeginList("trainer-skills", 205, 310, skills.Length * 72);
            for (int i = 0; i < skills.Length; i++)
            {
                string id = skills[i]; int y = 205 + i * 72;
                string effect = id == "weight-training" ? "Carried prey does not reduce AP." : id.StartsWith("accelerated-training-") ? "Immediately grants XP to reach the named level." : id == "giant-slayer" ? "+20% damage against bosses." : "+10% chance to escape when swallowed.";
                Text(CompanyEquipment.UniversalName(id) + " — " + effect, 30, y, 900, 62, 16);
                Button("Learn " + CompanyEquipment.UniversalCost(id), 1010, y, 180, () => TrainerUniversal(id), State.Gold >= CompanyEquipment.UniversalCost(id) && !State.Busy);
            }
            EndList();
            return;
        }
        var definitions = trainerCategory == 0 ? new[] { "ability.push", "ability.gut-punch", "ability.defend", "ability.rush" }.Select(CompanyEquipment.Find).ToArray() :
            trainerCategory == 1 ? new[] { "ability.called-shot", "ability.pin-down", "ability.suppress" }.Select(CompanyEquipment.Find).ToArray() :
            CompanyEquipment.AvailableAtTown(State, town).Where(d => d.Slot == CompanySlot.Spell1).ToArray();
        page = 0;
        BeginList("trainer-" + trainerCategory, 205, 310, definitions.Length * 56);
        for (int i = 0; i < definitions.Length; i++)
        {
            var d = definitions[i]; int y = 205 + i * 56;
            Text(d.Name + " — " + CompanyEquipment.Summary(d.Create()), 30, y, 900, 52, 15);
            Button("Learn " + d.Cost, 1010, y, 180, () => TrainerAssign(d.Id), State.Gold >= d.Cost && !State.Busy);
        }
        EndList();
    }
    void TrainerUniversal(string id, int page = 0)
    {
        Town(); Clear("Learn " + CompanyEquipment.UniversalName(id), true);
        var roster = State.Members.Select(m => State.Characters.Find(c => c.Id == m.CharacterId)).Where(c => c != null).ToArray();
        page = 0;
        BeginList("TrainerUniversal-" + id, 155, 350, roster.Length * 86);
        for (int i = 0; i < roster.Length; i++)
        {
            var character = roster[i]; int y = 155 + i * 86;
            Portrait(character, 30, y, .6f);
            Text(character.Unit.Name, 135, y, 555, 75, 16);
            bool learned = character.Unit.HasUniversalSkill(id);
            int level = CompanyEquipment.UniversalTrainingLevel(id);
            bool eligible = level == 0 || CompanyEconomy.EarnedWageLevel(character.Unit) < level;
            Button(learned ? "Learned" : eligible ? "Learn " + CompanyEquipment.UniversalCost(id) : "Level reached", 950, y, 200,
                () => Change(() => CompanyEquipment.LearnUniversal(State, id, character), () => TrainerUniversal(id, page)),
                !learned && eligible && !State.Busy && State.Gold >= CompanyEquipment.UniversalCost(id));
        }
        EndList();
        Button("Cancel", 390, 520, 160, () => Trainer());
    }
    void TrainerAssign(string id, int page = 0)
    {
        Town(); var definition = CompanyEquipment.Find(id); Clear("Learn " + definition.Name, true);
        var roster = State.Members.Select(m => State.Characters.Find(c => c.Id == m.CharacterId)).Where(c => c != null).ToArray();
        page = 0;
        BeginList("TrainerAssign-" + id, 155, 350, roster.Length * 86);
        for (int i = 0; i < roster.Length; i++)
        {
            var character = roster[i]; int y = 155 + i * 86;
            Portrait(character, 30, y, .6f);
            Text(character.Unit.Name + "\n1: " + (character.Unit.Items[7]?.Name ?? "Empty") + "    2: " + (character.Unit.Items[8]?.Name ?? "Empty"), 135, y, 555, 75, 16);
            Button("Replace slot 1", 740, y, 200, () => Change(() => CompanyEquipment.Learn(State, id, character, 7), () => Trainer()), !State.Busy && State.Gold >= definition.Cost);
            Button("Replace slot 2", 950, y, 200, () => Change(() => CompanyEquipment.Learn(State, id, character, 8), () => Trainer()), !State.Busy && State.Gold >= definition.Cost);
        }
        EndList();
        Button("Cancel", 390, 520, 160, () => Trainer());
    }
    void Sell(int page = 0)
    {
        Town(); Clear("Sell unequipped gear", true);
        var bag = State.Inventory.Where(item => !State.Characters.Any(c => c.Unit.Items.Contains(item))).ToArray();
        BeginList("sell", 175, 330, bag.Length * 63);
        for (int i = 0; i < bag.Length; i++)
        {
            var item = bag[i]; int y = 175 + i * 63; Text(item.Name, 30, y, 850, 45);
            int price = CompanyEquipment.Find(item.CompanyDefinitionId).Cost / 2;
            Button("Sell " + price, 1010, y, 180, () => Change(() => CompanyEquipment.Sell(State, item), () => Sell(page)), !State.Busy);
        }
        EndList();
    }
    internal void BrowseCheckpoints(string directory = null, int page = 0)
    {
        CompanySaveMenu.Show(view);
    }
    public void Decision()
    {
        Clear(State.PendingDecisionKind == "Upkeep" ? (State.UpkeepDebt > 0 ? "Critical danger of insolvency" : "Upkeep settled") : State.PendingDecisionKind == "Departures" ? "Mercenaries left the company" : State.PendingDecisionKind == "Contracts" ? "Contracts expired" : State.PendingDecisionKind == "Injuries" ? "Old injuries" : "Unpaid wages");
        if (State.PendingDecisionKind == "Departures")
        {
            Text(CompanyWages.DepartureMessage(State), 30, 165, 1170, 270);
            Button("OK", 30, 470, 220, Acknowledge);
            return;
        }
        if (State.PendingDecisionKind == "Contracts" || State.PendingDecisionKind == "Injuries")
        {
            Text(State.PendingDecision, 30, 165, 1170, 270);
            Button("OK", 30, 470, 220, Acknowledge);
            return;
        }
        if (State.PendingDecisionKind == "Upkeep")
        {
            Text(CompanyEconomy.UpkeepWarning(State) + "\n\nGold " + State.Gold + " | Wage debt " +
                State.Characters.Where(c => c.Employment == CompanyEmployment.Employed).Sum(c => (long)c.Debt) +
                (State.Characters.Any(c => c.Employment == CompanyEmployment.Employed && c.Debt > 0) ?
                    "\n" + CompanyWages.WageMessage(CompanyEconomy.Threatened(State), false) : ""), 30, 165, 1170, 270);
            if (State.UpkeepDebt > 0) Button("Pay Upkeep " + State.UpkeepDebt, 30, 470, 350, () =>
            { view.Mutate(() => CompanyEconomy.PayUpkeep(State)); Acknowledge(); }, State.UpkeepDebt > 0 && State.Gold >= State.UpkeepDebt);
            Button("View company", 410, 470, 220, () => Company());
            Button("OK", 660, 470, 220, Acknowledge);
            return;
        }
        long total = State.Characters.Where(c => c.Employment == CompanyEmployment.Employed).Sum(c => (long)c.Debt);
        Text(State.PendingDecision + "\n\nGold: " + State.Gold + "   Total debt: " + total + "   Shortfall: " + Math.Max(0, total - State.Gold), 30, 165, 1170, 270);
        int group = CompanyEconomy.Threatened(State).Sum(c => c.Debt);
        Button("Pay threatened members: " + group, 30, 470, 350, () =>
        { view.Mutate(() => CompanyEconomy.PayThreatened(State)); Acknowledge(); }, group > 0 && State.Gold >= group);
        Button("View company", 410, 470, 220, () => Company());
        Button("OK", 660, 470, 220, Acknowledge);
    }
    void Acknowledge()
    { view.ResolveDecision(); }
}

internal sealed class CompanyPriorityDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    internal RectTransform Page;
    internal Func<bool> CanDrag;
    internal Action<int> Completed;
    internal Action<int> Preview;
    Vector2 startPointer, startPosition;
    bool dragging;

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (CanDrag == null || !CanDrag() || !RectTransformUtility.ScreenPointToLocalPointInRectangle(Page, eventData.position, eventData.pressEventCamera, out startPointer)) return;
        startPosition = ((RectTransform)transform).anchoredPosition;
        dragging = true; transform.SetAsLastSibling();
        if (Preview != null) Preview(Destination(eventData));
    }
    public void OnDrag(PointerEventData eventData)
    {
        Vector2 position;
        if (dragging && RectTransformUtility.ScreenPointToLocalPointInRectangle(Page, eventData.position, eventData.pressEventCamera, out position))
        {
            ((RectTransform)transform).anchoredPosition = startPosition + new Vector2(0, position.y - startPointer.y);
            if (Preview != null) Preview(Destination(eventData));
        }
    }
    public void OnEndDrag(PointerEventData eventData)
    {
        if (!dragging) return;
        dragging = false;
        Completed(Destination(eventData));
    }
    int Destination(PointerEventData eventData)
    {
        Vector2 position;
        if (CanDrag() && RectTransformUtility.ScreenPointToLocalPointInRectangle(Page, eventData.position, eventData.pressEventCamera, out position))
        {
            float y = Page.rect.yMax - position.y;
            if (y >= 210 && y <= 520) return Mathf.Clamp(Mathf.FloorToInt((y - 210) / 75), 0, 3);
        }
        return -1;
    }
}
