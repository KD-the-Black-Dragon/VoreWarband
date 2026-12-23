// Modified for the VoreWar mercenary-company conversion.
// 2026-12-19: Display each member's level-based treatment cost.
// 2026-12-05: Revise campaign balance, recovery and player feedback from playtesting.
// See CHANGES.md for the fork's change record and License.txt for GPL-3.0 terms.
// Modified for the VoreWar mercenary-company conversion.
// 2026-12-04: Use scrolling injury and treatment lists.
// 2026-11-25: Include accumulated damage among injury details.
// 2026-11-13: Keep shared member navigation available from injury details.
// 2026-11-12: Simplify injury and treatment screen text.
// 2026-11-12: Exclude the company leader from injury and treatment displays.
// 2026-11-12: Remove redundant injury explanations and town gold from recovery pages.
// 2026-11-05: Display the requested 10/20/30 percent HP recovery rates (spec 36).
// 2026-11-05: Separate faster general HP recovery from longer calendar-day injuries.
// See CHANGES.md and License.txt for GPL-3.0 terms.
// Added by the VoreWar mercenary-company conversion fork.
// 2026-11-04: Apply approved injury tiers, base-STR HP, healing ceilings and recovery rules (spec 33).
// 2026-11-01: Injury inspection and per-member town treatment with persistent recovery details (spec 11).
// 2026-11-02: Keep the town service column visible during treatment and use global campaign navigation (spec 14).
// See CHANGES.md for the fork change record and License.txt for GPL-3.0 terms.
using System;
using System.Linq;

internal sealed class CompanyRecoveryUI
{
    readonly CompanyCampaignView view;
    readonly CompanyManagementUI ui;
    CompanyCampaign State { get { return view.Campaign; } }
    internal CompanyRecoveryUI(CompanyCampaignView view, CompanyManagementUI ui) { this.view = view; this.ui = ui; }
    internal void Injuries(string id, int page = 0)
    {
        var c = State.Characters.Single(x => x.Id == id); ui.Clear(c.Unit.Name + " — injuries and recovery");
        ui.Text("HP " + c.Unit.Health + "/" + c.Unit.MaxHealth + " | " + CompanyInjuries.Summary(c.Unit) +
            (CompanyInjuries.Leader(c.Unit) ? "\nThe leader never develops permanent old injuries." : ""), 30, 140, 1190, 68);
        var injuries = c.Unit.Injuries.Select(CompanyInjuries.Description).ToList();
        if (CompanyInjuries.DamageTier(c.Unit) > 0) injuries.Insert(0, CompanyInjuries.DamageDescription(c.Unit));
        if (injuries.Count == 0) ui.Text("No injuries.", 30, 240, 1160, 80);
        ui.BeginList("injuries-" + id, 225, 300, injuries.Count * 57);
        for (int i = 0; i < injuries.Count; i++)
            ui.Text(injuries[i], 30, 225 + i * 57, 1170, 54);
        ui.EndList();
        ui.Button("Town treatment", 370, 535, 250, () => Treatment(), !State.Busy && State.Towns.Any(t => t.Tile == State.Position));
        ui.MemberNavigation(id, "Injuries");
    }
    internal void Treatment(int page = 0)
    {
        if (State.Preview || !State.Towns.Any(t => t.Tile == State.Position)) throw new InvalidOperationException("Visit a town for treatment.");
        ui.Clear("Town treatment", true);
        ui.Text("Pay for treatment.", 30, 140, 1190, 68);
        var members = State.Members.Select(m => State.Characters.Single(c => c.Id == m.CharacterId)).ToArray();
        page = 0;
        ui.BeginList("treatment", 225, 300, members.Length * 70);
        for (int i = 0; i < members.Length; i++)
        {
            var c = members[i]; int y = 225 + i * 70; int cost = CompanyInjuries.TreatmentCost(c.Unit);
            ui.Text(c.Unit.Name + " — HP " + c.Unit.Health + "/" + c.Unit.MaxHealth + "\n" + CompanyInjuries.Summary(c.Unit), 30, y, 750, 63);
            ui.Button("Injuries", 800, y, 160, () => Injuries(c.Id));
            ui.Button("Treat: " + cost, 985, y, 205, () =>
            {
                try { view.Mutate(() => CompanyInjuries.Treat(State, c.Id)); }
                catch { Treatment(page); throw; }
                Treatment(page);
            }, !State.Busy && State.Gold >= cost && CompanyInjuries.CanTreat(c.Unit));
        }
        ui.EndList();
    }
}
