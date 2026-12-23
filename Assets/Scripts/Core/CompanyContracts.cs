// Modified for the VoreWar mercenary-company conversion.
// 2026-12-22: Price contract rewards at representative health independently of campaign difficulty.
// 2026-12-22: Fix novice forces and use varied difficulty targets with deterministic base rewards.
// 2026-12-19: Increase larger-company contract rewards as weekly costs rise.
// 2026-12-19: Prefer filling available force slots before strengthening combatants.
// 2026-12-19: Shorten deadlines, show relative challenge and ease recovery after losses.
// 2026-12-18: Respect reserve status when evaluating deployed power and levels.
// 2026-12-11: Gradually phase out mercy on the first four non-novice contract forces.
// 2026-12-07: Use graduated weapon tiers and limit randomly varied enemy armor.
// 2026-12-07: Base offer strength on the strongest six company members.
// 2026-12-07: Keep Mantises out of encounters for level-one companies.
// 2026-12-06: Apply saved campaign difficulty only to newly generated forces.
// 2026-12-06: Limit early campaign enemies to the company's highest level.
// 2026-12-05: Give novice contracts fixed rewards, steepen overmatching penalties, and reserve easy offers for recovery.
// 2026-12-05: Revise campaign balance, recovery and player feedback from playtesting.
// See CHANGES.md for the fork's change record and License.txt for GPL-3.0 terms.
// Added by the VoreWar mercenary-company conversion fork.
// 2026-12-04: Improve campaign progression, leader AP, and contract estimates.
// 2026-12-03: Cap enemy levels, moderate rewards and add smoothly fading recovery offers.
// 2026-12-02: Scale contract targets and rewards against the deployed company.
// 2026-12-02: Broaden candidate levels and let contract offers keep pace with stronger companies.
// 2026-12-01: Offer role-appropriate warrior and archer abilities to enemy candidates.
// 2026-11-30: Include role-appropriate weapon abilities in enemy formation candidates.
// 2026-11-29: Give generated animals role-appropriate two-choice level-ups.
// 2026-11-29: Generate bosses with a melee specialty and both weapon types.
// 2026-11-28: Keep all regular enemy levels within three and skip infeasible formation searches.
// 2026-11-28: Offer leveled animal candidates during enemy force generation.
// 2026-11-28: Expand enemy candidates on demand and allow mixed-species substitutions.
// 2026-11-28: Give curated animals their own natural attacks.
// 2026-11-28: Permit editor-only force-budget and enemy-level calibration.
// 2026-11-27: Offer two introductory and two rating-two contracts closer to towns.
// 2026-11-25: Refresh one town contract weekly and smooth early contract ratings.
// 2026-11-23: Smoothly accelerate calendar difficulty after day 100.
// 2026-11-23: Raise the minimum new contract rating gradually with calendar pressure.
// 2026-11-11: Mark generated contract opponents as generic species or archetypes for reliable narrative display.
// 2026-11-09: Release completed boss-force records after payout while preserving contract history (mission follow-up).
// 2026-11-09: Add power-budgeted boss contracts with persistent boss objectives (campaign mission expansion).
// 2026-11-09: Select enemy mage spellbooks by enemy level rather than player reputation.
// 2026-11-08: Generate three spaced opening contracts and step new offers to rating 2 after three wins (balance follow-up item 3).
// 2026-11-08: Defer contract enemy rosters until first battle entry and preserve them for retries (spec 09 follow-up).
// 2026-11-08: Avoid local-name shadowing rejected by the Unity 2018 C# compiler in force generation.
// 2026-11-08: Cap generated campaign enemy forces at eight and advance enemy quality by level, gear and role traits (balance follow-up item 2).
// 2026-11-09: Prefer the requested four-sapient/two-animal contract roster before upgrading force quality (enemy composition follow-up).
// 2026-11-09: Select an in-band four-sapient/two-animal force when the generated pool contains one (composition feasibility follow-up).
// 2026-11-09: Shorten starting contract target distance to 5–10 tiles (balance feedback).
// 2026-11-09: Add an editor-only pressure-curve hook for synthetic late-game balance comparisons (balance follow-up).
// 2026-11-05: Quote replacement-supporting rounded rewards for new offers while preserving accepted quotes (spec 38 phase B).
// 2026-11-04: Apply explainable healthy power and approved capped encounter scaling (spec 34 slice 3).
// 2026-11-01: Saved rout contracts, bounded power-budget enemies and outcome-only reputation (spec 09).
// 2026-11-01: Name generated enemy sapients by combat archetype and animals by species (09–10 feedback).
// 2026-11-01: Accept injury/recovery campaign rules version 3 without regenerating saved enemy forces (spec 11).
// 2026-11-01: Accept progression/notice rules version 4 without regenerating saved contracts (spec 11 feedback).
// 2026-11-02: Share approved enemy construction and validate explicit road-battle sources without fake contracts (spec 13).
// 2026-11-03: Implement four active stats and agreed combat rules (spec 29).
// 2026-11-08: Add provisional calendar pressure and company-relative ratings to newly generated contracts (spec 40F).
// See CHANGES.md for the fork change record and License.txt for GPL-3.0 terms.
using System;
using System.Collections.Generic;
using System.Linq;

internal enum CompanyContractStatus { Offered, Active, Completed, Expired, Abandoned }
internal enum CompanyDifficulty { Normal = 0, Easier = 1, Harder = 2 }
internal enum CompanyContractObjective { RoutForce = 0, RoutBoss = 1 }
[Serializable]
internal sealed class CompanyContract
{
    public string Id, TownId;
    public string BossCharacterId;
    public int Rating, Reward, Tile, Deadline;
    public double Power;
    public double RelativeDifficulty, TargetPower, PeakDeployedPower, MercyReduction;
    public double RewardReferencePower, PeakPayoutPower;
    public int PaidReward, MercyExpiryDay;
    public bool Introductory;
    public bool DeterministicReward;
    public int DifficultyRevision, CalendarAgeDays;
    public double CalendarPressure;
    public CompanyContractObjective Objective;
    public CompanyContractStatus Status;
    public List<string> EnemyIds = new List<string>();
    public List<string> DefeatedIds = new List<string>();
}

internal static class CompanyContracts
{
#if UNITY_EDITOR
    // Synthetic balance-audit hook. Player builds always use the production curve below.
    internal static Func<int, double, double> CalendarPressureAuditTransform;
    internal static double? ForceBudgetAuditOverride;
    internal static int? EnemyRatingAuditOverride;
#endif
    internal const int DeadlineDays = 7, RefreshDays = 7;
    internal const int DifficultyRevision = 1, ProtectedDays = 21;
    internal const int OpeningContractCount = 2, OpeningTargetMinDistance = 3, OpeningTargetMaxDistance = 7;
    internal const int OpeningTargetMinSeparation = 3, PostOpeningMinimumRating = 2;
    const int StandardOfferCount = 4;
    internal const double EasyContractPowerFraction = .40;
    internal static int Reward(int rating, int variation)
    { return checked((int)Math.Round((240.0 + Math.Max(0, rating - 1) * 100.0) * (1 + variation / 100.0) / 10) * 10); }
    // Provisional fixed rating scale, independent of the player's roster or treasury.
    internal static double Budget(int rating)
    {
        double budget = 45 + (double)rating * 30;
        if (rating >= 2 && rating <= 5) budget -= new[] { 0, 0, 10, 15, 10, 5 }[rating];
        return budget;
    }
    internal static int CalendarAgeDays(CompanyCampaign state)
    { return (int)Math.Min(int.MaxValue, Math.Max(0L, (long)state.ElapsedDays - state.CalendarDifficultyStartDay)); }
    internal static double CalendarPressureForAge(int ageDays)
    {
        long days = Math.Max(0L, (long)ageDays - ProtectedDays);
        // Provisional calibration curve: no early pressure, gentle weekly onset, then an accelerating quadratic ramp.
        double pressure = .05 * days + .00015 * days * days;
        long lateDays = Math.Max(0L, (long)ageDays - 100);
        pressure += .0015 * lateDays * lateDays;
#if UNITY_EDITOR
        if (CalendarPressureAuditTransform != null)
            pressure = CalendarPressureAuditTransform(ageDays, pressure);
#endif
        return pressure;
    }
    internal static double CalendarPressure(CompanyCampaign state)
    { return CalendarPressureForAge(CalendarAgeDays(state)); }
    static int RoundedPressureBonus(CompanyCampaign state, double pressure)
    {
        double whole = Math.Floor(Math.Max(0, pressure));
        int result = whole >= int.MaxValue ? int.MaxValue : (int)whole;
        double fraction = pressure - whole;
        if (fraction > 0 && result < int.MaxValue && state.Next(10000) < fraction * 10000) result++;
        return result;
    }
    static int ReputationRatingCeiling(CompanyCampaign state)
    { return Math.Max(2, 1 + Math.Min(19, Math.Max(0, state.Reputation / 3))); }
    internal static double OfferReferencePower(CompanyCampaign state)
    {
        var characters = state.Characters.ToDictionary(c => c.Id);
        var strongest = state.Members.Select(m =>
        {
            CompanyCharacter character;
            if (!characters.TryGetValue(m.CharacterId, out character) || character.Unit == null) return 0.0;
            return CompanyPower.Payout(character.Unit, CompanyPower.Evaluate(character.Unit));
        }).OrderByDescending(power => power).Take(CompanyBattleSession.MaximumCampaignBattleForceSize).ToArray();
        return strongest.Sum() * CompanyPower.FormationMultiplier(strongest.Length);
    }
    internal static int MinimumOfferRating(double companyPower, int maximumRating)
    {
        if (maximumRating < 1) return 1;
        double minimumPower = Math.Max(0, companyPower) * EasyContractPowerFraction;
        if (minimumPower <= Budget(6))
            for (int candidate = 1; candidate <= Math.Min(6, maximumRating); candidate++)
                if (Budget(candidate) >= minimumPower) return candidate;
        double rating = Math.Ceiling((minimumPower - 45) / 30.0);
        int minimum = rating >= int.MaxValue ? int.MaxValue : Math.Max(1, (int)rating);
        return Math.Min(maximumRating, minimum);
    }
    internal static int MinimumOfferRatingForState(CompanyCampaign state, double companyPower, int maximumRating)
    {
        int minimum = MinimumOfferRating(companyPower, maximumRating);
        minimum = Math.Max(minimum, PostOpeningMinimumRating);
        return Math.Min(Math.Max(1, maximumRating), minimum);
    }
    static int OfferRating(CompanyCampaign state, int offerIndex, double pressure, double companyPower, int maximumRating)
    {
        int maximum = (int)Math.Min(int.MaxValue, (long)maximumRating + RoundedPressureBonus(state, pressure));
        int companyMinimum = MinimumOfferRatingForState(state, companyPower, maximum);
        // Easier contracts remain available, but their floor rises at half the calendar rate.
        long timeMinimum = (long)Math.Min(int.MaxValue, Math.Floor(Math.Max(0, pressure) * .5));
        int minimum = (int)Math.Min((long)maximum, (long)companyMinimum + timeMinimum);
        if (offerIndex == 0) return minimum;
        if (offerIndex == 3) return maximum;
        return minimum + state.Next(Math.Max(1, maximum - minimum + 1));
    }
    // The standard target is provisional: player skill and composition affect its
    // real difficulty, so the estimate must be calibrated from campaign play.
    internal const double StandardChallengeFraction = .75;
    internal const double ContractChallengeScale = 1.4;
    internal static double ActivePower(CompanyCampaign state)
    {
        var units = state.Members.Where(m => !m.Reserve)
            .Select(m => state.Characters.FirstOrDefault(c => c.Id == m.CharacterId))
            .Where(c => c != null && c.Unit != null).Select(c => c.Unit).ToArray();
        return units.Sum(u => CompanyPower.Current(u, CompanyPower.Evaluate(u))) * CompanyPower.FormationMultiplier(units.Length);
    }
    internal static double PayoutActivePower(CompanyCampaign state)
    {
        var units = state.Members.Where(m => !m.Reserve)
            .Select(m => state.Characters.FirstOrDefault(c => c.Id == m.CharacterId))
            .Where(c => c != null && c.Unit != null).Select(c => c.Unit).ToArray();
        return units.Sum(u => CompanyPower.Payout(u, CompanyPower.Evaluate(u))) * CompanyPower.FormationMultiplier(units.Length);
    }
    internal static double OfferTarget(CompanyCampaign state, CompanyContract contract, double? activePower = null)
    { return OfferTargetWithReference(state, contract, null); }
    static double OfferTargetWithReference(CompanyCampaign state, CompanyContract contract, double? referencePower)
    {
        if (contract.TargetPower > 0) return contract.TargetPower;
        if (contract.RelativeDifficulty <= 0 || contract.Introductory) return Budget(contract.Rating);
        double target = (referencePower ?? OfferReferencePower(state)) * StandardChallengeFraction * ContractChallengeScale * contract.RelativeDifficulty + 30 * Math.Max(0, contract.CalendarPressure);
        double remaining = contract.MercyReduction > 0 ? Math.Min(1, Math.Max(0, contract.MercyExpiryDay - state.ElapsedDays) / 14.0) : 0;
        double mercy = contract.MercyReduction * remaining;
        double minimum = Budget(2) - (Budget(2) - Budget(1)) * remaining;
        return Math.Max(minimum, target * (1 - mercy));
    }
    internal static int RatingForTarget(double target)
    {
        for (int r = 1; r <= 6; r++) if (Budget(r) >= target) return r;
        return (int)Math.Min(1000, Math.Max(1, Math.Ceiling((target - 45) / 30)));
    }
    internal static int StandardReward(CompanyCampaign state, CompanyContract contract, double? activePower = null, double? referencePower = null)
    {
        if (contract.Introductory || (contract.Status != CompanyContractStatus.Offered && !contract.DeterministicReward)) return contract.Reward;
        double power = OfferTargetWithReference(state, contract, referencePower);
        // Price the nominal target, before campaign difficulty or generation variance.
        return (int)Math.Min(int.MaxValue, Math.Round(240 + Math.Max(0, power - 75) * 6, MidpointRounding.AwayFromZero));
    }
    internal static double RewardMultiplier(double enemyPower, double deployedPower)
    {
        if (deployedPower <= 0) return 1;
        double difficulty = Math.Max(0, enemyPower / (deployedPower * StandardChallengeFraction * ContractChallengeScale));
        return difficulty < 1 ? Math.Pow(difficulty, 4) : Math.Min(1.5, 1 + .6 * (difficulty - 1));
    }
    internal static int ExpectedReward(CompanyCampaign state, CompanyContract contract, double? activePower = null, double? referencePower = null)
    {
        if (contract.Introductory || contract.RelativeDifficulty <= 0) return contract.Reward;
        double current = PayoutActivePower(state);
        double deployed = Math.Max(current, contract.PeakPayoutPower);
        double enemy = OfferTargetWithReference(state, contract, referencePower);
        return (int)Math.Min(int.MaxValue, Math.Max(0, Math.Round(StandardReward(state, contract, current, referencePower) * RewardMultiplier(enemy, deployed))));
    }
    internal static string DifficultyName(CompanyCampaign state, CompanyContract contract, double? activePower = null, double? referencePower = null)
    {
        if (contract.Introductory) return "Novice Contract";
        double strength = referencePower ?? OfferReferencePower(state);
        double enemy = contract.Power > 0 ? contract.Power : OfferTargetWithReference(state, contract, referencePower);
        double ratio = strength > 0 ? enemy / strength : 1.5;
        double relative = ratio / (StandardChallengeFraction * ContractChallengeScale);
        string name = relative < .875 ? "Easy" : relative < 1.125 ? "Normal" : relative < 1.375 ? "Hard" : "Very hard";
        return name + " (" + Math.Round(ratio * 100).ToString("0") + "% of company power)";
    }
    internal static double RoadEncounterMultiplier(double pressure)
    { return 1 + Math.Min(4 - 1, Math.Max(0, pressure) * .015); }
    internal static double Power(Unit unit) => CompanyPower.Healthy(unit);
    internal static double DifficultyMultiplier(CompanyCampaign state)
    {
        if (state.Difficulty == CompanyDifficulty.Easier) return .85;
        if (state.Difficulty == CompanyDifficulty.Harder) return 1 + .01 * (((long)state.ElapsedDays + 1) / 2);
        return 1;
    }
    internal static int HighestCompanyLevel(CompanyCampaign state)
    {
        return state.Members.Select(m => state.Characters.FirstOrDefault(c => c.Id == m.CharacterId))
            .Where(c => c != null && c.Unit != null).Select(c => c.Unit.Level).DefaultIfEmpty(1).Max();
    }
    internal static int HighestActiveLevel(CompanyCampaign state)
    {
        return state.Members.Where(m => !m.Reserve)
            .Select(m => state.Characters.FirstOrDefault(c => c.Id == m.CharacterId))
            .Where(c => c != null && c.Unit != null).Select(c => c.Unit.Level).DefaultIfEmpty(1).Max();
    }
    internal static int EnemyLevelCap(CompanyCampaign state)
    { return (int)Math.Min(int.MaxValue, (long)HighestCompanyLevel(state) + (state.ElapsedDays < 15 ? 0 : 1)); }
    internal static IEnumerable<CompanyCharacter> Survivors(CompanyCampaign state, CompanyContract contract)
    { return contract.EnemyIds.Except(contract.DefeatedIds).Select(id => state.Characters.Single(c => c.Id == id)); }
    internal static CompanyCharacter Enemy(CompanyCampaign state, Race race, int rating)
    {
        if (SpeciesPolicy.GetKind(race) == SpeciesKind.Sapient)
        {
            int focus = state.Next(3);
            int levelCeiling = Math.Max(1, rating);
            int levelFloor = Math.Max(1, levelCeiling - 2);
            int level = levelFloor + state.Next(levelCeiling - levelFloor + 1);
            return SapientEnemyAtLevel(state, race, focus, level);
        }
        // Include leveled animals in the initial candidate pool, not only in later retries.
        // The retry stage can still produce higher levels as the force budget rises.
        int animalCeiling = Math.Min(8, Math.Max(1, rating));
        int animalFloor = Math.Max(1, animalCeiling - 2);
        int animalLevel = animalFloor + state.Next(animalCeiling - animalFloor + 1);
        if (animalLevel > 1) return AnimalEnemyAtLevel(state, race, animalLevel);
        return CompanyEconomy.Random(state, () =>
        {
            var unit = new Unit(1, race, 0, true, itemContext: CompanyEquipment.Repository, companyLoadout: true);
            string attack = race == Race.SpitterSlugs ? "natural.slug" :
                race == Race.SpringSlugs ? "natural.spring-slug" : race == Race.RockSlugs ? "natural.rock-slug" :
                race == Race.CoralSlugs ? "natural.coral-slug" : race == Race.FeralWolves ? "natural.wolf" :
                race == Race.Mantis ? "natural.mantis" : null;
            if (attack == null) throw new InvalidOperationException("Missing natural attack for " + race);
            unit.SetItem(CompanyEquipment.Create(attack), (int)(race == Race.SpitterSlugs ? CompanySlot.Ranged : CompanySlot.Melee));
            unit.SetName(SpeciesPolicy.DisplayName(race), UnitNameKind.GenericSpecies);
            unit.UpdateSpells(); unit.Health = unit.MaxHealth;
            return new CompanyCharacter { Id = Guid.NewGuid().ToString("N"), Unit = unit, BaseWage = 0 };
        });
    }
    static CompanyCharacter SapientEnemyAtLevel(CompanyCampaign state, Race race, int focus, int level)
    {
        var enemy = CompanyEconomy.Create(state, race, focus, false, level, enemy: true);
        AddEnemySpecialtyTrait(state, enemy.Unit, focus, level);
        AddEnemyWeaponAbility(state, enemy.Unit, focus, level);
        enemy.Unit.SetName(SpeciesPolicy.DisplayName(race) + " " + new[] { "Warrior", "Archer", "Mage" }[enemy.Focus], UnitNameKind.GenericArchetype);
        return enemy;
    }

    static void AddEnemyWeaponAbility(CompanyCampaign state, Unit unit, int focus, int level)
    {
        // Preserve the opening encounters and give higher-level candidates a modest chance.
        if (level < 2 || unit.MaxMana < 12 || state.Next(3) != 0) return;
        bool melee = unit.Items.OfType<Weapon>().Any(w => w.Range <= 1);
        bool ranged = unit.GetBestRanged() != null;
        if (!melee && !ranged) return;
        int slot = unit.Items[(int)CompanySlot.Spell1] == null ? (int)CompanySlot.Spell1 :
            unit.Items[(int)CompanySlot.Spell2] == null ? (int)CompanySlot.Spell2 : -1;
        if (slot < 0) return;
        bool useRanged = ranged && (!melee || focus == 1 || (focus != 0 && state.Next(2) == 0));
        var rangedChoices = new[] { "ability.called-shot", "ability.pin-down", "ability.suppress" };
        var meleeChoices = new[] { "ability.push", "ability.gut-punch", "ability.defend", "ability.rush" };
        var options = useRanged ? rangedChoices : meleeChoices;
        unit.SetItem(CompanyEquipment.Create(options[state.Next(options.Length)]), slot);
        unit.UpdateSpells();
    }

    internal static CompanyCharacter AnimalEnemyAtLevel(CompanyCampaign state, Race race, int level)
    {
        var animal = Enemy(state, race, 1);
        return CompanyEconomy.Random(state, () =>
        {
            for (int current = 1; current < level; current++) WarbandStats.LevelAnimal(animal.Unit);
            if (level > 1) animal.Unit.SetExp(animal.Unit.GetExperienceRequiredForLevel(level - 1));
            animal.Unit.Health = animal.Unit.MaxHealth;
            animal.Unit.RestoreManaPct(1);
            return animal;
        });
    }

    static void VaryEnemyEquipment(CompanyCampaign state, CompanyCharacter candidate)
    {
        Unit unit = candidate.Unit;
        int slot = state.Next(5);
        if (slot < 4 && state.Next(5) != 0) return;
        if (slot == 4)
        {
            if (candidate.Focus == 2) return;
            slot = candidate.Focus == 1 ? (int)CompanySlot.Ranged : (int)CompanySlot.Melee;
        }
        CompanySlot gearSlot = (CompanySlot)slot;
        int maxTier = gearSlot == CompanySlot.Melee || gearSlot == CompanySlot.Ranged ? Math.Min(9, Math.Max(1, (unit.Level + 1) / 2)) : unit.Level >= 10 ? 3 : unit.Level >= 5 ? 2 : 1;
        var choices = CompanyEquipment.Catalog.Where(d => d.Slot == gearSlot && !d.EnemyOnly && !d.Retired &&
            !CompanyEquipment.IsRetiredEvasionArmor(d) && d.Tier <= maxTier).ToArray();
        if (choices.Length == 0) return;
        var choice = choices[state.Next(choices.Length)];
        unit.SetItem(CompanyEquipment.Create(choice.Id), slot);
        unit.Health = unit.MaxHealth;
    }

    // All regular combatants, including animals, must stay within three levels.
    // The designated boss is intentionally exempt.
    static bool CompatibleLevel(List<CompanyCharacter> force, CompanyCharacter candidate, CompanyCharacter replaced, CompanyCharacter boss)
    {
        if (candidate == boss) return true;
        var levels = force.Where(c => c != replaced && c != boss).Select(c => c.Unit.Level).ToList();
        levels.Add(candidate.Unit.Level);
        return levels.Max() - levels.Min() <= 3;
    }

    static void AddEnemySpecialtyTrait(CompanyCampaign state, Unit unit, int focus, int level)
    {
        int tier = level >= 10 ? 2 : level >= 6 ? 1 : level >= 3 ? 0 : -1;
        if (tier < 0) return;
        Traits[] options;
        if (focus == 1)
            options = tier == 0 ? new[] { Traits.Deadeye, Traits.KeenShot } : tier == 1 ? new[] { Traits.DeadeyeII, Traits.KeenShotII } : new[] { Traits.DeadeyeIII, Traits.KeenShotIII };
        else if (focus == 2)
            options = tier == 0 ? new[] { Traits.MagicProwess, Traits.PowerCaster } : tier == 1 ? new[] { Traits.MagicFinesseII, Traits.PowerCasterII } : new[] { Traits.MagicFinesseIII, Traits.PowerCasterIII };
        else
            options = tier == 0 ? new[] { Traits.Precise, Traits.StrongMelee } : tier == 1 ? new[] { Traits.PreciseII, Traits.StrongMeleeII } : new[] { Traits.PreciseIII, Traits.StrongMeleeIII };

        // Preserve inborn traits, while still allowing the other specialty bonus if only one conflicts.
        var existingFamilies = unit.GetTraits.Select(TieredTraits.Find).Where(f => f != null).Select(f => f.Effect).ToArray();
        var available = options.Where(candidate =>
        {
            var family = TieredTraits.Find(candidate);
            return family != null && !existingFamilies.Contains(family.Effect);
        }).ToArray();
        if (available.Length > 0) unit.AddTrait(available[state.Next(available.Length)]);
    }
    static List<CompanyCharacter> Generate(CompanyCampaign state, int rating, bool bossContract, out string bossId, double targetPower)
    {
        bossId = null;
        Race[] races = SpeciesPolicy.GetAvailable(SpeciesUse.Enemy);
        if (HighestActiveLevel(state) <= 1) races = races.Where(r => r != Race.Mantis).ToArray();
        if (races.Length == 0) throw new InvalidOperationException(SpeciesPolicy.UnavailableMessage);
        // Keep introductory enemies in their established low-power range.
        if (rating == 1)
            races = races.Where(r => SpeciesPolicy.GetKind(r) == SpeciesKind.Sapient || r == Race.SpitterSlugs).ToArray();
        if (races.Length == 0) throw new InvalidOperationException(SpeciesPolicy.UnavailableMessage);
        double budget = targetPower > 0 ? targetPower : Budget(rating);
#if UNITY_EDITOR
        if (ForceBudgetAuditOverride.HasValue) budget = ForceBudgetAuditOverride.Value;
        int enemyRating = EnemyRatingAuditOverride ?? (rating == 1 ? 1 : HighestCompanyLevel(state));
#else
        int enemyRating = rating == 1 ? 1 : HighestCompanyLevel(state);
#endif
        double low = budget * .92, high = budget * 1.08;
        int levelCap = EnemyLevelCap(state);
        enemyRating = Math.Min(enemyRating, levelCap);
        // Start with varied candidates, then generate additional level and equipment variants only if needed.
        var regularPool = Enumerable.Range(0, 48).Select(_ => Enemy(state, races[state.Next(races.Length)], enemyRating)).ToArray();
        CompanyCharacter boss = null;
        if (bossContract)
        {
            Race[] sapientRaces = races.Where(r => SpeciesPolicy.GetKind(r) == SpeciesKind.Sapient &&
                SpeciesPolicy.IsAllowed(r, SpeciesUse.Mercenary)).ToArray();
            if (sapientRaces.Length == 0) throw new InvalidOperationException("No enabled sapient species are available for a boss contract.");
            Race bossRace = sapientRaces[state.Next(sapientRaces.Length)];
            int bossLevel = (int)Math.Min(levelCap, Math.Max(2L, (long)enemyRating + 1));
            boss = CompanyEconomy.Create(state, bossRace, 0, false, bossLevel, enemy: true);
            AddEnemySpecialtyTrait(state, boss.Unit, 0, bossLevel);
            var melee = CompanyEquipment.Generated(state, CompanySlot.Melee, bossLevel);
            boss.Unit.SetItem(CompanyEquipment.Create(melee.Id), (int)CompanySlot.Melee);
            var ranged = CompanyEquipment.Generated(state, CompanySlot.Ranged, bossLevel);
            boss.Unit.SetItem(CompanyEquipment.Create(ranged.Id), (int)CompanySlot.Ranged);
            AddEnemyWeaponAbility(state, boss.Unit, 0, bossLevel);
            boss.Unit.SetName(SpeciesPolicy.DisplayName(bossRace) + " Warrior (Boss)", UnitNameKind.GenericArchetype);
        }
        var pool = boss == null ? regularPool.ToList() : regularPool.Concat(new[] { boss }).ToList();
        var powers = pool.ToDictionary(c => c.Id, c => Power(c.Unit));
        // The legacy exact search builds six units and is only valid when the force cap permits it.
        var exactPreferred = CompanyBattleSession.MaximumCampaignBattleForceSize >= 6 ?
            BestExactPreferredForce(pool.ToArray(), powers, budget, low, high, boss) : null;
        if (exactPreferred != null)
        {
            ReplaceIsolatedRockSlugs(exactPreferred, pool, powers, boss);
            foreach (CompanyCharacter selected in exactPreferred)
            { selected.Employment = CompanyEmployment.Unavailable; selected.Unit.Side = 1; }
            if (boss != null) bossId = boss.Id;
            return exactPreferred;
        }

        int sapientTarget = Math.Min(4, pool.Count(IsSapient));
        int animalTarget = Math.Min(2, pool.Count - pool.Count(IsSapient));
        List<CompanyCharacter> bestUnderBudget = null;
        List<CompanyCharacter> bestInBand = null;
        double bestPower = -1;
        double bestInBandDistance = double.MaxValue;
        for (int attempt = 0; attempt < 40; attempt++)
        {
            // A low-budget battle need not repeatedly search for a fifth unit that cannot fit.
            if (bestInBand != null && attempt >= 6) break;
            if (attempt > 0 && attempt % 5 == 0)
            {
                // Explore fresh units with new equipment and progressively higher levels. The work
                // is bounded so generating an encounter cannot grow indefinitely.
                int extraLevels = rating == 1 ? 0 : attempt / 5;
                for (int variant = 0; variant < 8; variant++)
                {
                    Race race = races[state.Next(races.Length)];
                    CompanyCharacter candidate;
                    if (SpeciesPolicy.GetKind(race) == SpeciesKind.Sapient && extraLevels > 0)
                    {
                        int candidateLevel = (int)Math.Min(levelCap, (long)Math.Max(1, enemyRating) + extraLevels);
                        if (boss != null) candidateLevel = Math.Min(candidateLevel, Math.Max(1, boss.Unit.Level - 1));
                        candidate = SapientEnemyAtLevel(state, race, state.Next(3), candidateLevel);
                        VaryEnemyEquipment(state, candidate);
                    }
                    else if (SpeciesPolicy.GetKind(race) == SpeciesKind.Animal && extraLevels > 0)
                    {
                        int candidateLevel = (int)Math.Min(levelCap, (long)Math.Max(1, enemyRating - 2) + extraLevels);
                        candidate = AnimalEnemyAtLevel(state, race, candidateLevel);
                    }
                    else candidate = Enemy(state, race, enemyRating);
                    pool.Add(candidate); powers.Add(candidate.Id, Power(candidate.Unit));
                }
            }
            var force = new List<CompanyCharacter>(); double sum = 0;
            int sapients = 0, animals = 0;
            if (boss != null) { force.Add(boss); sum = powers[boss.Id]; sapients = 1; }

            // Establish the preferred composition using lower-power candidates first. If the full
            // 4+2 mix will not fit this rating's cap, keep the largest feasible partial mix.
            for (int pick = 0; pick < 96 && force.Count < CompanyBattleSession.MaximumCampaignBattleForceSize &&
                (sapients < sapientTarget || animals < animalTarget); pick++)
            {
                bool needSapient = sapients < sapientTarget;
                bool needAnimal = animals < animalTarget;
                bool preferSapient = needSapient && (!needAnimal || sapients / (double)sapientTarget <= animals / (double)animalTarget);
                var candidates = FeasibleCandidates(pool, powers, force, sum, high, preferSapient, boss);
                if (candidates.Length == 0 && needSapient && needAnimal)
                    candidates = FeasibleCandidates(pool, powers, force, sum, high, !preferSapient, boss);
                if (candidates.Length == 0) break;

                var selected = PickLowerPowerCandidate(state, candidates, powers);
                force.Add(selected); sum += powers[selected.Id];
                if (IsSapient(selected)) sapients++; else animals++;
            }

            // Fill affordable slots first, even when a smaller group already reaches the target band.
            for (int pick = 0; pick < 96 && force.Count < CompanyBattleSession.MaximumCampaignBattleForceSize; pick++)
            {
                bool needSapient = sapients < sapientTarget;
                bool needAnimal = animals < animalTarget;
                var candidates = needSapient || needAnimal
                    ? pool.Where(c => !force.Contains(c) && ((needSapient && IsSapient(c)) || (needAnimal && !IsSapient(c))))
                        .Where(c => CompatibleLevel(force, c, null, boss) && ForcePower(sum + powers[c.Id], force.Count + 1) <= high).ToArray()
                    : pool.Where(c => !force.Contains(c)).Where(c => CompatibleLevel(force, c, null, boss) && ForcePower(sum + powers[c.Id], force.Count + 1) <= high).ToArray();
                // If no underrepresented type can fit, allow a different feasible member to reach
                // the lower band rather than failing a rating that the pool can otherwise satisfy.
                if (candidates.Length == 0 && (needSapient || needAnimal))
                    candidates = pool.Where(c => !force.Contains(c)).Where(c => CompatibleLevel(force, c, null, boss) && ForcePower(sum + powers[c.Id], force.Count + 1) <= high).ToArray();
                if (candidates.Length == 0)
                {
                    // A lighter member may make room for an additional unit and a better total.
                    if (TrySwapAndAdd(pool, powers, force, ref sum, high, budget, boss))
                    {
                        sapients = force.Count(IsSapient); animals = force.Count - sapients;
                        continue;
                    }
                    break;
                }

                CompanyCharacter selected = candidates.OrderBy(c => c.Unit.Level).ThenBy(c => powers[c.Id]).First();
                force.Add(selected); sum += powers[selected.Id];
                if (IsSapient(selected)) sapients++; else animals++;
            }

            ImproveForce(pool, powers, force, ref sum, ref sapients, ref animals, low, high, boss);

            double assembledPower = ForcePower(sum, force.Count);
            if (force.Count > 0 && assembledPower <= high && (bestUnderBudget == null || force.Count > bestUnderBudget.Count || (force.Count == bestUnderBudget.Count && assembledPower > bestPower)))
            { bestUnderBudget = force.ToList(); bestPower = assembledPower; }
            if (force.Count > 0 && assembledPower >= low && assembledPower <= high)
            {
                double distance = Math.Abs(assembledPower - budget);
                if (bestInBand == null || force.Count > bestInBand.Count || (force.Count == bestInBand.Count && distance < bestInBandDistance))
                { bestInBand = force.ToList(); bestInBandDistance = distance; }
                if (force.Count >= CompanyBattleSession.MaximumCampaignBattleForceSize) break;
            }
        }
        if (bestInBand != null)
        {
            ReplaceIsolatedRockSlugs(bestInBand, pool, powers, boss);
            foreach (var selected in bestInBand)
            { selected.Employment = CompanyEmployment.Unavailable; selected.Unit.Side = 1; }
            if (boss != null) bossId = boss.Id;
            return bestInBand;
        }
        if (bestUnderBudget != null)
        {
            ReplaceIsolatedRockSlugs(bestUnderBudget, pool, powers, boss);
            foreach (var selected in bestUnderBudget)
            { selected.Employment = CompanyEmployment.Unavailable; selected.Unit.Side = 1; }
            if (boss != null) bossId = boss.Id;
            return bestUnderBudget;
        }
        throw new InvalidOperationException("The enabled species cannot currently form an enemy force for this contract.");
    }
    static void ReplaceIsolatedRockSlugs(List<CompanyCharacter> force, List<CompanyCharacter> pool, Dictionary<string, double> powers, CompanyCharacter boss)
    {
        if (force.Count >= 5) return;
        for (int i = 0; i < force.Count; i++)
        {
            var original = force[i];
            if (original.Unit.Race != Race.RockSlugs) continue;
            var replacement = pool.Where(c => c.Unit.Race != Race.RockSlugs && !force.Contains(c) && CompatibleLevel(force, c, original, boss))
                .OrderBy(c => Math.Abs(powers[c.Id] - powers[original.Id])).FirstOrDefault();
            if (replacement != null) force[i] = replacement;
            else { force.RemoveAt(i); i--; }
        }
    }
    static bool TrySwapAndAdd(List<CompanyCharacter> pool, Dictionary<string, double> powers,
        List<CompanyCharacter> force, ref double sum, double high, double target, CompanyCharacter boss)
    {
        int bestIndex = -1; CompanyCharacter bestReplacement = null, bestAddition = null;
        double bestDistance = double.MaxValue, bestSum = sum;
        double currentPower = ForcePower(sum, force.Count);
        for (int index = 0; index < force.Count; index++)
        {
            CompanyCharacter original = force[index];
            if (original == boss) continue;
            foreach (CompanyCharacter replacement in pool.Where(c => !force.Contains(c) && powers[c.Id] < powers[original.Id]))
            {
                if (!CompatibleLevel(force, replacement, original, boss)) continue;
                force[index] = replacement;
                foreach (CompanyCharacter addition in pool.Where(c => !force.Contains(c)))
                {
                    if (!CompatibleLevel(force, addition, null, boss)) continue;
                    double newSum = sum - powers[original.Id] + powers[replacement.Id] + powers[addition.Id];
                    double power = ForcePower(newSum, force.Count + 1);
                    if (power <= currentPower || power > high) continue;
                    double distance = Math.Abs(target - power);
                    if (distance < bestDistance)
                    { bestDistance = distance; bestIndex = index; bestReplacement = replacement; bestAddition = addition; bestSum = newSum; }
                }
                force[index] = original;
            }
        }
        if (bestIndex < 0) return false;
        force[bestIndex] = bestReplacement;
        force.Add(bestAddition);
        sum = bestSum;
        return true;
    }

    static void ImproveForce(List<CompanyCharacter> pool, Dictionary<string, double> powers,
        List<CompanyCharacter> force, ref double sum, ref int sapients, ref int animals,
        double low, double high, CompanyCharacter boss)
    {
        for (int upgrade = 0; upgrade < 96 && force.Count > 0 && ForcePower(sum, force.Count) < low; upgrade++)
        {
            CompanyCharacter replacement = null;
            int replacementIndex = -1;
            double crossingPower = double.MaxValue, bestUnderPower = double.MinValue;
            for (int index = 0; index < force.Count; index++)
            {
                CompanyCharacter current = force[index];
                if (current == boss) continue;
                foreach (CompanyCharacter candidate in pool.Where(c => !force.Contains(c) && CompatibleLevel(force, c, current, boss)))
                {
                    double projected = ForcePower(sum - powers[current.Id] + powers[candidate.Id], force.Count);
                    if (projected <= ForcePower(sum, force.Count) || projected > high) continue;
                    if (projected >= low)
                    {
                        if (projected < crossingPower)
                        { crossingPower = projected; replacement = candidate; replacementIndex = index; }
                    }
                    else if (crossingPower == double.MaxValue && projected > bestUnderPower)
                    { bestUnderPower = projected; replacement = candidate; replacementIndex = index; }
                }
            }
            if (replacement == null) break;
            var previous = force[replacementIndex];
            sum = sum - powers[previous.Id] + powers[replacement.Id];
            if (IsSapient(previous) != IsSapient(replacement))
            {
                if (IsSapient(previous)) { sapients--; animals++; }
                else { animals--; sapients++; }
            }
            force[replacementIndex] = replacement;
        }
    }

    sealed class AnimalPair
    {
        public int First, Second;
        public double Power;
    }
    static List<CompanyCharacter> BestExactPreferredForce(CompanyCharacter[] pool, Dictionary<string, double> powers,
        double budget, double low, double high, CompanyCharacter requiredSapient = null)
    {
        var sapients = pool.Where(IsSapient).ToArray();
        var animals = pool.Where(c => !IsSapient(c)).ToArray();
        if (sapients.Length < 4 || animals.Length < 2) return null;
        // Skip the combinatorial search when even the cheapest 4+2 formation exceeds the budget.
        double minimumSum = sapients.Select(c => powers[c.Id]).OrderBy(p => p).Take(4).Sum() +
            animals.Select(c => powers[c.Id]).OrderBy(p => p).Take(2).Sum();
        if (minimumSum * CompanyPower.FormationMultiplier(6) > high) return null;

        var pairs = new List<AnimalPair>();
        for (int first = 0; first < animals.Length - 1; first++)
            for (int second = first + 1; second < animals.Length; second++)
                if (Math.Abs(animals[first].Unit.Level - animals[second].Unit.Level) <= 3)
                    pairs.Add(new AnimalPair { First = first, Second = second, Power = powers[animals[first].Id] + powers[animals[second].Id] });
        pairs.Sort((left, right) => left.Power.CompareTo(right.Power));
        var compatiblePairs = new Dictionary<string, List<AnimalPair>>();

        double formation = CompanyPower.FormationMultiplier(6);
        double targetSum = budget / formation;
        List<CompanyCharacter> best = null;
        double bestDistance = double.MaxValue;
        for (int first = 0; first < sapients.Length - 3; first++)
            for (int second = first + 1; second < sapients.Length - 2; second++)
                for (int third = second + 1; third < sapients.Length - 1; third++)
                    for (int fourth = third + 1; fourth < sapients.Length; fourth++)
                    {
                        if (requiredSapient != null && sapients[first] != requiredSapient && sapients[second] != requiredSapient &&
                            sapients[third] != requiredSapient && sapients[fourth] != requiredSapient) continue;
                        var regularLevels = new[] { sapients[first], sapients[second], sapients[third], sapients[fourth] }
                            .Where(c => c != requiredSapient).Select(c => c.Unit.Level).ToArray();
                        int minimumLevel = regularLevels.Min(), maximumLevel = regularLevels.Max();
                        if (maximumLevel - minimumLevel > 3) continue;
                        string levelKey = minimumLevel + ":" + maximumLevel;
                        if (!compatiblePairs.TryGetValue(levelKey, out var levelPairs))
                        {
                            levelPairs = pairs.Where(p => animals[p.First].Unit.Level >= maximumLevel - 3 &&
                                animals[p.Second].Unit.Level >= maximumLevel - 3 &&
                                animals[p.First].Unit.Level <= minimumLevel + 3 &&
                                animals[p.Second].Unit.Level <= minimumLevel + 3).ToList();
                            compatiblePairs.Add(levelKey, levelPairs);
                        }
                        double sapientSum = powers[sapients[first].Id] + powers[sapients[second].Id] +
                            powers[sapients[third].Id] + powers[sapients[fourth].Id];
                        int near = LowerBoundPair(levelPairs, targetSum - sapientSum);
                        for (int candidateIndex = Math.Max(0, near - 1); candidateIndex < levelPairs.Count && candidateIndex <= near; candidateIndex++)
                        {
                            AnimalPair pair = levelPairs[candidateIndex];
                            double forcePower = (sapientSum + pair.Power) * formation;
                            if (forcePower < low || forcePower > high) continue;
                            double distance = Math.Abs(forcePower - budget);
                            if (distance >= bestDistance) continue;
                            bestDistance = distance;
                            best = new List<CompanyCharacter>
                            {
                                sapients[first], sapients[second], sapients[third], sapients[fourth],
                                animals[pair.First], animals[pair.Second]
                            };
                        }
                    }
        return best;
    }
    static int LowerBoundPair(List<AnimalPair> pairs, double power)
    {
        int low = 0, high = pairs.Count;
        while (low < high)
        {
            int middle = low + (high - low) / 2;
            if (pairs[middle].Power < power) low = middle + 1;
            else high = middle;
        }
        return low;
    }
    static bool IsSapient(CompanyCharacter character) => SpeciesPolicy.GetKind(character.Unit.Race) == SpeciesKind.Sapient;
    static double ForcePower(double sum, int count) => sum * CompanyPower.FormationMultiplier(count);
    static CompanyCharacter[] FeasibleCandidates(List<CompanyCharacter> pool, Dictionary<string, double> powers, List<CompanyCharacter> force, double sum, double high, bool sapient, CompanyCharacter boss)
    {
        return pool.Where(c => !force.Contains(c) && IsSapient(c) == sapient)
            .Where(c => CompatibleLevel(force, c, null, boss) && ForcePower(sum + powers[c.Id], force.Count + 1) <= high).ToArray();
    }
    static CompanyCharacter PickLowerPowerCandidate(CompanyCampaign state, CompanyCharacter[] candidates, Dictionary<string, double> powers)
    {
        var lowerPower = candidates.OrderBy(c => powers[c.Id]).Take(Math.Max(1, (candidates.Length + 2) / 3)).ToArray();
        return lowerPower[state.Next(lowerPower.Length)];
    }
    internal static void EnsureEnemyForce(CompanyCampaign state, CompanyContract contract)
    {
        if (contract == null || contract.Status != CompanyContractStatus.Active)
            throw new InvalidOperationException("This target is no longer available.");
        if (contract.EnemyIds.Count > 0)
        {
            if (!Survivors(state, contract).Any()) throw new InvalidOperationException("This target is no longer available.");
            return;
        }
        if (contract.DefeatedIds.Count > 0) throw new InvalidOperationException("This target has an invalid saved roster.");

        // The offer fixes the rating and reward; only materialize the force when the company reaches the target.
        string bossId;
        double nominalTarget = contract.TargetPower > 0 ? contract.TargetPower : Budget(contract.Rating);
        double difficultyMultiplier = DifficultyMultiplier(state);
        int priorContracts = state.EarlyContractsEncountered;
        if (!state.EarlyContractMercyInitialized)
            priorContracts = state.Contracts.Count(c => c != contract && !c.Introductory &&
                (c.Status == CompanyContractStatus.Completed || (c.EnemyIds != null && c.EnemyIds.Count > 0)));
        double earlyMercy = contract.Introductory ? 1 : 1 - .05 * Math.Max(0, 4 - priorContracts);
        List<CompanyCharacter> force;
        if (contract.Introductory)
        {
            var sapients = SpeciesPolicy.GetAvailable(SpeciesUse.Enemy).Where(r => SpeciesPolicy.GetKind(r) == SpeciesKind.Sapient && SpeciesPolicy.IsAllowed(r, SpeciesUse.Mercenary)).ToArray();
            if (sapients.Length == 0 || !SpeciesPolicy.IsAllowed(Race.SpitterSlugs, SpeciesUse.Enemy))
                throw new InvalidOperationException("Novice contracts require an enabled sapient species and Spitter Slugs.");
            bossId = null;
            force = new List<CompanyCharacter> { Enemy(state, sapients[state.Next(sapients.Length)], 1), Enemy(state, Race.SpitterSlugs, 1), Enemy(state, Race.SpitterSlugs, 1) };
            foreach (var enemy in force) { enemy.Employment = CompanyEmployment.Unavailable; enemy.Unit.Side = 1; }
        }
        else force = Generate(state, contract.Rating, contract.Objective == CompanyContractObjective.RoutBoss, out bossId, nominalTarget * difficultyMultiplier * earlyMercy);
        if (!contract.Introductory)
        {
            state.EarlyContractMercyInitialized = true;
            state.EarlyContractsEncountered = Math.Min(4, priorContracts + 1);
        }
        contract.EnemyIds = force.Select(c => c.Id).ToList();
        contract.DefeatedIds = new List<string>();
        contract.BossCharacterId = bossId;
        contract.Power = CompanyPower.Force(force.Select(c => c.Unit));
        // Keep the nominal target for compatibility with existing campaign records.
        contract.RewardReferencePower = nominalTarget;
        state.Characters.AddRange(force);
    }
    internal static void EnsureTown(CompanyCampaign state, CompanyTown town)
    { EnsureTownCore(state, town, false); }
    static void EnsureTownCore(CompanyCampaign state, CompanyTown town, bool forceRefresh)
    {
        if (state.Preview || (town.ContractRefreshDay > state.ElapsedDays)) return;
        bool openingPool = !forceRefresh && state.ElapsedDays == 0 && state.ContractsCompleted == 0 && town.ContractRefreshDay == 0 &&
            state.Towns.Count > 0 && town.Id == state.Towns[0].Id;
        if (SpeciesPolicy.GetAvailable(SpeciesUse.Enemy).Length == 0)
        {
            town.ContractRefreshDay = state.ElapsedDays + RefreshDays;
            return;
        }
        double pressure = CalendarPressure(state);
        double companyPower = OfferReferencePower(state);
        // Reputation still contributes, but cannot prevent a growing company from
        // seeing appropriately challenging work. Keep the easier offer floor intact.
        int reputationMaximum = Math.Max(ReputationRatingCeiling(state),
            MinimumOfferRating(companyPower * 1.5, int.MaxValue));
        int reputationMinimum = MinimumOfferRatingForState(state, companyPower, reputationMaximum);
        bool firstVisit = !forceRefresh && town.ContractRefreshDay == 0;
        var existingOffers = state.Contracts.Where(c => c.TownId == town.Id && c.Status == CompanyContractStatus.Offered).ToList();
        int offerCount = firstVisit ? (openingPool ? StandardOfferCount : Math.Max(0, StandardOfferCount - existingOffers.Count)) : 1;
        CompanyContract replacement = null;
        if (!firstVisit && existingOffers.Count >= StandardOfferCount)
        {
            replacement = existingOffers[0];
            existingOffers.RemoveAt(0);
        }
        bool hasNormal = existingOffers.Any(c => !c.Introductory && c.MercyReduction <= 0 && c.RelativeDifficulty > 0 && c.RelativeDifficulty <= 1);
        Race[] availableEnemies = SpeciesPolicy.GetAvailable(SpeciesUse.Enemy);
        bool canOfferBoss = state.ContractsCompleted >= OpeningContractCount && availableEnemies.Any(r =>
            SpeciesPolicy.GetKind(r) == SpeciesKind.Sapient && SpeciesPolicy.IsAllowed(r, SpeciesUse.Mercenary));
        int bossOfferIndex = canOfferBoss && !existingOffers.Any(c => c.Objective == CompanyContractObjective.RoutBoss) && offerCount > 0
            ? (firstVisit ? state.Next(offerCount) : (state.Next(StandardOfferCount) == 0 ? 0 : -1)) : -1;
        int targetMinDistance = openingPool ? OpeningTargetMinDistance : 2;
        int targetMaxDistance = openingPool ? OpeningTargetMaxDistance : 4;
        for (int i = 0; i < offerCount; i++)
        {
            int rating = openingPool ? (i < OpeningContractCount ? 1 : 2) : OfferRating(state, firstVisit ? i : state.Next(StandardOfferCount), pressure, companyPower, reputationMaximum);
            int pressureAge = CalendarAgeDays(state);
            var possible = Enumerable.Range(0, state.Terrain.Length).Where(tile =>
                !state.Towns.Any(t => t.Tile == tile) &&
                !state.Contracts.Any(c => c != replacement && (c.Status == CompanyContractStatus.Active || c.Status == CompanyContractStatus.Offered) && c.Tile == tile) &&
                Distance(state, tile, town.Tile) >= targetMinDistance && Distance(state, tile, town.Tile) <= targetMaxDistance &&
                (!openingPool || !state.Contracts.Any(c => (c.Status == CompanyContractStatus.Active || c.Status == CompanyContractStatus.Offered) &&
                    c.TownId == town.Id && Distance(state, c.Tile, tile) < OpeningTargetMinSeparation))).ToArray();
            if (possible.Length == 0) break;
            if (replacement != null)
            {
                foreach (string id in replacement.EnemyIds) state.Characters.RemoveAll(c => c.Id == id);
                state.Contracts.Remove(replacement); replacement = null;
            }
            bool novice = openingPool && i < OpeningContractCount;
            double relativeDifficulty = 1;
            if (!novice && hasNormal)
            {
                int maximum = state.ElapsedDays < 30 ? 135 : 150;
                var used = state.Contracts.Where(c => c.TownId == town.Id && c.Status == CompanyContractStatus.Offered)
                    .Select(c => (int)Math.Round(c.RelativeDifficulty * 100)).ToArray();
                var choices = Enumerable.Range(115, maximum - 114).Where(value => !used.Contains(value)).ToArray();
                relativeDifficulty = (choices.Length == 0 ? 125 : choices[state.Next(choices.Length)]) / 100.0;
            }
            if (!novice && relativeDifficulty == 1) hasNormal = true;
            var contract = new CompanyContract { Id = Guid.NewGuid().ToString("N"), TownId = town.Id, Rating = rating,
                Reward = novice ? Reward(1, 0) : Reward(rating, 0), DeterministicReward = !novice,
                RelativeDifficulty = relativeDifficulty,
                Introductory = openingPool && i < OpeningContractCount,
                Tile = possible[state.Next(possible.Length)], Power = 0, EnemyIds = new List<string>(), DefeatedIds = new List<string>(),
                Objective = i == bossOfferIndex ? CompanyContractObjective.RoutBoss : CompanyContractObjective.RoutForce,
                DifficultyRevision = DifficultyRevision, CalendarAgeDays = pressureAge, CalendarPressure = pressure };
            state.Contracts.Add(contract);
        }
        town.ContractRefreshDay = state.ElapsedDays + RefreshDays;
    }
    internal static int Distance(CompanyCampaign state, int a, int b)
    { return Math.Abs(a % state.Width - b % state.Width) + Math.Abs(a / state.Width - b / state.Width); }
    internal static void OfferMercyAfterLoss(CompanyCampaign state, int losses, int deployedMercenaries)
    {
        if (state.Ended || losses < 1 || state.Towns.Count == 0) return;
        var town = state.Towns.OrderBy(t => Distance(state, state.Position, t.Tile)).First();
        // Seed an unvisited town's normal offers before replacing some with recovery work.
        if (town.ContractRefreshDay == 0) EnsureTownCore(state, town, false);
        int originalRefresh = town.ContractRefreshDay;
        double lossFraction = Math.Min(1, losses / (double)Math.Max(1, deployedMercenaries));
        double reduction = Math.Min(.65, .15 + .5 * lossFraction);
        var before = new HashSet<string>(state.Contracts.Select(c => c.Id));
        for (int attempt = 0; attempt < 2; attempt++)
        {
            town.ContractRefreshDay = state.ElapsedDays;
            EnsureTownCore(state, town, true);
            var created = state.Contracts.Where(c => c.TownId == town.Id && c.Status == CompanyContractStatus.Offered && !before.Contains(c.Id)).ToArray();
            foreach (var offer in created.Take(2))
            {
                offer.RelativeDifficulty = .75;
                offer.Introductory = false;
                offer.MercyReduction = reduction;
                offer.MercyExpiryDay = checked(state.ElapsedDays + 14);
                before.Add(offer.Id);
            }
        }
        if (originalRefresh > state.ElapsedDays) town.ContractRefreshDay = originalRefresh;
    }
    internal static void Accept(CompanyCampaign state, CompanyContract contract)
    {
        if (state.Busy || state.InBattle || contract.Status != CompanyContractStatus.Offered || !state.Towns.Any(t => t.Id == contract.TownId && t.Tile == state.Position))
            throw new InvalidOperationException("Visit the offering town to accept this contract.");
        if (contract.RelativeDifficulty > 0)
        {
            if (!contract.Introductory) contract.DeterministicReward = true;
            int standard = StandardReward(state, contract);
            double target = OfferTarget(state, contract);
            contract.Rating = RatingForTarget(target);
            contract.Reward = standard;
            contract.TargetPower = target;
        }
        contract.Status = CompanyContractStatus.Active; contract.Deadline = state.ElapsedDays + DeadlineDays;
    }
    internal static void Fail(CompanyCampaign state, CompanyContract contract, bool abandoned)
    {
        if (contract.Status != CompanyContractStatus.Active) return;
        contract.Status = abandoned ? CompanyContractStatus.Abandoned : CompanyContractStatus.Expired;
        state.Reputation = Math.Max(0, state.Reputation - contract.Rating);
    }
    internal static bool Complete(CompanyCampaign state, CompanyContract contract)
    {
        if (contract.Status != CompanyContractStatus.Active || contract.EnemyIds.Count == 0) return false;
        if (contract.Objective == CompanyContractObjective.RoutBoss)
        {
            if (string.IsNullOrEmpty(contract.BossCharacterId) || !contract.DefeatedIds.Contains(contract.BossCharacterId)) return false;
        }
        else if (Survivors(state, contract).Any()) return false;
        int payment = ExpectedReward(state, contract);
        contract.PaidReward = payment;
        contract.Status = CompanyContractStatus.Completed; state.Gold += payment;
        state.Reputation++; state.TotalGoldEarned += payment; state.ContractsCompleted++;
        return true;
    }
    internal static bool HasReleasedBossForce(CompanyContract contract)
    {
        return contract != null && contract.Objective == CompanyContractObjective.RoutBoss &&
            contract.Status == CompanyContractStatus.Completed && contract.EnemyIds != null && contract.EnemyIds.Count == 0 &&
            contract.DefeatedIds != null && contract.DefeatedIds.Count == 0 && contract.Power == 0 &&
            string.IsNullOrEmpty(contract.BossCharacterId);
    }
    internal static void ReleaseCompletedBossForce(CompanyCampaign state, CompanyContract contract)
    {
        if (contract == null || contract.Objective != CompanyContractObjective.RoutBoss ||
            contract.Status != CompanyContractStatus.Completed) return;
        if (contract.EnemyIds == null) contract.EnemyIds = new List<string>();
        if (contract.DefeatedIds == null) contract.DefeatedIds = new List<string>();

        var enemyIds = new HashSet<string>(contract.EnemyIds.Where(id => id != state.LeaderId &&
            !state.Members.Any(member => member.CharacterId == id)));
        if (enemyIds.Count > 0)
        {
            var enemyUnits = new HashSet<Unit>(state.Characters.Where(c => enemyIds.Contains(c.Id)).Select(c => c.Unit));
            foreach (var character in state.Characters)
                if (!enemyIds.Contains(character.Id))
                {
                    if (character.Unit.KilledBy != null && enemyUnits.Contains(character.Unit.KilledBy)) character.Unit.KilledBy = null;
                    if (character.Unit.AttractedTo != null && enemyUnits.Contains(character.Unit.AttractedTo)) character.Unit.AttractedTo = null;
                }
            state.Characters.RemoveAll(c => enemyIds.Contains(c.Id));
            if (state.Battle != null && state.Battle.ContractId == contract.Id && state.Battle.DeployedIds != null)
                state.Battle.DeployedIds = state.Battle.DeployedIds.Where(id => !enemyIds.Contains(id)).ToArray();
        }

        // The battle event and result summary are recorded before this cleanup. Keep only the completed contract's public history.
        contract.EnemyIds.Clear(); contract.DefeatedIds.Clear(); contract.BossCharacterId = null; contract.Power = 0; contract.RewardReferencePower = 0;
    }
    internal static void Validate(CompanyCampaign state)
    {
        if (state.Contracts == null || state.Memorial == null) throw new InvalidOperationException("Missing contract records.");
        if (state.CompanyRulesVersion != 7) throw new InvalidOperationException("Unsupported company rules version.");
        if (state.Battle != null)
        {
            var battle = state.Battle;
            var battleContract = battle.RoadEventId == null ? state.Contracts.SingleOrDefault(c => c.Id == battle.ContractId) : null;
            if (string.IsNullOrEmpty(battle.Id) || !Enum.IsDefined(typeof(CompanyBattlePhase), battle.Phase) ||
                (battle.RoadEventId == null ? battleContract == null || battleContract.EnemyIds == null ||
                    (battleContract.EnemyIds.Count == 0 && (!HasReleasedBossForce(battleContract) || battle.Phase == CompanyBattlePhase.Deployment)) :
                    state.RoadEvent == null || state.RoadEvent.Id != battle.RoadEventId || state.RoadEvent.Kind != CompanyRoadEventKind.SpitterSlugs || battle.ContractId != null) || battle.ReturnTile < 0 || battle.ReturnTile >= state.Terrain.Length ||
                battle.TargetTile < 0 || battle.TargetTile >= state.Terrain.Length ||
                (battle.DeployedIds != null && (battle.DeployedIds.Distinct().Count() != battle.DeployedIds.Length || battle.DeployedIds.Any(id => !state.Characters.Any(c => c.Id == id)))))
                throw new InvalidOperationException("Invalid saved battle transition.");
        }
        var ids = new HashSet<string>();
        foreach (var c in state.Contracts)
        {
            if (c == null || !ids.Add(c.Id) || !Enum.IsDefined(typeof(CompanyContractObjective), c.Objective) || c.Rating < 1 || c.Tile < 0 || c.Tile >= state.Terrain.Length || c.Reward < 0 ||
                c.DifficultyRevision < 0 || c.CalendarAgeDays < 0 || double.IsNaN(c.CalendarPressure) || double.IsInfinity(c.CalendarPressure) || c.CalendarPressure < 0 ||
                c.EnemyIds == null || c.DefeatedIds == null || c.EnemyIds.Distinct().Count() != c.EnemyIds.Count ||
                (c.Objective == CompanyContractObjective.RoutForce && !string.IsNullOrEmpty(c.BossCharacterId)) ||
                (c.EnemyIds.Count == 0 && (c.DefeatedIds.Count != 0 || c.Power != 0)) ||
                (c.EnemyIds.Count > 0 && (c.Power <= 0 || double.IsNaN(c.Power) || double.IsInfinity(c.Power))) ||
                c.DefeatedIds.Except(c.EnemyIds).Any() || c.EnemyIds.Any(id => !state.Characters.Any(person => person.Id == id)) ||
                (!string.IsNullOrEmpty(c.BossCharacterId) && (!c.EnemyIds.Contains(c.BossCharacterId) ||
                    !state.Characters.Any(person => person.Id == c.BossCharacterId && SpeciesPolicy.GetKind(person.Unit.Race) == SpeciesKind.Sapient))) ||
                (c.Objective == CompanyContractObjective.RoutBoss && c.EnemyIds.Count > 0 && string.IsNullOrEmpty(c.BossCharacterId)))
                throw new InvalidOperationException("Invalid contract/enemy identity.");
        }
    }
}
internal sealed class CompanyContractDeadlines : ICompanyDailySystem
{
    public CompanyDailyStage Stage { get { return CompanyDailyStage.Deadlines; } }
    public void Apply(CompanyCampaign state)
    {
        var expired = state.Contracts.Where(c => c.Status == CompanyContractStatus.Active && state.ElapsedDays >= c.Deadline).ToArray();
        foreach (var c in expired) CompanyContracts.Fail(state, c, false);
        if (expired.Length > 0) { state.PendingDecisionKind = "Contracts"; state.PendingDecision = expired.Length + " contract(s) expired. Targets were removed and reputation decreased."; }
    }
}
