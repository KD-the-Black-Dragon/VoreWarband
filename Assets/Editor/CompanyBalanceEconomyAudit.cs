// Added by the VoreWar mercenary-company conversion fork.
// 2026-11-28: Measure combat damage and test bounded adaptive force budgets.
// 2026-11-27: Restore synthetic casualties between calibration battles.
// 2026-11-27: Compare mobile campaign policies with a synthetic protection allowance.
// 2026-11-27: Update calendar checks for the two-tier starting contract selection.
// 2026-11-25: Update existing calendar checks for individual weekly contract refresh.
// 2026-11-23: Verify smooth late difficulty, recovery offer floor, and road pressure.
// 2026-11-22: Keep synthetic shopping focused on recruits’ combat specialties.
// 2026-11-21: Handle encounters that already advance past their summary.
// 2026-11-09: Expect campaign rules version 7 after completed boss-force cleanup migration.
// 2026-11-09: Pass the optional enemy flag explicitly in synthetic reflected character creation.
// 2026-11-08: Check three spaced opening contracts and the post-opening rating floor (balance follow-up item 3).
// 2026-11-08: Adapt campaign diagnostics to deferred contract-force materialization (spec 09 follow-up).
// 2026-11-08: Validate the eight-slug power cap introduced in balance follow-up item 2.
// 2026-11-08: Compare campaign policies at an explicitly recorded roster size up to the battle deployment cap (item 4 simulation).
// 2026-11-09: Record generated sapient/animal counts for paired enemy-composition campaign simulations.
// 2026-11-09: Measure whether 4-sapient/2-animal forces fit each rating band before quality upgrades (focused feasibility run).
// 2026-11-09: Compare matched campaign histories with optional post-Day-100 pressure curves (balance follow-up).
// 2026-11-08: Verify calendar difficulty boundaries and record pressure in connected campaign simulations (spec 40F).
// 2026-11-08: Verify late road generation, current Ironman ending order and 40F campaign transitions (specs 40E–40F).
// 2026-11-05: Allow focused economy boundary verification for the integrated injury handoff (spec 38 phase D).
// 2026-11-05: Exercise upkeep boundaries and connected native economic campaign policies (spec 38 phase B).
// See CHANGES.md and License.txt for GPL-3.0 terms. Existing attribution remains applicable.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEngine;

public static partial class CompanyBalanceAudit
{
    [Serializable] public sealed class EconomicDay
    {
        public int day, gold, upkeep, upkeepDebt, wages, debt, members, levels, contracts, losses, reputation;
        public int hp, maxHp, injuries, oldInjuries, spentOnGear, spentOnHires, spentOnTreatment, departures, formerDebt;
        public int minOfferRating, maxOfferRating;
        public double power, calendarPressure;
    }
    [Serializable] public sealed class EconomicHistory
    {
        public string policy, folder, endReason, error, calendarCurve;
        public int seed, startingGold, startingDay, horizon, targetSize, battles, roadBattles, losses, gearDestroyed, notices, travelActions;
        public int restDays, spentOnGear, spentOnHires, spentOnTreatment, levelUps, earned, revivals;
        public int wagesPaid, upkeepPaid;
        public double adaptiveMultiplier = 1.2;
        public List<EconomicFight> fights = new List<EconomicFight>();
        public List<EconomicDay> days = new List<EconomicDay>();
    }
    [Serializable] public sealed class EconomicFight
    {
        public int day, rating, rounds, losses, restored, destroyedGear, gold, injuries, companyCount, enemyCount, enemySapients, enemyAnimals;
        public bool road, completed, ended;
        public int calendarAgeDays;
        public double companyPower, enemyPower, calendarPressure;
        public double cumulativeDamageRatio, lostMercenaryPowerRatio, adaptiveBefore, adaptiveAfter;
    }
    [Serializable] public sealed class EconomicReport
    {
        public bool complete;
        public int startingGold, initialUpkeep, weeklyUpkeepIncrease;
        public long lateOfferRefreshMilliseconds;
        public string wageCurve;
        public List<string> checks = new List<string>();
        public List<EconomicHistory> histories = new List<EconomicHistory>();
        public string assumptions;
    }
    [Serializable] public sealed class CompositionFeasibilityReport
    {
        public bool complete;
        public string method;
        public List<CompositionRatingResult> ratings = new List<CompositionRatingResult>();
    }
    [Serializable] public sealed class CompositionRatingResult
    {
        public int rating, samples, successfulGenerations, compositionPools, generatedForcesInBand, generatedExactMix, feasibleCandidatePools, impossibleCandidatePools;
        public long inBandCandidateMixes;
        public double budget, lowerBound, upperBound, meanCandidateMinPower, meanCandidateMaxPower, meanGeneratedPower;
        public double meanClosestDistanceFromBudget, bestDistanceFromBudget, worstDistanceFromBudget;
        public int insufficientSapientPools, insufficientAnimalPools, generationErrors;
    }
    static EconomicReport economicReport;
    static void EconomicCheck(bool condition, string description)
    {
        if (!condition) throw new InvalidOperationException(description);
        economicReport.checks.Add(description);
    }
    static void WriteEconomy()
    { File.WriteAllText(Path.Combine(report.directory, "economy-campaigns.json"), JsonUtility.ToJson(economicReport, true)); }

    static IEnumerator EconomyCampaigns()
    {
        if (Environment.GetCommandLineArgs().Contains("-balanceCompositionFeasibility"))
        {
            var feasibility = CompositionFeasibility();
            while (feasibility.MoveNext()) yield return feasibility.Current;
            yield break;
        }
        economicReport = new EconomicReport { assumptions =
            "Connected native campaigns. No sponsored capital, free healing, invented victories or discarded losses. " +
            "Actual generated terrain is traversed by minimum-action routes with six actions per day; current road events run. " +
            "Native AI controls combat and settlements retain deaths, destroyed equipment, injuries, XP and revival fees. " +
            "Policies explicitly pay affordable upkeep first, then full individual debts in roster order. Practice duels are declined. " +
            "Recovery thresholds, elective advancement, shopping and selection policies are specified by each policy name. " +
            "Day 90 is recorded inside each 180-day history. Survival at either cutoff is censored, not proof of sustainability. " +
            "Calendar curve comparisons preserve the production curve through enrolled day 100, then scale only the additional pressure accumulated after that day." };
        if (Environment.GetCommandLineArgs().Contains("-balanceAdaptive"))
            economicReport.assumptions += " Experimental adaptive contract budget: starts at 120%, changes +5% for <20% cumulative damage, -5% for >=75% damage or a mercenary loss, -15% for >=30% mercenary power lost, bounded at 80% and the requested ceiling. Rating-1 contracts and road battles do not update it; existing enemy forces are not regenerated. Damage evidence can include overkill and temporary HP. These assumptions are not player rules. An optional relative floor uses active company power; it is an additional experimental setting.";
        int shieldPercent = IntArgument("-balanceCompanyShield", 0);
        if (shieldPercent < 0 || shieldPercent > 50) throw new ArgumentOutOfRangeException("Synthetic company protection must be 0–50 percent.");
        if (shieldPercent > 0) economicReport.assumptions += " Sensitivity only: company units receive a one-time " + shieldPercent + "% HP shield each battle; this is not human retreat behavior.";
        int enemyBoost = IntArgument("-balanceEnemyBoost", 0);
        if (enemyBoost < 0 || enemyBoost > 10) throw new ArgumentOutOfRangeException("Synthetic enemy rating boost must be 0–10.");
        if (enemyBoost > 0) economicReport.assumptions += " Synthetic candidate: contract enemy generation temporarily uses rating +" + enemyBoost + " except for rating 1; quoted rating, reward and XP remain unchanged. This does not modify player builds.";
        if (Environment.GetCommandLineArgs().Contains("-balanceRestoreLosses"))
            economicReport.assumptions += " Synthetic casualty restoration returns lost deployed members and their pre-battle equipment after recording the real outcome, including undoing company endings caused by battle. Surviving members keep injuries and XP; restored members revert to pre-battle condition. This removes permanent losses and replacement costs from the campaign model.";
        economicReport.startingGold = (int)G(T("CompanyEconomy"), "StartingGold");
        economicReport.initialUpkeep = (int)G(T("CompanyEconomy"), "InitialUpkeep");
        economicReport.weeklyUpkeepIncrease = (int)G(T("CompanyEconomy"), "WeeklyUpkeepIncrease");
        economicReport.wageCurve = "Base + 3n + 2nÃ‚Â² + 2max(0,n-3)Ã‚Â³; n=level-1";
        bool calendarOnly = Environment.GetCommandLineArgs().Contains("-balanceCalendarOnly");
        bool skipLegacyBoundaries = Environment.GetCommandLineArgs().Contains("-balanceSkipLegacyEconomyBoundaries");
        if (!calendarOnly && !skipLegacyBoundaries) CheckEconomyBoundaries();
        CheckCalendarBoundaries();
        WriteEconomy();
        if (calendarOnly || Environment.GetCommandLineArgs().Contains("-balanceBoundariesOnly"))
        {
            economicReport.complete = true;
            WriteEconomy();
            yield break;
        }
        int first = IntArgument("-balanceSeedStart", 4101), count = IntArgument("-balanceSeedCount", 4);
        int horizon = IntArgument("-balanceDays", 180);
        if (count < 1 || count > 20 || horizon < 1 || horizon > 730) throw new ArgumentOutOfRangeException("Economic history limits");
        int rosterOverride = IntArgument("-balanceRosterSize", 0);
        int maximumRoster = (int)G(T("CompanyBattleSession"), "MaximumCampaignBattleForceSize");
        if (rosterOverride < 0 || rosterOverride > maximumRoster) throw new ArgumentOutOfRangeException("Economic roster size must be within the battle deployment cap");
        string curvesArgument = StringArgument("-balanceCalendarCurves");
        var calendarCurves = (curvesArgument == null ? "current" : curvesArgument).Split(',');
        foreach (string curve in calendarCurves)
            CalendarPressureCurveTransform(curve); // Validate names before starting any synthetic history.
        var policies = new[] { "balanced", "mobile-balanced", "basic-all", "favorite-veteran", "gear-first", "grow", "conservative", "risky", "bank-levels", "leader-only", "slow-field", "tour", "role-ranged", "role-magic", "role-melee" };
        string only = StringArgument("-balancePolicy");
        foreach (int seed in Enumerable.Range(first, count))
            foreach (string curve in calendarCurves)
                foreach (string policy in policies.Where(name => only == null || only.Split(',').Contains(name)))
            {
                int policyHorizon = new[] { "balanced", "mobile-balanced", "risky", "bank-levels", "leader-only" }.Contains(policy) ? horizon : Math.Min(90, horizon);
                int defaultTargetSize = policy == "leader-only" ? 1 : policy == "grow" ? 5 : 3;
                int targetSize = rosterOverride > 0 ? rosterOverride : defaultTargetSize;
                var row = new EconomicHistory { policy = policy, calendarCurve = curve, seed = seed, horizon = policyHorizon, targetSize = targetSize,
                    folder = Path.Combine(report.directory, seed + "-" + policy) };
                if (calendarCurves.Length > 1) row.folder = Path.Combine(report.directory, curve, seed + "-" + policy);
                Directory.CreateDirectory(row.folder); economicReport.histories.Add(row); WriteEconomy();
                try
                {
                    SetCalendarPressureAuditTransform(CalendarPressureCurveTransform(curve));
                    var steps = EconomicCampaign(row);
                    try
                    {
                        while (steps.MoveNext()) yield return steps.Current;
                    }
                    finally { CleanupBattle(); WriteEconomy(); }
                }
                finally { SetCalendarPressureAuditTransform(null); }
                UnityEngine.Debug.Log("Economic history " + seed + " " + policy + " days=" + row.days.Last().day + " end=" + row.endReason);
            }
        economicReport.complete = true; WriteEconomy();
    }

    static Func<int, double, double> CalendarPressureCurveTransform(string name)
    {
        if (name == "current") return null;
        double pivot = (double)C(T("CompanyContracts"), "CalendarPressureForAge", 100);
        double multiplier;
        if (name == "late-1.5x") multiplier = 1.5;
        else if (name == "late-2x") multiplier = 2.0;
        else throw new ArgumentException("Calendar curve must be current, late-1.5x, or late-2x.");
        return (age, pressure) => age <= 100 ? pressure : pivot + (pressure - pivot) * multiplier;
    }
    static void SetCalendarPressureAuditTransform(Func<int, double, double> transform)
    {
        var field = T("CompanyContracts").GetField("CalendarPressureAuditTransform", Flags);
        if (field == null) throw new MissingFieldException("CompanyContracts.CalendarPressureAuditTransform");
        field.SetValue(null, transform);
    }

    static IEnumerator CompositionFeasibility()
    {
        int firstSeed = IntArgument("-balanceCompositionSeedStart", 9801);
        int seedCount = IntArgument("-balanceCompositionSeedCount", 40);
        if (seedCount < 1 || seedCount > 200) throw new ArgumentOutOfRangeException("Composition feasibility sample count");
        var result = new CompositionFeasibilityReport
        {
            method = "For each seeded campaign and rating, duplicate the production 48-candidate pool from an identical saved RNG state. Exhaustively test every four-sapient plus two-animal combination against the existing 92%-108% force power band, then compare with the production generator's selected force. The opening rating-one contracts intentionally remain low-force onboarding and are not required to deploy six enemies."
        };
        var output = Path.Combine(report.directory, "composition-feasibility.json");
        var contractsType = T("CompanyContracts");
        var speciesPolicy = T("SpeciesPolicy");
        Array races = (Array)C(speciesPolicy, "GetAvailable", Enum.Parse(T("SpeciesUse"), "Enemy"));
        if (races.Length < 3) throw new InvalidOperationException("Composition analysis requires the curated sapient and animal enemy pool.");
        double formation = (double)C(T("CompanyPower"), "FormationMultiplier", 6);

        for (int rating = 1; rating <= 5; rating++)
        {
            var row = new CompositionRatingResult
            {
                rating = rating,
                budget = (double)C(contractsType, "Budget", rating)
            };
            row.lowerBound = row.budget * .92;
            row.upperBound = row.budget * 1.08;
            row.bestDistanceFromBudget = double.MaxValue;
            result.ratings.Add(row);

            for (int sample = 0; sample < seedCount; sample++)
            {
                int seed = firstSeed + sample + rating * 100000;
                var source = Fresh(seed, new[] { sample % 3 }, 1, 1, false);
                var generationState = Clone(source);
                var candidateState = Clone(source);
                IList generated = null;
                try
                {
                    generated = (IList)C(contractsType, "Generate", generationState, rating);
                }
                catch (Exception)
                {
                    row.generationErrors++;
                }
                if (generated != null) row.successfulGenerations++;

                var sapientPower = new List<double>();
                var animalPower = new List<double>();
                for (int i = 0; i < 48; i++)
                {
                    var race = (Race)races.GetValue((int)C(candidateState, "Next", races.Length));
                    object character = C(contractsType, "Enemy", candidateState, race, rating);
                    Unit unit = U(character);
                    double power = (double)C(contractsType, "Power", unit);
                    string kind = C(speciesPolicy, "GetKind", G(unit, "Race")).ToString();
                    if (kind == "Sapient") sapientPower.Add(power);
                    else if (kind == "Animal") animalPower.Add(power);
                }

                row.samples++;
                if (sapientPower.Count < 4) row.insufficientSapientPools++;
                if (animalPower.Count < 2) row.insufficientAnimalPools++;
                if (sapientPower.Count >= 4 && animalPower.Count >= 2)
                {
                    row.compositionPools++;
                    double min = double.MaxValue, max = double.MinValue, closest = double.MaxValue;
                    long inBandForPool = 0;
                    double targetSum = row.budget / formation;
                    double lowerSum = row.lowerBound / formation, upperSum = row.upperBound / formation;
                    double[] animalPairs = new double[animalPower.Count * (animalPower.Count - 1) / 2];
                    int pairIndex = 0;
                    for (int i = 0; i < animalPower.Count - 1; i++)
                        for (int j = i + 1; j < animalPower.Count; j++) animalPairs[pairIndex++] = animalPower[i] + animalPower[j];
                    Array.Sort(animalPairs);

                    for (int a = 0; a < sapientPower.Count - 3; a++)
                        for (int b = a + 1; b < sapientPower.Count - 2; b++)
                            for (int c = b + 1; c < sapientPower.Count - 1; c++)
                                for (int d = c + 1; d < sapientPower.Count; d++)
                                {
                                    double sum = sapientPower[a] + sapientPower[b] + sapientPower[c] + sapientPower[d];
                                    double minPower = (sum + animalPairs[0]) * formation;
                                    double maxPower = (sum + animalPairs[animalPairs.Length - 1]) * formation;
                                    if (minPower < min) min = minPower;
                                    if (maxPower > max) max = maxPower;
                                    double desiredPair = targetSum - sum;
                                    int near = LowerBound(animalPairs, desiredPair);
                                    if (near < animalPairs.Length)
                                    {
                                        double candidate = (sum + animalPairs[near]) * formation;
                                        double distance = Math.Abs(candidate - row.budget);
                                        if (distance < closest) closest = distance;
                                    }
                                    if (near > 0)
                                    {
                                        double candidate = (sum + animalPairs[near - 1]) * formation;
                                        double distance = Math.Abs(candidate - row.budget);
                                        if (distance < closest) closest = distance;
                                    }
                                    int first = LowerBound(animalPairs, lowerSum - sum);
                                    int past = UpperBound(animalPairs, upperSum - sum);
                                    long matches = Math.Max(0, past - first);
                                    inBandForPool += matches;
                                    row.inBandCandidateMixes += matches;
                                }

                    row.meanCandidateMinPower += min;
                    row.meanCandidateMaxPower += max;
                    row.meanClosestDistanceFromBudget += closest;
                    if (closest < row.bestDistanceFromBudget) row.bestDistanceFromBudget = closest;
                    if (closest > row.worstDistanceFromBudget) row.worstDistanceFromBudget = closest;
                    if (inBandForPool > 0) row.feasibleCandidatePools++;
                    else row.impossibleCandidatePools++;
                }
                else row.impossibleCandidatePools++;

                if (generated != null)
                {
                    double generatedPower = 0;
                    int generatedSapients = 0, generatedAnimals = 0;
                    foreach (object character in generated)
                    {
                        Unit unit = U(character);
                        generatedPower += (double)C(contractsType, "Power", unit);
                        string kind = C(speciesPolicy, "GetKind", G(unit, "Race")).ToString();
                        if (kind == "Sapient") generatedSapients++;
                        else if (kind == "Animal") generatedAnimals++;
                    }
                    generatedPower *= (double)C(T("CompanyPower"), "FormationMultiplier", generated.Count);
                    row.meanGeneratedPower += generatedPower;
                    if (generatedPower >= row.lowerBound && generatedPower <= row.upperBound) row.generatedForcesInBand++;
                    if (generatedSapients == 4 && generatedAnimals == 2) row.generatedExactMix++;
                }
                if (sample % 5 == 4) { File.WriteAllText(output, JsonUtility.ToJson(result, true)); yield return null; }
            }

            if (row.samples > 0)
            {
                row.meanGeneratedPower /= Math.Max(1, row.successfulGenerations);
                row.meanCandidateMinPower /= Math.Max(1, row.compositionPools);
                row.meanCandidateMaxPower /= Math.Max(1, row.compositionPools);
                row.meanClosestDistanceFromBudget /= Math.Max(1, row.compositionPools);
            }
            if (row.bestDistanceFromBudget == double.MaxValue) row.bestDistanceFromBudget = 0;
            File.WriteAllText(output, JsonUtility.ToJson(result, true));
            yield return null;
        }
        result.complete = true;
        File.WriteAllText(output, JsonUtility.ToJson(result, true));
    }

    static int LowerBound(double[] sorted, double value)
    {
        int low = 0, high = sorted.Length;
        while (low < high) { int middle = low + (high - low) / 2; if (sorted[middle] < value) low = middle + 1; else high = middle; }
        return low;
    }

    static int UpperBound(double[] sorted, double value)
    {
        int low = 0, high = sorted.Length;
        while (low < high) { int middle = low + (high - low) / 2; if (sorted[middle] <= value) low = middle + 1; else high = middle; }
        return low;
    }

    static object Solo(int seed)
    { return Fresh(seed, new[] { seed % 3 }, 1, 1, false); }
    static void CheckCalendarBoundaries()
    {
        Type contracts = T("CompanyContracts");
        Func<int, double> pressureAt = day => (double)C(contracts, "CalendarPressureForAge", day);
        double day20 = pressureAt(20), day21 = pressureAt(21), day28 = pressureAt(28),
            day35 = pressureAt(35), day42 = pressureAt(42), day100 = pressureAt(100), day1000 = pressureAt(1000), day1007 = pressureAt(1007);
        EconomicCheck(day20 == 0 && day21 == 0, "Calendar pressure preserves the first 21 enrolled days");
        EconomicCheck(day28 > 0 && day28 < 1 && day35 > day28, "Pressure begins gently during days 21–28 and continues rising");
        EconomicCheck(day35 - day28 > day28 && day42 - day35 > day35 - day28,
            "Early weekly difficulty increases accelerate rather than repeat a fixed increment");
        EconomicCheck(Math.Abs(day100 - 4.886) < .001 && day1000 > 190 && day1007 > day1000,
            "Provisional curve reaches moderate pressure near day 100 and extreme, increasing pressure near day 1000");
        double day99 = pressureAt(99), day101 = pressureAt(101), day150 = pressureAt(150), day200 = pressureAt(200);
        EconomicCheck(Math.Abs(day150 - 12.69615) < .001 && Math.Abs(day200 - 28.75615) < .001 &&
            day101 - day100 > day100 - day99 && day101 - day100 < .1,
            "Late pressure starts continuously after day 100 and accelerates to the agreed provisional values");
        double road150 = (double)C(contracts, "RoadEncounterMultiplier", day150);
        double road200 = (double)C(contracts, "RoadEncounterMultiplier", day200);
        EconomicCheck(road150 > 1 && road200 > road150 && road200 < 4,
            "Late calendar pressure also scales road encounters within their existing cap");
        double encounter28 = (double)C(contracts, "RoadEncounterMultiplier", day28);
        double encounter100 = (double)C(contracts, "RoadEncounterMultiplier", day100);
        double encounter1000 = (double)C(contracts, "RoadEncounterMultiplier", day1000);
        EconomicCheck(encounter28 > 1 && encounter100 > encounter28 && encounter1000 > encounter100 && encounter1000 <= 4,
            "Road encounters receive a separate gradual calendar component with a bounded encounter-only multiplier");
        var lateRoad = Fresh(40603, new[] { 0, 1, 2 }, 1, 1, false);
        S(lateRoad, "ElapsedDays", 1000);
        int oldTile = (int)G(lateRoad, "Position");
        int travelTile = ((IEnumerable)C(T("CompanyWorldGeneration"), "Neighbors", lateRoad, oldTile)).Cast<int>()
            .First(tile => !L(lateRoad, "Towns").Cast<object>().Any(t => (int)G(t, "Tile") == tile));
        EconomicCheck((bool)C(lateRoad, "Move", travelTile), "Synthetic late campaign can take the triggering road move");
        object lateRoadEvent = null;
        for (uint seed = 1; seed < 10000 && lateRoadEvent == null; seed++)
        {
            S(lateRoad, "RandomState", seed); S(lateRoad, "NextRoadEventDay", 0); S(lateRoad, "RoadEvent", null);
            C(T("CompanyRoadEvents"), "AfterTravel", lateRoad, oldTile);
            object candidate = G(lateRoad, "RoadEvent");
            if (candidate != null && G(candidate, "Kind").ToString() == "SpitterSlugs") lateRoadEvent = candidate;
        }
        int maximumSlugCount = (int)G(T("CompanyBattleSession"), "MaximumCampaignBattleForceSize");
        double requestedSlugTarget = (double)C(T("CompanyRoadEvents"), "EncounterPower", lateRoad) * encounter1000;
        EconomicCheck(lateRoadEvent != null && (int)G(lateRoadEvent, "CalendarAgeDays") == 1000 &&
            Math.Abs((double)G(lateRoadEvent, "CalendarPressure") - day1000) < .000001 &&
            (double)G(lateRoadEvent, "TargetPower") > 0 && (double)G(lateRoadEvent, "TargetPower") <= requestedSlugTarget + .000001 &&
            L(lateRoadEvent, "EnemyIds").Count > 0 && L(lateRoadEvent, "EnemyIds").Count <= maximumSlugCount,
            "A real day-1000 road move generates a recorded slug encounter within its pressure-scaled, eight-unit-capped budget");
        int offerFloor = (int)C(contracts, "MinimumOfferRating", 500.0, 20);
        EconomicCheck(offerFloor == 6 && (double)C(contracts, "Budget", offerFloor) >= 200 &&
            (double)C(contracts, "Budget", offerFloor - 1) < 200, "Company-relative offer floor stays at or above the provisional 40% capability band");

        var state = Fresh(40601, new[] { 0, 1, 2 }, 1, 1, false);
        EconomicCheck((int)G(state, "CompanyRulesVersion") == 7 && (int)G(state, "CalendarDifficultyStartDay") == 0,
            "New campaigns enroll on their first day using the current difficulty rules");
        var town = L(state, "Towns").Cast<object>().Single(t => (int)G(t, "Tile") == (int)G(state, "Position"));
        EconomicCheck((int)C(contracts, "OfferRating", state, 0, day100, 0.0, 20) == 4 &&
            (int)C(contracts, "OfferRating", state, 0, day150, 0.0, 20) == 8,
            "The easiest new offer gains half of calendar pressure, rounded down");
        var initial = L(state, "Contracts").Cast<object>().Where(c => (string)G(c, "TownId") == Id(town)).ToArray();
        int openingMin = (int)G(contracts, "OpeningTargetMinDistance"), openingMax = (int)G(contracts, "OpeningTargetMaxDistance");
        int[] openingTargets = initial.Select(c => (int)G(c, "Tile")).ToArray();
        EconomicCheck(initial.Length == 4 && initial.Count(c => (int)G(c, "Rating") == 1) == 2 &&
            initial.Count(c => (int)G(c, "Rating") == 2) == 2 && initial.All(c => (int)G(c, "DifficultyRevision") == 1 &&
            (int)G(c, "CalendarAgeDays") == 0 && (double)G(c, "CalendarPressure") == 0),
            "The opening town offers two rating-one and two rating-two contracts");
        EconomicCheck(initial.All(c => (int)C(contracts, "Distance", state, (int)G(c, "Tile"), (int)G(town, "Tile")) >= openingMin &&
            (int)C(contracts, "Distance", state, (int)G(c, "Tile"), (int)G(town, "Tile")) <= openingMax) &&
            openingTargets.SelectMany((a, i) => openingTargets.Skip(i + 1).Select(b => (int)C(contracts, "Distance", state, a, b)))
                .All(distance => distance >= (int)G(contracts, "OpeningTargetMinSeparation")),
            "Opening targets require meaningful travel and are spatially separated");
        var accepted = initial[0]; S(accepted, "Status", Enum.Parse(G(accepted, "Status").GetType(), "Active"));
        int acceptedRating = (int)G(accepted, "Rating"), acceptedReward = (int)G(accepted, "Reward");
        double acceptedPower = (double)G(accepted, "Power"); var acceptedEnemies = L(accepted, "EnemyIds").Cast<string>().ToArray();
        S(state, "ElapsedDays", 28); S(town, "ContractRefreshDay", 1); C(contracts, "EnsureTown", state, town);
        var refreshed = L(state, "Contracts").Cast<object>().Where(c => (string)G(c, "TownId") == Id(town) &&
            G(c, "Status").ToString() == "Offered").ToArray();
        EconomicCheck(refreshed.Length == 4 && refreshed.Count(c => (int)G(c, "CalendarAgeDays") == 28 &&
            Math.Abs((double)G(c, "CalendarPressure") - day28) < .000001 && (int)G(c, "DifficultyRevision") == 1) == 1 &&
            refreshed.Count(c => (int)G(c, "CalendarAgeDays") == 0) == 3,
            "A weekly refresh adds one offer and preserves existing offers");
        EconomicCheck((int)G(accepted, "Rating") == acceptedRating && (int)G(accepted, "Reward") == acceptedReward &&
            (double)G(accepted, "Power") == acceptedPower && L(accepted, "EnemyIds").Cast<string>().SequenceEqual(acceptedEnemies),
            "A refresh does not rewrite an accepted contract, its quote or deferred roster state");
        var postOpening = Fresh(40602, new[] { 0, 1, 2 }, 1, 1, false);
        S(postOpening, "ContractsCompleted", 2); S(postOpening, "Reputation", 3);
        var postOpeningTown = L(postOpening, "Towns").Cast<object>().Single(t => (int)G(t, "Tile") == (int)G(postOpening, "Position"));
        S(postOpening, "ElapsedDays", 7); S(postOpeningTown, "ContractRefreshDay", 1); C(contracts, "EnsureTown", postOpening, postOpeningTown);
        var postOpeningOffers = L(postOpening, "Contracts").Cast<object>().Where(c => (string)G(c, "TownId") == Id(postOpeningTown) &&
            G(c, "Status").ToString() == "Offered").ToArray();
        EconomicCheck(postOpeningOffers.Length == 4 && postOpeningOffers.Count(c => (int)G(c, "CalendarAgeDays") == 7 && (int)G(c, "Rating") == 2) == 1,
            "A weekly offer after the opening begins at rating two while older offers remain");
        S(postOpening, "Reputation", 0);
        EconomicCheck((int)C(contracts, "MinimumOfferRatingForState", postOpening, 0.0, 1) == 1,
            "The opening progression does not bypass the player's reputation ceiling after reputation loss");
        var roundTrip = Clone(state); C(T("CompanyCampaignSave"), "RequireHealthPreserved", state, roundTrip);
        EconomicCheck((int)G(roundTrip, "CalendarDifficultyStartDay") == 0 &&
            L(roundTrip, "Contracts").Cast<object>().Where(c => (int)G(c, "DifficultyRevision") == 1).All(c =>
                (int)G(c, "CalendarAgeDays") == 0 || (int)G(c, "CalendarAgeDays") == 28),
            "Difficulty epoch and generated-offer provenance survive save/resume");

        var generationTimer = Stopwatch.StartNew();
        S(state, "ElapsedDays", 1000); S(town, "ContractRefreshDay", 1); C(contracts, "EnsureTown", state, town);
        generationTimer.Stop(); economicReport.lateOfferRefreshMilliseconds = generationTimer.ElapsedMilliseconds;
        var lateOffers = L(state, "Contracts").Cast<object>().Where(c => (string)G(c, "TownId") == Id(town) &&
            G(c, "Status").ToString() == "Offered").ToArray();
        EconomicCheck(lateOffers.Length > 0 && lateOffers.Any(c => (int)G(c, "CalendarAgeDays") == 1000 &&
            Math.Abs((double)G(c, "CalendarPressure") - day1000) < .000001 && (int)G(c, "Rating") > 100),
            "Synthetic day-1000 offer refresh produces valid high-pressure contracts and records bounded provenance");
        WriteEconomy();

        var legacy = Clone(state); S(legacy, "CompanyRulesVersion", 4); S(legacy, "ElapsedDays", 100);
        S(legacy, "CalendarDifficultyStartDay", 0);
        foreach (var contract in L(legacy, "Contracts"))
        { S(contract, "DifficultyRevision", 0); S(contract, "CalendarAgeDays", 0); S(contract, "CalendarPressure", 0.0); }
        int legacyGold = (int)G(legacy, "Gold"); var preservedActive = L(legacy, "Contracts").Cast<object>().Single(c => G(c, "Status").ToString() == "Active");
        int legacyRating = (int)G(preservedActive, "Rating"), legacyReward = (int)G(preservedActive, "Reward");
        var legacyEnemies = L(preservedActive, "EnemyIds").Cast<string>().ToArray();
        C(T("CompanyEconomy"), "Bind", legacy); C(contracts, "Validate", legacy);
        EconomicCheck((int)G(legacy, "CompanyRulesVersion") == 7 && (int)G(legacy, "CalendarDifficultyStartDay") == 100 &&
            (double)C(contracts, "CalendarPressure", legacy) == 0, "A pre-40F campaign receives a fresh protected enrollment without a late-game jump");
        EconomicCheck((int)G(legacy, "Gold") == legacyGold && (int)G(preservedActive, "Rating") == legacyRating &&
            (int)G(preservedActive, "Reward") == legacyReward && L(preservedActive, "EnemyIds").Cast<string>().SequenceEqual(legacyEnemies) &&
            (int)G(preservedActive, "DifficultyRevision") == 0, "Legacy campaign funds, active contracts and untagged generated forces remain unchanged");

        var road = Fresh(40602, new[] { 0, 1, 2 }, 1, 1, false);
        var enemy = C(contracts, "Enemy", road, Race.SpitterSlugs, 1);
        S(enemy, "Employment", Enum.Parse(G(enemy, "Employment").GetType(), "Unavailable")); U(enemy).Side = 1; L(road, "Characters").Add(enemy);
        Type roadType = T("CompanyRoadEvent"); var occurrence = Activator.CreateInstance(roadType, true);
        S(occurrence, "Id", Guid.NewGuid().ToString("N")); S(occurrence, "Kind", Enum.Parse(T("CompanyRoadEventKind"), "SpitterSlugs"));
        S(occurrence, "Phase", Enum.Parse(T("CompanyRoadEventPhase"), "Closed")); S(occurrence, "Tile", (int)G(road, "Position"));
        S(occurrence, "Rating", 1); S(occurrence, "DifficultyRevision", 1); S(occurrence, "CalendarAgeDays", 1000);
        S(occurrence, "CalendarPressure", day1000); S(occurrence, "TargetPower", 250);
        S(occurrence, "EnemyIds", new List<string> { Id(enemy) }); S(road, "RoadEvent", occurrence);
        var roadCopy = Clone(road);
        EconomicCheck((bool)C(T("CompanyRoadEvents"), "Same", occurrence, G(roadCopy, "RoadEvent")) &&
            (int)G(G(roadCopy, "RoadEvent"), "CalendarAgeDays") == 1000 &&
            Math.Abs((double)G(G(roadCopy, "RoadEvent"), "CalendarPressure") - day1000) < .000001,
            "A generated road encounter retains its pressure and target budget after save/resume");
    }
    static void SettleDay(object state, bool resting, EconomicHistory row = null)
    {
        PayEconomicDebts(state, row);
        int cash = (int)G(state, "Gold"), count = (int)G(state, "UpkeepBillsIssued");
        int upkeep = (int)C(T("CompanyEconomy"), "Upkeep", state);
        C(G(view, "clock"), "EndDay", state, resting);
        if (row != null)
        {
            int automaticUpkeep = (int)G(state, "UpkeepBillsIssued") > count ? Math.Min(cash, upkeep) : 0;
            row.upkeepPaid += automaticUpkeep;
            row.wagesPaid += cash - (int)G(state, "Gold") - automaticUpkeep;
        }
        for (int guard = 0; (bool)G(state, "UpdatingDay") && guard < 12; guard++)
        {
            if (!string.IsNullOrEmpty((string)G(state, "PendingDecision")))
            {
                if (row != null) row.notices++;
                PayEconomicDebts(state, row);
                S(state, "PendingDecision", null); S(state, "PendingDecisionKind", null);
                S(state, "DeferredWageDecision", null); S(state, "DeferredDecisionKind", null); S(state, "PendingCharacterIds", new string[0]);
            }
            C(G(view, "clock"), "Resume", state);
        }
        if ((bool)G(state, "UpdatingDay")) throw new InvalidOperationException("Economic day did not settle");
    }
    static void PayEconomicDebts(object state, EconomicHistory row = null)
    {
        if ((bool)G(state, "Ended")) return;
        int upkeepDebt = (int)G(state, "UpkeepDebt");
        if (upkeepDebt > 0 && (int)G(state, "Gold") >= upkeepDebt)
        {
            C(T("CompanyEconomy"), "PayUpkeep", state);
            if (row != null) row.upkeepPaid += upkeepDebt;
        }
        int before = (int)G(state, "Gold"); PayAffordable(state);
        if (row != null) row.wagesPaid += before - (int)G(state, "Gold");
    }
    static void CheckEconomyBoundaries()
    {
        var state = Solo(38021);
        int initialUpkeep = (int)C(T("CompanyEconomy"), "Upkeep", state);
        S(state, "Gold", initialUpkeep - 8); S(state, "ElapsedDays", 6);
        C(G(view, "clock"), "EndDay", state, true);
        EconomicCheck((int)G(state, "Gold") == 0 && (int)G(state, "UpkeepDebt") == 8 &&
            (int)G(state, "UpkeepDueDay") == 14 && (int)G(state, "NextPayday") == 14, "Partial upkeep allocation, separate debt and exact grace deadline");
        EconomicCheck((string)G(state, "PendingDecisionKind") == "Upkeep" && (bool)G(state, "UpdatingDay"), "Upkeep notice interrupts rest before later daily stages");
        var restored = Clone(state);
        C(T("CompanyCampaignSave"), "RequireHealthPreserved", state, restored);
        EconomicCheck((int)G(restored, "UpkeepDebt") == 8 && (int)G(restored, "DailyStage") == 1, "Interrupted upkeep state survives serialization without rebilling");
        S(restored, "Gold", 8); C(T("CompanyEconomy"), "PayUpkeep", restored);
        S(restored, "PendingDecision", null); C(G(view, "clock"), "Resume", restored);
        EconomicCheck(!(bool)G(restored, "UpdatingDay") && (int)G(restored, "UpkeepBillsIssued") == 1 &&
            (int)G(restored, "UpkeepDebt") == 0, "Repayment and resumed stage do not repeat payday");
        S(restored, "ElapsedDays", 13); S(restored, "Gold", 100); SettleDay(restored, false);
        EconomicCheck(!(bool)G(restored, "Ended") && (int)G(restored, "Gold") == 100 - (initialUpkeep + economicReport.weeklyUpkeepIncrease), "Next bill rises by the flat increment after grace repayment");
        S(state, "PendingDecision", null); C(G(view, "clock"), "Resume", state);
        S(state, "ElapsedDays", 13); S(state, "Gold", 1000);
        C(G(view, "clock"), "EndDay", state, true);
        EconomicCheck((bool)G(state, "Ended") && (int)G(state, "Gold") == 1000 &&
            (int)G(state, "UpkeepBillsIssued") == 1 && !(bool)G(state, "UpdatingDay"), "Outstanding debt ends company before new bills even with unspent treasury cash");
        EconomicCheck((string)G(state, "EndReason") != null && (int)G(state, "RestDaysRemaining") == 0, "Critical insolvency stops rest and records the ending");
        int endedDay = (int)G(state, "ElapsedDays"); SettleDay(state, false);
        EconomicCheck((int)G(state, "ElapsedDays") == endedDay, "Ended companies cannot advance calendar");
        state = Fresh(38022, new[] { 0, 1, 2 }, 1, 1, false);
        var people = Members(state); S(state, "Gold", initialUpkeep + 5); S(state, "ElapsedDays", 6);
        SettleDay(state, false);
        int wages = people.Sum(c => (int)C(T("CompanyEconomy"), "Wage", state, c));
        EconomicCheck((int)G(state, "Gold") == 5 && people.Sum(c => (int)G(c, "Debt")) == wages &&
            (int)G(state, "UpkeepDebt") == 0, "Upkeep takes priority and underfunded payroll records everyone's full personal debt");
        S(state, "Gold", 10000); PayEconomicDebts(state);
        var employee = people[1]; int level = U(employee).Level;
        int oldWage = (int)C(T("CompanyEconomy"), "Wage", state, employee), cash = (int)G(state, "Gold");
        float xp = U(employee).Experience; int rng = (int)(uint)G(state, "RandomState");
        int quoted = (int)C(T("CompanyEconomy"), "WageAtLevel", state, employee, level + 1);
        EconomicCheck(U(employee).Experience == xp && U(employee).Level == level && (int)(uint)G(state, "RandomState") == rng,
            "Wage preview preserves XP, level and campaign RNG");
        U(employee).GiveExp(1000); var choices = (Stat[])C(T("CompanyEconomy"), "LevelChoices", state, employee);
        C(T("CompanyEconomy"), "Level", state, employee, choices[0]);
        EconomicCheck((int)C(T("CompanyEconomy"), "Wage", state, employee) == quoted && quoted > oldWage &&
            (int)G(state, "Gold") == cash && (int)G(employee, "Debt") == 0, "Accepted level matches preview with no midweek charge or debt change");
        S(state, "ElapsedDays", 13); cash = (int)G(state, "Gold");
        int nextWages = Members(state).Sum(c => (int)C(T("CompanyEconomy"), "Wage", state, c));
        SettleDay(state, false);
        EconomicCheck(cash - (int)G(state, "Gold") == initialUpkeep + economicReport.weeklyUpkeepIncrease + nextWages, "Higher wage takes effect at next regular payday");
        var legacy = Clone(state); S(legacy, "EconomyVersion", 0); S(legacy, "ElapsedDays", 100); S(legacy, "NextPayday", 105);
        S(legacy, "UpkeepDebt", 0); S(legacy, "UpkeepDueDay", 0); S(Members(legacy)[1], "Debt", 77);
        int oldGold = (int)G(legacy, "Gold"); var reward = G(L(legacy, "Contracts")[0], "Reward");
        C(T("CompanyEconomy"), "Bind", legacy);
        EconomicCheck((int)G(legacy, "UpkeepBillsIssued") == 0 && (int)G(legacy, "UpkeepDebt") == 0 &&
            (int)G(legacy, "Gold") == oldGold && (int)G(Members(legacy)[1], "Debt") == 77 && (int)G(legacy, "NextPayday") == 105 &&
            reward.Equals(G(L(legacy, "Contracts")[0], "Reward")), "Old campaigns enroll at next scheduled payday without retroactive charges or reward changes");
        var idle = Solo(38023); int guardDay = 0;
        while (!(bool)G(idle, "Ended") && guardDay++ < 200) SettleDay(idle, false);
        EconomicCheck((bool)G(idle, "Ended") && (int)G(idle, "ElapsedDays") < 200, "Idle leader-only company reaches critical insolvency with finite capital");
        // 40E publishes an immutable ending record before game-owned Ironman save removal; probes remain preserved.
        var iron = Solo(38024); S(iron, "Ironman", true);
        C(T("CompanySaveSlots"), "Auto", iron, Path.Combine(report.directory, (string)G(iron, "Id")));
        S(iron, "UpkeepDebt", 1); S(iron, "UpkeepDueDay", 7); S(iron, "ElapsedDays", 6);
        C(G(view, "clock"), "EndDay", iron, false);
        string ironPath = Path.Combine(report.directory, (string)G(iron, "Id"));
        int filesBefore = Directory.GetFiles(ironPath, "*.company").Length;
        var endingRecord = C(T("CompanyHistoryRecord"), "From", iron);
        string historyPath = Path.Combine(report.directory, "HighScores");
        C(T("CompanyHistoryStore"), "Commit", endingRecord, historyPath);
        L(T("CompanySaveSlots"), "DiagnosticRemovals").Clear();
        C(T("CompanySaveSlots"), "RemoveCompany", (string)G(iron, "Id"), report.directory);
        var selectedForRemoval = L(T("CompanySaveSlots"), "DiagnosticRemovals").Cast<string>().ToArray();
        EconomicCheck(File.Exists(Path.Combine(historyPath, (string)G(iron, "EndingId") + ".score")) &&
            File.Exists(Path.Combine(ironPath, "fallen")) && Directory.GetFiles(ironPath, "*.company").Length == filesBefore &&
            selectedForRemoval.Length == filesBefore && selectedForRemoval.All(File.Exists),
            "Ironman ending is archived before save removal, and synthetic save files remain physically preserved");
        var preview = C(T("CompanyCampaign"), "Generate", 38030, false);
        C(T("CompanyCampaignSave"), "RequireHealthPreserved", preview, Clone(preview));
        EconomicCheck((int)G(preview, "EconomyVersion") == 0, "Legacy map-only preview retains serialization compatibility");
        var warning = Fresh(38031, new[] { 0, 1, 2 }, 1, 1, false);
        var leaving = Members(warning)[1]; S(leaving, "Debt", 1); S(leaving, "DebtDueDay", 7);
        S(warning, "Gold", 0); S(warning, "ElapsedDays", 6);
        C(G(view, "clock"), "EndDay", warning, true);
        EconomicCheck((string)G(warning, "PendingDecisionKind") == "Departures" &&
            (string)G(warning, "DeferredDecisionKind") == "Upkeep", "Departures queue a distinct upkeep warning");
        var queued = Clone(warning); C(T("CompanyCampaignSave"), "RequireHealthPreserved", warning, queued);
        C(view, "Install", queued); C(view, "ResolveDecision");
        EconomicCheck((string)G(queued, "PendingDecisionKind") == "Upkeep", "Queued notice resumes with correct upkeep identity");
        S(queued, "Gold", (int)G(queued, "UpkeepDebt") - 1);
        int unpaid = (int)G(queued, "UpkeepDebt"), partialGold = (int)G(queued, "Gold");
        bool rejected = false;
        try { C(T("CompanyEconomy"), "PayUpkeep", queued); } catch { rejected = true; }
        EconomicCheck(rejected && (int)G(queued, "UpkeepDebt") == unpaid && (int)G(queued, "Gold") == partialGold,
            "Unaffordable manual upkeep repayment is rejected without partial mutations");
        S(queued, "Gold", unpaid); C(T("CompanyEconomy"), "PayUpkeep", queued);
        C(G(view, "management"), "Decision");
        var page = (GameObject)G(G(view, "management"), "Page");
        var words = page.GetComponentsInChildren<UnityEngine.UI.Text>(true)
            .Where(t => t.gameObject.activeSelf && t.transform.parent.gameObject.activeSelf).Select(t => t.text).ToArray();
        EconomicCheck(words.Contains("Upkeep settled") && !words.Contains("Critical danger of insolvency"),
            "Paid upkeep notice updates its title and message after repayment from the roster");
        C(view, "ResolveDecision");
        EconomicCheck(!(bool)G(queued, "UpdatingDay") && (int)G(queued, "UpkeepBillsIssued") == 1,
            "Departure, warning and payment resume one committed payday exactly once");
        var trade = Solo(38032);
        var home = L(trade, "Towns").Cast<object>().Single(t => (int)G(t, "Tile") == (int)G(trade, "Position"));
        var hire = C(T("CompanyEconomy"), "Create", trade, Race.Avians, 1, false, 1, false);
        S(hire, "TownId", Id(home)); L(trade, "Characters").Add(hire);
        int originalCash = (int)G(trade, "Gold"); C(T("CompanyEconomy"), "Hire", trade, hire, home);
        foreach (var item in U(hire).Items.Where(i => i != null).ToArray())
        {
            int slot = Array.IndexOf(U(hire).Items, item);
            C(T("CompanyEquipment"), "Equip", trade, hire, null, slot);
            C(T("CompanyEquipment"), "Sell", trade, item);
        }
        EconomicCheck((int)G(trade, "Gold") < originalCash, "Hire, strip and sell cannot generate gold");
        C(T("CompanyEconomy"), "Leave", trade, hire);
        int beforeRehire = (int)G(trade, "Gold"); S(hire, "TownId", Id(home));
        C(T("CompanyEconomy"), "Hire", trade, hire, home);
        EconomicCheck((int)G(trade, "Gold") < beforeRehire && (int)G(hire, "Debt") == 0,
            "Dismissal and rehire charge a new advance without refunding the previous one");
        var staff = Members(trade)[1]; int previousWage = (int)C(T("CompanyEconomy"), "WageAtLevel", trade, staff, 1), previousRise = 0;
        for (int rank = 2; rank <= 20; rank++)
        {
            int nextWage = (int)C(T("CompanyEconomy"), "WageAtLevel", trade, staff, rank);
            EconomicCheck(nextWage - previousWage > previousRise, "Wage increases accelerate at level " + rank);
            previousRise = nextWage - previousWage; previousWage = nextWage;
        }
        EconomicCheck(economicReport.startingGold >= 244 && economicReport.startingGold < 264,
            "Opening capital covers any two current starters and excludes three even with only the cheapest species enabled");
        foreach (int role in new[] { 0, 1, 2 }) foreach (int remaining in Enumerable.Range(1, 7))
        {
            var quoteState = Solo(38025 + role); var person = C(T("CompanyEconomy"), "Create", quoteState,
                new[] { Race.Gnolls, Race.Avians, Race.Lizards }[role], role, false, 1, false);
            S(quoteState, "ElapsedDays", 7 - remaining);
            int hireQuote = (int)C(T("CompanyEconomy"), "HirePrice", quoteState, person);
            int salary = (int)C(T("CompanyEconomy"), "Wage", quoteState, person);
            EconomicCheck(hireQuote == (int)C(T("CompanyEquipment"), "GearPrice", U(person)) + (int)Math.Ceiling(salary * remaining / 7.0),
                "Replacement quote preserves gear and advance for role " + role + " remaining days " + remaining);
        }
    }

    static EconomicDay EconomicSnapshot(object state, EconomicHistory row)
    {
        var members = Members(state);
        var currentTown = L(state, "Towns").Cast<object>().FirstOrDefault(t => (int)G(t, "Tile") == (int)G(state, "Position"));
        var localOffers = currentTown == null ? new object[0] : L(state, "Contracts").Cast<object>().Where(c =>
            (string)G(c, "TownId") == Id(currentTown) && G(c, "Status").ToString() == "Offered").ToArray();
        return new EconomicDay { day = (int)G(state, "ElapsedDays"), gold = (int)G(state, "Gold"),
            upkeep = (int)C(T("CompanyEconomy"), "Upkeep", state), upkeepDebt = (int)G(state, "UpkeepDebt"),
            wages = members.Sum(c => (int)C(T("CompanyEconomy"), "Wage", state, c)), debt = members.Sum(c => (int)G(c, "Debt")),
            members = members.Length, levels = members.Sum(c => U(c).Level), contracts = (int)G(state, "ContractsCompleted"),
            losses = Environment.GetCommandLineArgs().Contains("-balanceRestoreLosses") ? row.losses : L(state, "Memorial").Count, reputation = (int)G(state, "Reputation"), hp = members.Sum(c => U(c).Health),
            maxHp = members.Sum(c => U(c).MaxHealth), injuries = members.Sum(c => L(U(c), "Injuries").Count),
            oldInjuries = OldCount(state), power = (double)C(T("CompanyPower"), "Force", (object)members.Select(U).ToArray()),
            calendarPressure = (double)C(T("CompanyContracts"), "CalendarPressure", state),
            minOfferRating = localOffers.Length == 0 ? 0 : localOffers.Min(c => (int)G(c, "Rating")),
            maxOfferRating = localOffers.Length == 0 ? 0 : localOffers.Max(c => (int)G(c, "Rating")),
            spentOnGear = row.spentOnGear, spentOnHires = row.spentOnHires, spentOnTreatment = row.spentOnTreatment,
            departures = L(state, "Characters").Cast<object>().Count(c => G(c, "Employment").ToString() == "Former"),
            formerDebt = L(state, "Characters").Cast<object>().Where(c => G(c, "Employment").ToString() == "Former").Sum(c => (int)G(c, "Debt")) };
    }
    static IEnumerator EconomicCampaign(EconomicHistory row)
    {
        string continuation = StringArgument("-balanceContinue");
        object state;
        if (continuation == null) state = Solo(row.seed);
        else
        {
            string path = Path.GetFullPath(continuation), logs = Path.GetFullPath("Logs") + Path.DirectorySeparatorChar;
            if (!path.StartsWith(logs, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Continuation inputs must be retained synthetic data under project Logs.");
            state = C(T("CompanyCampaignSave"), "Decode", File.ReadAllBytes(path));
            economicReport.assumptions += " Continuation loads the complete retained campaign at day " + G(state, "ElapsedDays") +
                "; its existing cash is starting capital, with no fabricated income or restored losses.";
        }
        row.startingGold = (int)G(state, "Gold"); row.startingDay = (int)G(state, "ElapsedDays");
        if (row.startingDay > 0) row.days.Add(EconomicSnapshot(state, row));
        int targetSize = row.targetSize;
        int travelTown = -1;
        object objective = null;
        for (int iteration = 0; !(bool)G(state, "Ended") && (int)G(state, "ElapsedDays") < row.horizon; iteration++)
        {
            if (iteration > row.horizon * 60) throw new InvalidOperationException("Campaign policy did not make calendar progress");
            PayEconomicDebts(state, row);
            EconomicLevels(state, row);
            int position = (int)G(state, "Position");
            var town = L(state, "Towns").Cast<object>().FirstOrDefault(t => (int)G(t, "Tile") == position);
            if (town != null && !(bool)G(state, "Busy")) EconomicShopping(state, town, targetSize, row);
            if (travelTown == position) travelTown = -1;
            if (G(state, "Battle") != null)
            {
                string phase = G(G(state, "Battle"), "Phase").ToString();
                if (phase == "Deployment")
                {
                    var run = EconomicBattle(state, row);
                    while (run.MoveNext()) yield return run.Current;
                    state = G(view, "state"); objective = null;
                    continue;
                }
                if (phase == "Summary") { C(T("CompanyBattleSession"), "Acknowledge", state); continue; }
                if (phase == "Revival")
                {
                    int beforeRevival = (int)G(state, "Gold");
                    C(T("CompanyBattleSession"), "Revive", state);
                    row.revivals += beforeRevival - (int)G(state, "Gold"); objective = null; continue;
                }
                if (phase == "PostBattleEvent") { C(T("CompanyBattleSession"), "AcknowledgePostBattle", state); continue; }
                if (phase == "PostBattleGrudgeEvent") { C(T("CompanyBattleSession"), "AcknowledgeGrudge", state); continue; }
            }
            if ((bool)C(T("CompanyRoadEvents"), "AwaitingChoice", state))
            { C(T("CompanyRoadEvents"), "ResolveDuel", state, false); continue; }
            var members = Members(state);
            double health = members.Sum(c => (double)U(c).Health) / members.Sum(c => U(c).MaxHealth);
            double threshold = row.policy == "risky" ? .45 : row.policy == "conservative" ? .95 : .8;
            bool seekTown = health < threshold && row.policy == "conservative" && town == null;
            if ((int)G(state, "Actions") == 0 || (health < threshold && !seekTown))
            {
                bool rest = health < threshold && (int)G(state, "Actions") == (int)G(state, "DailyActions");
                if (rest) row.restDays++;
                SettleDay(state, rest, row); row.days.Add(EconomicSnapshot(state, row)); WriteEconomy();
                if ((int)G(state, "ElapsedDays") % 30 == 0)
                    File.WriteAllBytes(Path.Combine(row.folder, "day-" + G(state, "ElapsedDays") + ".bin"), Encode(state));
                yield return null; continue;
            }
            if (objective == null || G(objective, "Status").ToString() != "Active")
            {
                objective = L(state, "Contracts").Cast<object>().FirstOrDefault(c => G(c, "Status").ToString() == "Active");
                if (objective == null && town != null)
                {
                    var offers = L(state, "Contracts").Cast<object>().Where(c => (string)G(c, "TownId") == Id(town) && G(c, "Status").ToString() == "Offered");
                    double power = (double)C(T("CompanyPower"), "Force", (object)members.Select(U).ToArray());
                    double safety = row.policy == "risky" ? 1.15 : row.policy == "conservative" ? .75 : 1;
                    var eligible = offers.Where(c => (double)C(T("CompanyContracts"), "Budget", (int)G(c, "Rating")) <= power * safety &&
                        (row.policy != "bank-levels" || (int)G(c, "Rating") == 1));
                    objective = (row.policy == "bank-levels" || row.policy == "leader-only" ? eligible.OrderBy(c => (int)G(c, "Rating")) :
                        eligible.OrderByDescending(c => (int)G(c, "Rating"))).FirstOrDefault();
                    if (objective != null)
                    {
                        C(T("CompanyContracts"), "Accept", state, objective);
                        // Efficient policies can batch a second nearby objective into the outing.
                        if (row.policy == "balanced" || row.policy == "gear-first" || row.policy == "mobile-balanced")
                        {
                            var second = eligible.FirstOrDefault(c => !ReferenceEquals(c, objective));
                            if (second != null) C(T("CompanyContracts"), "Accept", state, second);
                        }
                    }
                }
                if (objective == null && town != null && (row.policy == "tour" || row.policy == "mobile-balanced"))
                    travelTown = L(state, "Towns").Cast<object>().Where(t => Id(t) != Id(town))
                        .OrderBy(t => Math.Abs((int)G(t, "Tile") % (int)G(state, "Width") - position % (int)G(state, "Width")) +
                            Math.Abs((int)G(t, "Tile") / (int)G(state, "Width") - position / (int)G(state, "Width")))
                        .Select(t => (int)G(t, "Tile")).First();
                if (objective == null && town != null && travelTown < 0)
                {
                    // Exhausted/safe-offer policy waits for local refresh instead of inventing contracts.
                    SettleDay(state, (int)G(state, "Actions") == (int)G(state, "DailyActions"), row); row.restDays++; row.days.Add(EconomicSnapshot(state, row)); WriteEconomy();
                    yield return null; continue;
                }
            }
            int destination = seekTown ? NearestEconomicTown(state) : travelTown >= 0 ? travelTown :
                objective == null ? NearestEconomicTown(state) : (int)G(objective, "Tile");
            // Return to the nearest town when no active objective remains; an existing one is completed first.
            // An outing can finish on another live target after a road battle. Use actual
            // movement off the tile and back so the policy pays the normal entry costs.
            bool steppingAway = objective != null && destination == position;
            if (steppingAway)
            {
                File.AppendAllText(Path.Combine(row.folder, "policy-events.txt"), "Day " + G(state, "ElapsedDays") +
                    " active target at current tile " + position + " contract=" + Id(objective) +
                    " status=" + G(objective, "Status") + " previous=" + G(G(state, "Battle"), "Summary") + "\n");
                destination = position % (int)G(state, "Width") > 0 ? position - 1 : position + 1;
            }
            int next = EconomicStep(state, destination);
            if (next == position) throw new InvalidOperationException("Economic destination equals current position without a live objective");
            if ((int)C(state, "MoveCost", next) > (int)G(state, "Actions"))
            { SettleDay(state, false, row); row.days.Add(EconomicSnapshot(state, row)); yield return null; continue; }
            int cost = (int)C(state, "MoveCost", next);
            if (!(bool)C(state, "Move", next)) throw new InvalidOperationException("Economic travel rejected: position=" + position +
                " next=" + next + " destination=" + destination + " actions=" + G(state, "Actions") + "/" + G(state, "DailyActions") +
                " cost=" + cost + " busy=" + G(state, "Busy") + " inBattle=" + G(state, "InBattle") +
                " updatingDay=" + G(state, "UpdatingDay") + " decision=" + G(state, "PendingDecision") +
                " battlePhase=" + (G(state, "Battle") == null ? "none" : G(G(state, "Battle"), "Phase").ToString()) +
                " roadEvent=" + (G(state, "RoadEvent") == null ? "none" : G(G(state, "RoadEvent"), "Phase").ToString()));
            row.travelActions += cost;
            var reached = L(state, "Contracts").Cast<object>().FirstOrDefault(c =>
                G(c, "Status").ToString() == "Active" && (int)G(c, "Tile") == next);
            if (reached != null)
            {
                int quotedRating = (int)G(reached, "Rating");
                int bonus = IntArgument("-balanceEnemyBoost", 0);
                try
                {
                    if (quotedRating > 1 && bonus > 0) S(reached, "Rating", checked(quotedRating + bonus));
                    if (quotedRating > 1 && Environment.GetCommandLineArgs().Contains("-balanceAdaptive"))
                    {
                        double basis = (double)C(T("CompanyContracts"), "Budget", quotedRating);
                        int relativeFloor = IntArgument("-balanceRelativeFloor", 0);
                        if (relativeFloor > 0)
                        {
                            var activeIds = new HashSet<string>(L(state, "Members").Cast<object>().Where(m => !(bool)G(m, "Reserve")).Select(m => (string)G(m, "CharacterId")));
                            var activeUnits = Members(state).Where(c => activeIds.Contains(Id(c))).Take(8).Select(U).ToArray();
                            double activePower = (double)C(T("CompanyPower"), "Force", (object)activeUnits);
                            basis = Math.Max(basis, activePower * relativeFloor / 100.0);
                        }
                        S(T("CompanyContracts"), "ForceBudgetAuditOverride", (double?)(basis * row.adaptiveMultiplier));
                    }
                    C(T("CompanyBattleSession"), "Prepare", state, reached);
                }
                finally { S(reached, "Rating", quotedRating); S(T("CompanyContracts"), "ForceBudgetAuditOverride", null); }
                S(G(state, "Battle"), "ReturnTile", position); S(G(state, "Battle"), "PositionCommitted", true);
            }
            else C(T("CompanyRoadEvents"), "AfterTravel", state, position);
        }
        row.endReason = (bool)G(state, "Ended") ? (string)G(state, "EndReason") : "horizon-censored";
        EconomicCheck((long)row.startingGold + row.earned - row.spentOnGear - row.spentOnHires - row.spentOnTreatment -
            row.revivals - row.upkeepPaid - row.wagesPaid == (int)G(state, "Gold"), "Cash ledger reconciles " + row.seed + " " + row.policy);
        File.WriteAllBytes(Path.Combine(row.folder, "final-company.bin"), Encode(state));
        if (row.days.Count == 0 || row.days.Last().day != (int)G(state, "ElapsedDays")) row.days.Add(EconomicSnapshot(state, row));
    }
    static void EconomicLevels(object state, EconomicHistory row)
    {
        if (row.policy == "bank-levels" || (bool)G(state, "Busy")) return;
        var members = Members(state);
        foreach (var person in members)
        {
            if (row.policy == "favorite-veteran" && Id(person) != (string)G(state, "LeaderId") && person != members.Skip(1).FirstOrDefault()) continue;
            if (!U(person).HasEnoughExpToLevelUp()) continue;
            var choices = (Stat[])C(T("CompanyEconomy"), "LevelChoices", state, person);
            if (choices.Length == 0) continue;
            C(T("CompanyEconomy"), "Level", state, person, choices[0]); row.levelUps++;
        }
    }
    static void EconomicShopping(object state, object town, int targetSize, EconomicHistory row)
    {
        C(T("CompanyEconomy"), "Visit", state, town);
        while (Members(state).Length < targetSize)
        {
            var candidate = ((IEnumerable)C(T("CompanyEconomy"), "Offers", state, town)).Cast<object>()
                .Where(c => (int)G(c, "Debt") == 0)
                .OrderBy(c => row.policy == "role-ranged" ? ((int)G(c, "Focus") == 1 ? 0 : 1) :
                    row.policy == "role-magic" ? ((int)G(c, "Focus") == 2 ? 0 : 1) :
                    row.policy == "role-melee" ? ((int)G(c, "Focus") == 0 ? 0 : 1) :
                    Members(state).Any(m => (int)G(m, "Focus") == (int)G(c, "Focus")) ? 1 : 0)
                .ThenBy(c => (int)C(T("CompanyEconomy"), "HirePrice", state, c)).FirstOrDefault();
            if (candidate == null) break;
            int price = (int)C(T("CompanyEconomy"), "HirePrice", state, candidate);
            int reserve = Members(state).Length < 3 ? 0 : (int)C(T("CompanyEconomy"), "Upkeep", state) +
                Members(state).Sum(c => (int)C(T("CompanyEconomy"), "Wage", state, c));
            if ((int)G(state, "Gold") - price < reserve) break;
            C(T("CompanyEconomy"), "Hire", state, candidate, town); row.spentOnHires += price;
        }
        if (row.policy == "leader-only" || row.policy == "bank-levels") return;
        var catalog = ((IEnumerable)C(T("CompanyEquipment"), "Available", state)).Cast<object>();
        var targets = row.policy == "favorite-veteran" || row.policy == "gear-first" ? Members(state).Take(2) : Members(state).AsEnumerable();
        foreach (var person in targets)
        {
            if (row.policy == "conservative" && (bool)C(T("CompanyInjuries"), "CanTreat", U(person)) && (int)G(state, "Gold") > 120)
            {
                int before = (int)G(state, "Gold"); C(T("CompanyInjuries"), "Treat", state, Id(person));
                row.spentOnTreatment += before - (int)G(state, "Gold");
            }
            int reserve = (int)C(T("CompanyEconomy"), "Upkeep", state) + Members(state).Sum(c => (int)C(T("CompanyEconomy"), "Wage", state, c));
            if (row.policy == "gear-first" || row.policy == "favorite-veteran" || row.policy == "mobile-balanced") EconomicWeapon(state, person, catalog, reserve, row);
            for (int slot = 0; slot < 4; slot++)
            {
                int oldTier = U(person).Items[slot] == null ? 0 : (int)G(C(T("CompanyEquipment"), "Find", (string)G(U(person).Items[slot], "CompanyDefinitionId")), "Tier");
                var item = catalog.Where(d => (int)G(d, "Slot") == slot && (int)G(d, "Tier") > oldTier &&
                    (row.policy != "basic-all" || (int)G(d, "Tier") == 1)).OrderBy(d => (int)G(d, "Cost")).FirstOrDefault();
                if (item == null || (int)G(state, "Gold") - (int)G(item, "Cost") < reserve) continue;
                EquipBuy(state, person, (string)G(item, "Id"), slot); row.spentOnGear += (int)G(item, "Cost");
            }
        }
    }
    static void EconomicWeapon(object state, object person, IEnumerable<object> catalog, int reserve, EconomicHistory row)
    {
        if ((int)G(person, "Focus") == 2) return;
        int slot = (int)G(person, "Focus") == 1 ? 6 : 5;
        var current = U(person).Items[slot];
        int tier = current == null ? 0 : (int)G(C(T("CompanyEquipment"), "Find", (string)G(current, "CompanyDefinitionId")), "Tier");
        var upgrade = catalog.Where(d => (int)G(d, "Slot") == slot && (int)G(d, "Tier") > tier)
            .OrderBy(d => (int)G(d, "Cost")).FirstOrDefault();
        if (upgrade == null || (int)G(state, "Gold") - (int)G(upgrade, "Cost") < reserve) return;
        EquipBuy(state, person, (string)G(upgrade, "Id"), slot); row.spentOnGear += (int)G(upgrade, "Cost");
    }
    static int NearestEconomicTown(object state)
    {
        int width = (int)G(state, "Width"), position = (int)G(state, "Position");
        return L(state, "Towns").Cast<object>().OrderBy(t => Math.Abs((int)G(t, "Tile") % width - position % width) +
            Math.Abs((int)G(t, "Tile") / width - position / width)).Select(t => (int)G(t, "Tile")).First();
    }
    static int EconomicStep(object state, int destination)
    {
        int width = (int)G(state, "Width"), source = (int)G(state, "Position");
        var terrain = (int[])G(state, "Terrain"); var distances = Enumerable.Repeat(int.MaxValue, terrain.Length).ToArray();
        var previous = Enumerable.Repeat(-1, terrain.Length).ToArray();
        var queue = new SortedSet<Tuple<int, int>>(); distances[source] = 0; queue.Add(Tuple.Create(0, source));
        while (queue.Count > 0)
        {
            var entry = queue.Min; queue.Remove(entry); int tile = entry.Item2;
            if (tile == destination) break;
            foreach (int neighbor in new[] { tile - width, tile + width, tile % width > 0 ? tile - 1 : -1, tile % width < width - 1 ? tile + 1 : -1 })
            {
                if (neighbor < 0 || neighbor >= terrain.Length) continue;
                int distance = distances[tile] + (terrain[neighbor] == 1 || terrain[neighbor] == 2 ? 2 : 1);
                if (distance >= distances[neighbor]) continue;
                queue.Remove(Tuple.Create(distances[neighbor], neighbor)); distances[neighbor] = distance;
                previous[neighbor] = tile; queue.Add(Tuple.Create(distance, neighbor));
            }
        }
        if (source == destination) return source;
        int step = destination;
        while (previous[step] != source) { step = previous[step]; if (step < 0) throw new InvalidOperationException("No travel path"); }
        return step;
    }
    static int RestoreSyntheticLosses(object result, object before)
    {
        var resultMembers = L(result, "Members");
        var resultCharacters = L(result, "Characters");
        var inventory = L(result, "Inventory");
        var restoredIds = new HashSet<string>();
        foreach (var member in L(before, "Members").Cast<object>())
        {
            string id = (string)G(member, "CharacterId");
            var current = resultCharacters.Cast<object>().FirstOrDefault(c => Id(c) == id);
            bool stillMember = resultMembers.Cast<object>().Any(m => (string)G(m, "CharacterId") == id);
            if (stillMember && current != null && !U(current).Digested) continue;
            var replacement = L(before, "Characters").Cast<object>().Single(c => Id(c) == id);
            var unit = U(replacement);
            for (int slot = 0; slot < unit.Items.Length; slot++)
            {
                var item = unit.Items[slot];
                if (item == null) continue;
                var existing = inventory.Cast<Item>().FirstOrDefault(candidate => candidate.CompanyInstanceId == item.CompanyInstanceId);
                if (existing == null) inventory.Add(item); else unit.Items[slot] = existing;
            }
            if (current == null) resultCharacters.Add(replacement);
            else resultCharacters[resultCharacters.IndexOf(current)] = replacement;
            if (!stillMember) resultMembers.Add(member);
            restoredIds.Add(id);
        }
        if (restoredIds.Count == 0) return 0;
        var memorial = L(result, "Memorial");
        for (int i = memorial.Count - 1; i >= 0; i--)
            if (restoredIds.Contains((string)G(memorial[i], "CharacterId"))) memorial.RemoveAt(i);
        if ((bool)G(result, "Ended"))
        {
            S(result, "Ended", false); S(result, "EndReason", null);
            S(result, "EndingKind", null); S(result, "EndingId", null);
        }
        C(result, "Validate");
        return restoredIds.Count;
    }

    static IEnumerator EconomicBattle(object state, EconomicHistory row)
    {
        int number = ++row.battles;
        if (G(G(state, "Battle"), "RoadEventId") != null) row.roadBattles++;
        File.WriteAllBytes(Path.Combine(row.folder, "battle-" + number + "-initial.bin"), Encode(state));
        int beforeGold = (int)G(state, "Gold"), beforeLosses = L(state, "Memorial").Count;
        var original = Members(state);
        string leaderId = (string)G(state, "LeaderId");
        var originalMercPower = original.Where(c => Id(c) != leaderId).ToDictionary(Id, c => (double)C(T("CompanyPower"), "Force", (object)new[]{U(c)}));
        var restorationSource = Environment.GetCommandLineArgs().Contains("-balanceRestoreLosses") ? Clone(state) : null;
        var fight = new EconomicFight { day = (int)G(state, "ElapsedDays"),
            rating = (int)C(T("CompanyBattleSession"), "Rating", state, G(state, "Battle")),
            road = G(G(state, "Battle"), "RoadEventId") != null,
            companyCount = original.Length,
            companyPower = (double)C(T("CompanyPower"), "Force", (object)original.Select(U).ToArray()) };
        if (G(G(state, "Battle"), "RoadEventId") != null)
        {
            var road = G(state, "RoadEvent"); fight.calendarPressure = (double)G(road, "CalendarPressure");
            fight.calendarAgeDays = (int)G(road, "CalendarAgeDays");
        }
        else
        {
            var contract = L(state, "Contracts").Cast<object>().Single(c => (string)G(c, "Id") == (string)G(G(state, "Battle"), "ContractId"));
            fight.calendarPressure = (double)G(contract, "CalendarPressure");
            fight.calendarAgeDays = (int)G(contract, "CalendarAgeDays");
        }
        var enemies = ((IEnumerable)C(T("CompanyBattleSession"), "Survivors", state, G(state, "Battle"))).Cast<object>().ToArray();
        fight.enemyCount = enemies.Length;
        Type speciesPolicy = T("SpeciesPolicy");
        foreach (object enemy in enemies)
        {
            string kind = C(speciesPolicy, "GetKind", U(enemy).Race).ToString();
            if (kind == "Sapient") fight.enemySapients++;
            else if (kind == "Animal") fight.enemyAnimals++;
        }
        fight.enemyPower = (double)C(T("CompanyPower"), "Force", (object)enemies.Select(U).ToArray()); var session = Activator.CreateInstance(T("CompanyBattleSession"), Flags, null, new[] { (object)view, state }, null);
        S(view, "state", state); S(view, "saveDirectory", Path.Combine(report.directory, (string)G(state, "Id")));
        C(session, "Start"); var mode = gm.TacticalMode;
        var companyActors = L(mode, "units").Cast<Actor_Unit>().Where(a => a.Unit.Side == 0).ToArray();
        int startingMaxHp = companyActors.Sum(a => a.Unit.MaxHealth);
        fight.adaptiveBefore = row.adaptiveMultiplier;
        int shieldPercent = IntArgument("-balanceCompanyShield", 0);
        if (shieldPercent > 0)
            foreach (var actor in L(mode, "units").Cast<Actor_Unit>().Where(a => a.Unit.Side == 0))
                actor.Unit.SetBarrier(actor.Unit.Barrier + (int)Math.Ceiling(actor.Unit.MaxHealth * shieldPercent / 100.0));
        foreach (var camera in Resources.FindObjectsOfTypeAll<Camera>()) camera.enabled = false;
        foreach (var renderer in Resources.FindObjectsOfTypeAll<UnityEngine.Tilemaps.TilemapRenderer>()) renderer.enabled = false;
        S(mode, "AIAttacker", true); S(mode, "AIDefender", true); S(mode, "IsPlayerTurn", false);
        S(mode, "turboMode", false); C(mode, "RefreshAIIfNecessary"); C(mode, "TurboMode");
        var result = G(view, "returnedCampaign");
        if (result == null) throw new InvalidOperationException("Native economic battle did not settle");
        row.earned += Math.Max(0, (int)G(result, "Gold") - beforeGold);
        var afterMembers = new HashSet<string>(Members(result).Select(Id));
        double mercPower = originalMercPower.Values.Sum();
        fight.lostMercenaryPowerRatio = mercPower > 0 ? originalMercPower.Where(p => !afterMembers.Contains(p.Key)).Sum(p => p.Value) / mercPower : 0;
        fight.cumulativeDamageRatio = startingMaxHp > 0 ? companyActors.Sum(a => (int)G(G(a, "Evidence"), "DamageReceived")) / (double)startingMaxHp : 0;
        if (Environment.GetCommandLineArgs().Contains("-balanceAdaptive") && !fight.road && fight.rating > 1)
        {
            double change = fight.lostMercenaryPowerRatio >= .30 ? -.15 : fight.lostMercenaryPowerRatio > 0 || fight.cumulativeDamageRatio >= .75 ? -.05 : fight.cumulativeDamageRatio < .20 ? .05 : 0;
            row.adaptiveMultiplier = Math.Max(.8, Math.Min(IntArgument("-balanceAdaptiveCeiling", 130) / 100.0, row.adaptiveMultiplier + change));
        }
        fight.adaptiveAfter = row.adaptiveMultiplier;
        row.gearDestroyed += original.Where(c => !afterMembers.Contains(Id(c))).Sum(c => (int)C(T("CompanyEquipment"), "GearPrice", U(c)));
        row.losses += L(result, "Memorial").Count - beforeLosses;
        fight.rounds = (int)G(mode, "currentTurn"); fight.losses = L(result, "Memorial").Count - beforeLosses;
        fight.destroyedGear = original.Where(c => !afterMembers.Contains(Id(c))).Sum(c => (int)C(T("CompanyEquipment"), "GearPrice", U(c)));
        fight.gold = (int)G(result, "Gold") - beforeGold;
        fight.ended = (bool)G(result, "Ended");
        fight.completed = fight.road ? !((IEnumerable)C(T("CompanyBattleSession"), "Survivors", result, G(result, "Battle"))).Cast<object>().Any() :
            L(result, "Contracts").Cast<object>().Any(c =>
            (string)G(c, "Id") == (string)G(G(result, "Battle"), "ContractId") && G(c, "Status").ToString() == "Completed");
        fight.injuries = Members(result).Sum(c => L(U(c), "Injuries").Count);
        row.fights.Add(fight);
        if (restorationSource != null) fight.restored = RestoreSyntheticLosses(result, restorationSource);
        if (G(G(result, "Battle"), "Phase").ToString() == "Summary")
            C(T("CompanyBattleSession"), "Acknowledge", result);
        if (!(bool)G(result, "Ended") && G(G(result, "Battle"), "Phase").ToString() == "Revival")
        { int cash = (int)G(result, "Gold"); C(T("CompanyBattleSession"), "Revive", result); row.revivals += cash - (int)G(result, "Gold"); }
        CleanupBattle(); S(view, "state", result);
        // Native result return chooses a nearby tile. Head to a town after the settled outing.
        yield return null;
    }
}
