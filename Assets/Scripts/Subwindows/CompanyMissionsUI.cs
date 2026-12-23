// Modified for the VoreWar mercenary-company conversion.
// 2026-12-19: Show contract difficulty relative to the company and seven-day deadlines.
// 2026-12-18: Allow the leader to enter reserve during deployment.
// 2026-12-07: Keep longer injury summaries readable after battle.
// 2026-12-06: Add campaign difficulty selection and score display.
// See CHANGES.md for the fork's change record and License.txt for GPL-3.0 terms.
// Modified for the VoreWar mercenary-company conversion.
// 2026-12-05: Present novice contracts and their fixed payouts clearly.
// 2026-12-05: Revise campaign balance, recovery and player feedback from playtesting.
// See CHANGES.md for the fork's change record and License.txt for GPL-3.0 terms.
// Added by the VoreWar mercenary-company conversion fork.
// 2026-12-04: Replace campaign list pagination with scrollable lists.
// 2026-12-03: Label varied wild encounters.
// 2026-12-02: Show standard and expected contract rewards for the current deployment.
// 2026-11-13: Separate ending overview and memorial, and simplify high-score ending labels.
// 2026-11-12: Simplify contract, deployment, memorial and road-event text.
// 2026-11-12: Remove redundant information from contract lists.
// 2026-11-10: Display ordinary and independent Grudge aftermath events in sequence (spec 40D narrative follow-up).
// 2026-11-09: Identify boss-objective contracts and mark the boss in the arrival-time roster (campaign mission expansion).
// 2026-11-09: Load and sort High Scores in the background so large archives never stall screen input (40E performance review).
// 2026-11-08: Show active battle deployment count and explain the eight-member limit (balance follow-up item 2).
// 2026-11-08: Hide contract rosters until target arrival and require battle after roster reveal (spec 09 follow-up).
// 2026-11-08: Qualify the global GameManager in retirement confirmation to avoid member-name shadowing (spec 40E build fix).
// 2026-11-08: Show retirement projections, terminal scores and persistent company history (spec 40E).
// 2026-11-07: Present concise revival and persisted post-battle trait outcomes (spec 40D).
// 2026-11-01: Contracts, final deployment, saved results/revival and active-campaign record views (specs 09–10).
// 2026-11-01: Show individual species labels in enemy and deployment rosters (09–10 feedback).
// 2026-11-01: Show recovering and old injuries during every final deployment review (spec 11).
// 2026-11-02: Add paged campaign help that returns to setup, pending decisions or results without advancing time (spec 12).
// 2026-11-02: Present approved duel choices/results and forced slug deployment without contract rewards or cancel bypass (spec 13).
// 2026-11-02: Use persistent navigation for campaign/contract pages and retain the town column in offer details (spec 14).
// 2026-11-02: Retire the separate campaign settings page in favor of normal Options (spec 14 feedback).
// 2026-11-03: Use the shared Help overlay without replacing the originating company or creator page (spec 20).
// See CHANGES.md for the fork change record and License.txt for GPL-3.0 terms.
using System;
using System.Collections;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

internal sealed class CompanyMissionsUI
{
    sealed class HistoryListing
    {
        internal CompanyHistoryStore.Catalog Catalog;
        internal CompanyHistoryRecord[] Records;
    }
    readonly CompanyCampaignView view;
    readonly CompanyManagementUI ui;
    Task<HistoryListing> historyLoad;
    int historyRequestId;
    CompanyHistoryStore.Catalog historyCatalog;
    CompanyHistoryRecord[] historyRecords;
    internal bool HistoryLoadPending { get; private set; }
    CompanyCampaign State { get { return view.Campaign; } }
    internal CompanyMissionsUI(CompanyCampaignView view, CompanyManagementUI ui) { this.view = view; this.ui = ui; }
    void Change(Action operation, Action redraw)
    {
        try { view.Mutate(operation); }
        catch { redraw(); throw; }
        redraw();
    }
    internal void Help(int page = 0, bool fromSetup = false, bool fromCreator = false)
    {
        global::State.GameManager.Menu.HelpUI.Open(page);
    }
    internal void Contracts(bool offers = false, int page = 0)
    {
        var town = State.Towns.FirstOrDefault(t => t.Tile == State.Position);
        ui.Clear(offers ? "Contracts — " + (town == null ? "visit a town" : town.Name) : "Active contracts", offers && town != null);
        var list = State.Contracts.Where(c => offers ? town != null && c.TownId == town.Id && c.Status == CompanyContractStatus.Offered : c.Status == CompanyContractStatus.Active).ToArray();
        if (list.Length == 0) ui.Text(offers ? "No offers are currently available." : "No active contracts. Visit a town for local offers.", 30, 220, 1150, 120);
        double activePower = list.Length > 0 ? CompanyContracts.ActivePower(State) : 0;
        double? referencePower = offers && list.Length > 0 ? (double?)CompanyContracts.OfferReferencePower(State) : null;
        page = 0;
        ui.BeginList("contracts-" + offers, 210, 330, list.Length * 75);
        for (int i = 0; i < list.Length; i++)
        {
            var c = list[i]; int y = 210 + i * 75;
            int standard = CompanyContracts.StandardReward(State, c, activePower, referencePower);
            int expected = CompanyContracts.ExpectedReward(State, c, activePower, referencePower);
            int adjustment = expected - standard;
            ui.Text((c.Objective == CompanyContractObjective.RoutBoss ? "Rout the boss" : "Rout enemy force") + " — " + CompanyContracts.DifficultyName(State, c, activePower, referencePower) +
                (c.Introductory ? " | " + expected + " gold" : " | Standard " + standard + " gold | Expected " + expected + " (" + (adjustment >= 0 ? "+" : "") + adjustment + ")") + "\n" +
                (offers ? CompanyContracts.DeadlineDays + " days after acceptance" : "Complete before day " + (c.Deadline + 1)) + " | Target (" + c.Tile % State.Width + ", " + c.Tile / State.Width + ")", 30, y, 750, 68, 15);
            if (offers) ui.Button("Accept", 790, y, 180, () => Change(() => CompanyContracts.Accept(State, c), () => Contracts(true, page)), !State.Busy);
            else ui.Button("Abandon", 790, y, 180, () => Abandon(c.Id), !State.Busy);
        }
        ui.EndList();
        ui.Button(offers ? "Active contracts" : "Town offers", 370, 550, 210, () => Contracts(!offers), offers || town != null);
    }
    void Abandon(string id)
    {
        var c = State.Contracts.Single(x => x.Id == id); ui.Clear("Abandon this contract?");
        ui.Text("Its target will disappear and reputation will decrease by " + c.Rating + ". This has the same penalty as missing the deadline.", 30, 180, 1150, 100);
        ui.Button("Abandon", 30, 350, 230, () => Change(() => CompanyContracts.Fail(State, c, true), () => Contracts()));
        ui.Button("Keep contract", 280, 350, 230, () => Contracts());
    }
    internal void Enemies(string id, int page = 0)
    {
        if (State.Battle == null || State.Battle.Phase != CompanyBattlePhase.Deployment || State.Battle.ContractId != id)
            throw new InvalidOperationException("Contract rosters are shown during final battle deployment.");
        var c = State.Contracts.Single(x => x.Id == id); ui.Clear((c.Objective == CompanyContractObjective.RoutBoss ? "Boss contract roster" : "Target roster") + " — rating " + c.Rating);
        var enemies = CompanyContracts.Survivors(State, c).ToArray();
        if (enemies.Length == 0) throw new InvalidOperationException("The enemy force is only available after reaching the target.");
        ui.BeginList("enemies-" + id, 205, 330, enemies.Length * 63);
        for (int i = 0; i < enemies.Length; i++)
        {
            var enemy = enemies[i]; var u = enemy.Unit; int y = 205 + i * 63;
            string gear = string.Join(", ", u.Items.Where(item => item != null).Select(item => item.Name).ToArray());
            ui.Text(u.Name + " — " + SpeciesPolicy.DisplayName(u.Race) + " Lv" + u.Level + " | HP " + u.Health + "/" + u.MaxHealth + "\nGear: " + gear, 30, y, 1180, 60, 17);
        }
        ui.EndList();
        ui.Button("Deployment", 380, 550, 180, () => Deployment());
    }
    internal void RoadEvent()
    {
        var occurrence = State.RoadEvent;
        if (occurrence == null || !CompanyRoadEvents.AwaitingChoice(State)) { view.ShowMap(); return; }
        ui.Clear("Practice duel");
        var participants = occurrence.ParticipantIds.Select(id => State.Characters.Single(c => c.Id == id).Unit.Name).ToArray();
        if (occurrence.Phase == CompanyRoadEventPhase.Result)
        {
            ui.Text(occurrence.Result, 30, 180, 1160, 200);
            ui.Button("OK", 30, 470, 220, () => Change(() => CompanyRoadEvents.Acknowledge(State), view.ShowMap));
            return;
        }
        ui.Text(participants[0] + " and " + participants[1] + " ask to duel with blunted practice weapons.\n\nAllow it?", 30, 180, 1160, 230);
        ui.Button("Allow the duel", 30, 470, 240, () => Change(() => CompanyRoadEvents.ResolveDuel(State, true), view.ShowMap));
        ui.Button("Decline", 295, 470, 220, () => Change(() => CompanyRoadEvents.ResolveDuel(State, false), view.ShowMap));
    }
    internal void Deployment(int page = 0)
    {
        var battle = State.Battle; var contract = battle.RoadEventId == null ? State.Contracts.Single(c => c.Id == battle.ContractId) : null;
        int activeCount = State.Members.Count(m => !m.Reserve);
        ui.Clear(contract == null ? "Wild encounter — final deployment" : contract.Introductory ? "Final deployment — Novice Contract" :
            (contract.Objective == CompanyContractObjective.RoutBoss ? "Final deployment — rout the boss" : "Final deployment — contract"));
        ui.Text("Choose active/reserve status now. Deploy up to " + CompanyBattleSession.MaximumCampaignBattleForceSize + " members. " +
            "Active: " + activeCount + "/" + CompanyBattleSession.MaximumCampaignBattleForceSize + ".\n" +
            CompanyBattleSession.Survivors(State, battle).Count() + " enemies | " + (contract == null ? "No contract payment" : CompanyContracts.ExpectedReward(State, contract) + " gold (estimated)"), 30, 140, 1180, 68);
        var members = State.Members.ToArray();
        page = 0;
        ui.BeginList("deployment", 230, 290, members.Length * 55);
        for (int i = 0; i < members.Length; i++)
        {
            var member = members[i]; var c = State.Characters.Single(x => x.Id == member.CharacterId); int y = 230 + i * 55;
            ui.Text(c.Unit.Name + " — " + SpeciesPolicy.DisplayName(c.Unit.Race) + " Lv" + c.Unit.Level + " | HP " + c.Unit.Health + "/" + c.Unit.MaxHealth + "\n" + CompanyInjuries.Summary(c.Unit), 30, y, 850, 48);
            ui.Button(member.Reserve ? "Reserve" : "Active", 940, y, 240,
                () => Change(() => member.Reserve = !member.Reserve, () => Deployment(page)));
        }
        ui.EndList();
        ui.Button("Enemy roster", 335, 535, 190, () => { if (contract == null) RoadEnemies(); else Enemies(contract.Id); });
        ui.Button("Begin battle", 545, 535, 200, view.LaunchBattle);
    }
    void RoadEnemies(int page = 0)
    {
        ui.Clear("Wild encounter");
        var enemies = CompanyBattleSession.Survivors(State, State.Battle).ToArray();
        ui.BeginList("road-enemies", 180, 355, enemies.Length * 65);
        for (int i = 0; i < enemies.Length; i++)
        {
            var unit = enemies[i].Unit;
            string gear = string.Join(", ", unit.Items.Where(item => item != null).Select(item => item.Name).ToArray());
            ui.Text(unit.Name + " | HP " + unit.Health + "/" + unit.MaxHealth + "\nGear: " + gear, 30, 180 + i * 65, 1180, 60);
        }
        ui.EndList();
        ui.Button("Deployment", 380, 550, 180, () => Deployment());
    }
    internal void Resume()
    {
        if (CompanyRoadEvents.AwaitingChoice(State)) { RoadEvent(); return; }
        if (State.Battle != null && State.Battle.Phase == CompanyBattlePhase.Deployment) { Deployment(); return; }
        if (State.Battle != null && State.Battle.Phase == CompanyBattlePhase.Summary)
        {
            ui.Clear("Battle results");
            int summaryHeight = Math.Max(350, (State.Battle.Summary.Count(ch => ch == '\n') + 4) * 26);
            ui.BeginList("battle-summary", 150, 350, summaryHeight);
            ui.Text(State.Battle.Summary, 30, 150, 1170, summaryHeight);
            ui.EndList();
            ui.Button("Continue", 30, 540, 230, () => Change(() => CompanyBattleSession.Acknowledge(State), Resume)); return;
        }
        if (State.Battle != null && State.Battle.Phase == CompanyBattlePhase.Revival)
        {
            ui.Clear("Company leader lost"); var town = CompanyBattleSession.RevivalTown(State); int cost = CompanyBattleSession.RevivalCost(State);
            var leader = State.Characters.Single(c => c.Id == State.LeaderId).Unit;
            ui.Text(leader.Name + " was digested during the last battle. The surviving company members travel swiftly to " + town.Name +
                " and pay " + cost + " gold for revival services.", 30, 180, 1170, 150);
            ui.Button("OK", 30, 540, 220, () => Change(() => CompanyBattleSession.Revive(State), Resume)); return;
        }
        if (State.Battle != null && State.Battle.Phase == CompanyBattlePhase.PostBattleEvent)
        {
            ui.Clear("After the battle");
            var outcome = State.Battle.PostBattleEvent;
            if (outcome == null) throw new InvalidOperationException("The post-battle event record is missing.");
            ui.Text(outcome.Description, 30, 180, 1170, 180);
            ui.Button("OK", 30, 540, 220, () => Change(() => CompanyBattleSession.AcknowledgePostBattle(State), Resume)); return;
        }
        if (State.Battle != null && State.Battle.Phase == CompanyBattlePhase.PostBattleGrudgeEvent)
        {
            ui.Clear("After the battle");
            var outcome = State.Battle.GrudgeEvent;
            if (outcome == null) throw new InvalidOperationException("The post-battle Grudge event record is missing.");
            ui.Text(outcome.Description, 30, 180, 1170, 180);
            ui.Button("OK", 30, 540, 220, () => Change(() => CompanyBattleSession.AcknowledgeGrudge(State), Resume)); return;
        }
        if (State.Ended) { Record(); return; }
        view.ShowMap();
    }
    internal void Record(int page = 0)
    {
        if (State.Ended) { EndingOverview(); return; }
        ui.Clear("Company record and memorial");
        var score = CompanyScoring.Calculate(State, false);
        string leaderName = State.Characters.Single(c => c.Id == State.LeaderId).Unit.Name;
        ui.Text(leaderName + " of " + CompanyHistoryStore.CompanyName(State.CompanyName) +
            "\nCurrent score projection " + ScoreText(score.FinalScore) +
            "\nDay " + State.ElapsedDays + " | Reputation " + State.Reputation + " | Gold earned " + State.TotalGoldEarned +
            " | Mercenaries hired " + State.MercenariesHired + " | Lost " + State.Memorial.Count +
            " | Contracts completed " + State.ContractsCompleted + " | Enemies defeated " + State.EnemiesDefeated +
            (State.LeaderDigestions > 0 ? " | Leader digestions " + State.LeaderDigestions : ""), 30, 140, 1180, 138, 16);
        if (State.Memorial.Count == 0) ui.Text("Empty... for now.", 30, 270, 1180, 65);
        ui.BeginList("memorial", 300, 240, State.Memorial.Count * 58);
        for (int i = 0; i < State.Memorial.Count; i++)
        {
            var m = State.Memorial[i]; ui.Text(m.Name + " — " + m.Species + " — day " + m.Day + "\n" + m.Fate, 30, 300 + i * 58, 1180, 55);
        }
        ui.EndList();
        ui.Button("High Scores", 360, 550, 210, () => HighScores());
    }

    void EndingOverview()
    {
        ui.Clear("Company ended");
        string archiveError = CompanyHistoryStore.ArchiveEnding(State);
        var score = CompanyScoring.Calculate(State, State.EndingKind == CompanyEndingKind.Wipeout);
        string leaderName = State.Characters.Single(c => c.Id == State.LeaderId).Unit.Name;
        ui.Text(leaderName + " of " + CompanyHistoryStore.CompanyName(State.CompanyName) +
            "\n" + (State.EndReason ?? "The company ended.") +
            "\nDay " + State.ElapsedDays + " | Reputation " + State.Reputation + " | Gold earned " + State.TotalGoldEarned +
            " | Mercenaries hired " + State.MercenariesHired + " | Lost " + State.Memorial.Count +
            " | Contracts completed " + State.ContractsCompleted + " | Enemies defeated " + State.EnemiesDefeated +
            (State.LeaderDigestions > 0 ? " | Leader digestions " + State.LeaderDigestions : "") +
            "\nFinal score " + ScoreText(score.FinalScore) + " (gold earned " + score.GoldPoints + ", days " + score.DaysPoints +
            ", losses " + score.MercenaryLossPenalty + ", leader digestions " + score.LeaderDigestionPenalty +
            (score.WipeoutMultiplier < 1 ? ", wipeout ×0.9" : "") + ", difficulty ×" + score.DifficultyMultiplier.ToString("0.0", CultureInfo.InvariantCulture) + ")" +
            (string.IsNullOrEmpty(archiveError) ? "" : "\n" + archiveError), 30, 140, 1180, 220, 16);
        EndingNavigation("Overview");
    }

    void EndingRecords(int page = 0)
    {
        page = Math.Max(0, Math.Min(page, Math.Max(0, (State.Memorial.Count - 1) / 5 * 5)));
        ui.Clear("Records");
        ui.BeginList("ending-records", 150, 375, State.Memorial.Count * 66);
        for (int i = 0; i < State.Memorial.Count; i++)
        {
            var m = State.Memorial[i];
            ui.Text(m.Name + " — " + m.Species + " — day " + m.Day + "\n" + m.Fate, 30, 150 + i * 66, 1180, 60);
        }
        ui.EndList();
        EndingNavigation("Records");
    }

    void EndingNavigation(string current)
    {
        ui.Button("Overview", 30, 590, 210, EndingOverview, current != "Overview");
        ui.Button("Records", 255, 590, 210, () => EndingRecords(), current != "Records" && State.Memorial.Count > 0);
        ui.Button("High Scores", 480, 590, 210, () => HighScores(), current != "High Scores");
        ui.Button("New campaign", 705, 590, 210, view.ShowSetup);
    }

    internal void RetirementPreview()
    {
        var town = State == null ? null : State.Towns.FirstOrDefault(t => t.Tile == State.Position);
        if (State == null || State.Ended || State.Busy || State.ElapsedDays < 14 || town == null)
            throw new InvalidOperationException("Company retirement is available in a town after Day 14.");
        var score = CompanyScoring.Calculate(State);
        ui.Clear("Retire company?", true);
        ui.Text("Company: " + CompanyHistoryStore.CompanyName(State.CompanyName) + "\n" +
            "Gold earned: +" + score.GoldPoints + "\nDays survived: +" + score.DaysPoints + " (maximum 100)\n" +
            "Mercenaries lost: " + score.MercenaryLossPenalty + " (" + State.Memorial.Count + " × −10)\n" +
            "Leader digestions: " + score.LeaderDigestionPenalty + " (" + State.LeaderDigestions + " × −20)\n" +
            "Difficulty: " + State.Difficulty + " (×" + score.DifficultyMultiplier.ToString("0.0", CultureInfo.InvariantCulture) + ")\nWipeout multiplier: ×1.0\n\nProjected final score: " + ScoreText(score.FinalScore), 30, 150, 1180, 260, 21);
        ui.Button("Continue to confirmation", 30, 490, 300, ConfirmRetirement);
    }

    void ConfirmRetirement()
    {
        var prompt = global::State.GameManager.CreateDialogBox();
        prompt.SetData(RetireCompany, "Yes", "No",
            "Retiring will end your game immediately. Are you sure?", RetirementPreview);
    }

    void RetireCompany()
    {
        if (State == null || State.Ended || State.Busy || State.ElapsedDays < 14 || !State.Towns.Any(t => t.Tile == State.Position))
            throw new InvalidOperationException("Company retirement is no longer available.");
        State.Ended = true; State.EndReason = "The company retired by choice."; State.EndingKind = CompanyEndingKind.Retired;
        State.EndingId = Guid.NewGuid().ToString("N");
        Record();
    }

    internal void HighScores(int page = 0, bool mainMenu = false)
    {
        int request = ++historyRequestId;
        string historyDirectory = CompanyHistoryStore.GetDirectoryPath();
        HistoryLoadPending = true;
        ui.Clear("High Scores", false, false);
        ui.Text("Loading company records...", 30, 140, 1180, 55);
        AddHistoryReturnButton(mainMenu);
        int pageRevision = ui.PageRevision;
        historyLoad = Task.Run(() => LoadHistory(historyDirectory));
        view.StartCoroutine(CompleteHighScores(historyLoad, request, pageRevision, page, mainMenu));
    }

    static HistoryListing LoadHistory(string historyDirectory)
    {
        var catalog = CompanyHistoryStore.ReadAll(historyDirectory);
        var records = catalog.Records.OrderByDescending(r => r.Score.FinalScore)
            .ThenByDescending(r => r.Day).ThenBy(r => r.CompanyName, StringComparer.OrdinalIgnoreCase).ToArray();
        return new HistoryListing { Catalog = catalog, Records = records };
    }

    IEnumerator CompleteHighScores(Task<HistoryListing> task, int request, int pageRevision, int page, bool mainMenu)
    {
        while (!task.IsCompleted)
        {
            if (request != historyRequestId) yield break;
            if (!ui.Page.activeSelf || ui.PageRevision != pageRevision)
            { HistoryLoadPending = false; yield break; }
            yield return null;
        }
        if (request != historyRequestId) yield break;
        if (!ui.Page.activeSelf || ui.PageRevision != pageRevision)
        { HistoryLoadPending = false; yield break; }

        HistoryLoadPending = false;
        if (task.IsFaulted || task.IsCanceled)
        {
            ui.Clear("High Scores", false, false);
            ui.Text("Company records could not be loaded. Try opening High Scores again.", 30, 140, 1180, 70);
            AddHistoryReturnButton(mainMenu);
            yield break;
        }
        historyCatalog = task.Result.Catalog;
        historyRecords = task.Result.Records;
        RenderHighScores(page, mainMenu);
    }

    void RenderHighScores(int page, bool mainMenu)
    {
        var catalog = historyCatalog;
        var records = historyRecords ?? new CompanyHistoryRecord[0];
        page = Math.Max(0, page);
        ui.Clear("High Scores", false, false);
        string description = records.Length == 0 ? "No company endings have been recorded yet." : "Completed company campaigns, ranked by final score.";
        description += (catalog.CorruptRecords > 0 ? " Some unreadable records were skipped." : "") +
            (catalog.PendingWrites > 0 ? " A final score is still saving." : "") +
            (catalog.FailedWrites > 0 ? " A final score could not be saved; return to its company record to retry." : "");
        ui.Text(description, 30, 140, 1180, 55);
        ui.BeginList("high-scores", 205, 330, records.Length * 68);
        for (int i = 0; i < records.Length; i++)
        {
            var record = records[i]; int y = 205 + i * 68;
            ui.Text((i + 1) + ". " + record.LeaderName + " of " + CompanyHistoryStore.CompanyName(record.CompanyName) +
                " — " + ScoreText(record.Score.FinalScore) + " points\nDay " + record.Day + " · " + record.EndingKind,
                30, y, 940, 58, 17);
            ui.Button("Details", 990, y + 5, 180, () => HistoryDetails(record.EndingId, 0, mainMenu));
        }
        ui.EndList();
        AddHistoryReturnButton(mainMenu);
    }

    void AddHistoryReturnButton(bool mainMenu)
    {
        if (!mainMenu && State != null && State.Ended) EndingNavigation("High Scores");
        else if (!mainMenu && State != null) ui.Button("Back to records", 370, 550, 220, () => Record());
        else if (mainMenu) ui.Button("Close", 370, 550, 180, view.Close);
    }

    void HistoryDetails(string endingId, int page, bool mainMenu)
    {
        var record = historyCatalog == null ? null : historyCatalog.Records.FirstOrDefault(r => r.EndingId == endingId);
        if (record == null) { HighScores(0, mainMenu); return; }
        ui.Clear("Company ending details", false, false);
        var score = record.Score;
        ui.Text(record.LeaderName + " of " + CompanyHistoryStore.CompanyName(record.CompanyName) + "\n" + record.EndReason +
            "\nFinal score: " + ScoreText(score.FinalScore) + "\n" +
            (record.ScoreFormulaVersion == "40E-3" || record.ScoreFormulaVersion == "40E-4" ? "Gold earned +" + score.GoldPoints : "Reputation +" + score.ReputationPoints) + " | Days +" + score.DaysPoints +
            " | Losses " + score.MercenaryLossPenalty + " | Leader digestions " + score.LeaderDigestionPenalty +
            " | Wipeout multiplier ×" + score.WipeoutMultiplier.ToString("0.0", CultureInfo.InvariantCulture) +
            (record.ScoreFormulaVersion == "40E-4" ? " | " + record.Difficulty + " ×" + score.DifficultyMultiplier.ToString("0.0", CultureInfo.InvariantCulture) : "") +
            "\nDay " + record.Day + " | Reputation " + record.Reputation + " | Gold earned " + record.TotalGoldEarned +
            " | Hired " + record.MercenariesHired + " | Lost " + record.MercenariesLost +
            " | Contracts " + record.ContractsCompleted + " | Enemies defeated " + record.EnemiesDefeated +
            " | Leader digestions " + record.LeaderDigestions + (record.Ironman ? " | Ironman" : "") +
            (record.DeveloperBalance ? " | Developer balance" : ""), 30, 140, 1180, 190, 16);
        var memorial = record.Memorial ?? new CompanyHistoryMemorial[0];
        if (memorial.Length == 0) ui.Text("No fallen mercenaries.", 30, 355, 1180, 45);
        ui.BeginList("history-" + endingId, 350, 185, memorial.Length * 57);
        for (int i = 0; i < memorial.Length; i++)
        {
            var fallen = memorial[i];
            ui.Text(fallen.Name + " — " + fallen.Species + " — day " + fallen.Day + "\n" + fallen.Fate, 30, 350 + i * 57, 1180, 54, 16);
        }
        ui.EndList();
        ui.Button("High Scores", 370, 550, 210, () => RenderHighScores(0, mainMenu));
        if (!mainMenu && State != null && State.Ended) EndingNavigation("High Scores");
    }

    static string ScoreText(double score) { return score.ToString("0.#", CultureInfo.InvariantCulture); }
}
