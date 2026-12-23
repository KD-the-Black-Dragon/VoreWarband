// Modified for the VoreWar mercenary-company conversion.
// 2026-12-19: Retire accelerated training from the universal trainer.
// 2026-12-07: Replace purchased armor AC with health and add nine graduated weapon tiers.
// 2026-12-07: Unlock gear and spell tiers at five-reputation intervals.
// 2026-12-05: Revise campaign balance, recovery and player feedback from playtesting.
// See CHANGES.md for the fork's change record and License.txt for GPL-3.0 terms.
// Added by the VoreWar mercenary-company conversion fork.
// 2026-12-03: Allow immediate weapon assignment and make accelerated training grant level-target XP.
// 2026-12-02: Reprice basic armor and accessories and support immediate equipment assignment.
// 2026-12-01: Offer permanent and accelerated universal training.
// 2026-12-01: Support permanent universal skill training at town trainers.
// 2026-11-30: Price ultimate spellbooks and apply natural animal armor.
// 2026-11-30: Add trainer abilities and bind purchased spells directly to characters.
// 2026-11-29: Offer Deflect and mass protection and damage buffs as spellbooks.
// 2026-11-28: Reduce weapon tier jumps and update saved company weapons.
// 2026-11-28: Add species-specific natural animal attacks.
// 2026-11-20: Set company bows and Spitter Slug attacks to range four, including saved gear.
// 2026-11-20: Preserve fractional damage through armor and damage previews.
// 2026-11-09: Tier company spellbooks by actual spell power and rotate a small town selection on payday.
// 2026-11-09: Retire Trance from the company spellbook shop (spell review).
// 2026-11-08: Use generic tiered weapon names and assign heavy art to the strongest half of each active weapon class.
// 2026-11-08: Assign explicit shared artwork families and preserve a retired dagger art option.
// 2026-11-08: Standardize new ranged weapons to four tiered choices with shared range and accuracy.
// 2026-11-08: Lower shop ranged weapon damage while preserving each weapon's range and accuracy trade-off.
// 2026-11-08: Rebalance weapon tiers against full armor sets and update armor bonuses and names.
// 2026-11-06: Add reputation-tiered utility and high-level spellbooks (spec 40C).
// 2026-11-05: Make basic protection affordable while preserving premium investment and combat values (spec 38 phase B).
// 2026-11-05: Calibrate light armor evasion from paired native battle measurements (spec 38 phase A).
// 2026-11-01: Nine-slot company catalog, stable gear ownership and safe stat changes (spec 08).
// 2026-11-04: Armor deflection/evasion, item comparisons and merchant categories (spec 34 slice 4).
// 2026-11-04: Three reputation-unlocked gear tiers, investment prices and recruitment valuation (spec 34 slice 5).
// 2026-11-08: Retire evasion-granting armor from shops and new recruit generation while preserving saved items.
// 2026-11-01: Define enemy-only weak slug ranged gear without adding it to company shops (spec 09).
// 2026-11-01: Provide safe body-part armor protection for both company and original Pure Tactical inventories (spec 11).
// See CHANGES.md for the fork change record and License.txt for GPL-3.0 terms.
// 2026-11-03: Implement four active stats and agreed combat rules (spec 29).
using System;
using System.Collections.Generic;
using System.Linq;

internal enum CompanyEmployment { Candidate, Employed, Former, Unavailable }
internal enum CompanySlot { Helmet, Torso, Legs, Arms, Accessory, Melee, Ranged, Spell1, Spell2 }
internal enum CompanySpellCategory { Damage, Buff, Debuff, Other }
internal static class CompanyEquipment
{
    internal sealed class Definition
    {
        public string Id, Name;
        public CompanySlot Slot;
        public int Cost, Protection, ArmorClass, HealthBonus, Tier = 1, Graphic = -1;
        public int SpellPowerTier;
        public CompanySpellCategory SpellCategory;
        public float Evasion;
        public bool EnemyOnly, Retired;
        public Func<Item> Create;
    }
    // Whitelist intentionally omits potions, healing equipment and retired ability grants.
    internal static readonly Definition[] Catalog = BuildCatalog().ToArray();
    static CompanyEquipment()
    {
        AssignWeaponArtFamilies();
    }
    static Definition NaturalAttack(string id, string name, int damage)
    {
        return new Definition { Id = id, Name = name, Slot = CompanySlot.Melee, EnemyOnly = true, Graphic = -1,
            Create = () => new Weapon(name, "Natural melee attack", 0, -1, damage, 1, 1, false) };
    }
    static IEnumerable<Definition> BuildCatalog()
    {
        // Stable legacy IDs/stats remain valid for already serialized equipment.
        yield return Weapon("weapon.mace", "Sword", 70, false, 4, 1, 0, graphic: CompanyWeaponArtCatalog.LightMelee);
        yield return Weapon("weapon.axe", "Sword II", 200, false, 9, 1, 2, retired: true, graphic: CompanyWeaponArtCatalog.HeavyMelee);
        yield return Weapon("weapon.bow", "Bow", 90, true, 3, 6, 0, graphic: CompanyWeaponArtCatalog.LightRanged);
        yield return Weapon("weapon.compound", "Bow II", 240, true, 8, 6, 2, graphic: CompanyWeaponArtCatalog.HeavyRanged);
        yield return Armor("armor.helmet", "Helmet", CompanySlot.Helmet, 50, Stat.Agility, 2, 1);
        yield return Armor("armor.torso", "Tunic", CompanySlot.Torso, 100, Stat.Strength, 4, 2);
        yield return Armor("armor.legs", "Greaves", CompanySlot.Legs, 36, Stat.Strength, 2, 0, .06f);
        yield return Armor("armor.arms", "Bracers", CompanySlot.Arms, 60, Stat.Strength, 2, 1);
        yield return Armor("accessory.charm", "Insight charm", CompanySlot.Accessory, 30, Stat.Intelligence, 1);
        yield return new Definition { Id = "natural.slug", Name = "Slug slime", Slot = CompanySlot.Ranged, EnemyOnly = true, Graphic = -1,
            Create = () => new Weapon("Slug slime", "Weak natural ranged attack", 0, -1, 2, 4, 1, true) };
        yield return NaturalAttack("natural.spring-slug", "Slug Headbash", 3);
        yield return NaturalAttack("natural.rock-slug", "Slug Body Slam", 5);
        yield return NaturalAttack("natural.coral-slug", "Slug Stinger", 4);
        yield return NaturalAttack("natural.wolf", "Wolf Claws", 5);
        yield return NaturalAttack("natural.mantis", "Mantis Scythes", 6);
        yield return Book("spell.bolt", "Power Bolt", SpellTypes.PowerBolt, 30, CompanySpellCategory.Damage);
        yield return Book("spell.fireball", "Fireball", SpellTypes.Fireball, 45, CompanySpellCategory.Damage);
        yield return Book("spell.valor", "Valor", SpellTypes.Valor, 60, CompanySpellCategory.Buff);
        yield return Book("ability.push", "Push", SpellTypes.Push, 60, CompanySpellCategory.Other);
        yield return Book("ability.called-shot", "Called Shot", SpellTypes.CalledShot, 60, CompanySpellCategory.Other);
        yield return Book("ability.gut-punch", "Gut Punch", SpellTypes.GutPunch, 60, CompanySpellCategory.Other);
        yield return Book("ability.defend", "Defend", SpellTypes.Defend, 60, CompanySpellCategory.Other);
        yield return Book("ability.rush", "Rush", SpellTypes.Rush, 60, CompanySpellCategory.Other);
        yield return Book("ability.pin-down", "Pin Down", SpellTypes.PinDown, 60, CompanySpellCategory.Other);
        yield return Book("ability.suppress", "Suppress", SpellTypes.Suppress, 60, CompanySpellCategory.Other);
        yield return Book("spell.shield", "Shield", SpellTypes.Shield, 60, CompanySpellCategory.Buff);
        yield return Book("spell.deflect", "Deflect", SpellTypes.Deflect, 220, CompanySpellCategory.Buff);
        yield return Book("spell.massvalor", "Mass Valor", SpellTypes.MassValor, 1000, CompanySpellCategory.Buff);
        yield return Book("spell.massshield", "Mass Shield", SpellTypes.MassShield, 1000, CompanySpellCategory.Buff);
        yield return Book("spell.massdeflect", "Mass Deflect", SpellTypes.MassDeflect, 550, CompanySpellCategory.Buff);
        yield return Book("spell.predation", "Predation", SpellTypes.Predation, 170, CompanySpellCategory.Buff);
        yield return Book("spell.mending", "Mending", SpellTypes.Mending, 180, CompanySpellCategory.Other);
        yield return Book("spell.preyshex", "Prey's Hex", SpellTypes.PreysHex, 90, CompanySpellCategory.Debuff);
        yield return Book("spell.arcbolt", "Arc Bolt", SpellTypes.ArcBolt, 210, CompanySpellCategory.Damage);
        yield return Book("spell.iceblast", "Ice Blast", SpellTypes.IceBlast, 240, CompanySpellCategory.Damage);
        yield return Book("spell.cinder", "Cinder Field", SpellTypes.CinderField, 270, CompanySpellCategory.Damage);
        yield return Book("spell.poison", "Poison", SpellTypes.Poison, 220, CompanySpellCategory.Debuff);
        yield return Book("spell.bolas", "Bolas", SpellTypes.Bolas, 200, CompanySpellCategory.Debuff);
        yield return Book("spell.diamondstorm", "Diamond Storm", SpellTypes.DiamondStorm, 440, CompanySpellCategory.Damage);
        yield return Book("spell.enlarge", "Enlarge", SpellTypes.Enlarge, 360, CompanySpellCategory.Buff);
        yield return Book("spell.preyscurse", "Prey's Curse", SpellTypes.PreysCurse, 420, CompanySpellCategory.Debuff);
        yield return Book("spell.summon", "Summon", SpellTypes.Summon, 1000, CompanySpellCategory.Other);
        yield return Book("spell.maw", "Maw", SpellTypes.Maw, 430, CompanySpellCategory.Other);
        yield return Book("spell.flamberge", "Flamberge", SpellTypes.Flamberge, 900, CompanySpellCategory.Damage);
        yield return Book("spell.diminishment", "Diminishment", SpellTypes.Diminishment, 650, CompanySpellCategory.Debuff);
        yield return Book("spell.gatemaw", "Gate Maw", SpellTypes.GateMaw, 700, CompanySpellCategory.Other);
        yield return Book("spell.trance", "Trance", SpellTypes.Trance, 360, CompanySpellCategory.Debuff, retired: true);
        yield return Weapon("weapon.cleaver", "Sword I", 100, false, 6, 1, graphic: CompanyWeaponArtCatalog.LightMelee);
        yield return Weapon("weapon.hunting", "Bow I", 120, true, 5, 6, graphic: CompanyWeaponArtCatalog.LightRanged);
        yield return Weapon("weapon.mace.2", "Sword II", 180, false, 9, 1, 2, 1.4f, graphic: CompanyWeaponArtCatalog.HeavyMelee);
        yield return Weapon("weapon.bow.2", "Bow II", 230, true, 8, 6, 2, 1.4f, true, CompanyWeaponArtCatalog.HeavyRanged);
        yield return Weapon("weapon.warbow.2", "Bow II", 260, true, 8, 6, 2, 1, true, CompanyWeaponArtCatalog.HeavyRanged);
        yield return Weapon("weapon.mace.3", "Sword III", 300, false, 14, 1, 3, 1.55f, graphic: CompanyWeaponArtCatalog.HeavyMelee);
        yield return Weapon("weapon.axe.3", "Sword III", 900, false, 14, 1, 3, retired: true, graphic: CompanyWeaponArtCatalog.HeavyMelee);
        yield return Weapon("weapon.bow.3", "Bow III", 360, true, 13, 6, 3, graphic: CompanyWeaponArtCatalog.HeavyRanged);
        yield return Weapon("weapon.warbow.3", "Bow III", 1000, true, 13, 6, 3, 1, true, CompanyWeaponArtCatalog.HeavyRanged);
        string[] roman = { "IV", "V", "VI", "VII", "VIII", "IX" };
        int[] swordCosts = { 460, 680, 960, 1300, 1700, 2150 };
        int[] bowCosts = { 550, 800, 1120, 1500, 1950, 2450 };
        for (int i = 0; i < roman.Length; i++)
        {
            int tier = i + 4;
            yield return Weapon("weapon.sword." + tier, "Sword " + roman[i], swordCosts[i], false, 0, 1, tier);
            yield return Weapon("weapon.bow." + tier, "Bow " + roman[i], bowCosts[i], true, 0, 4, tier);
        }
        // Kept as a non-purchasable catalog option for the alternate light-melee artwork.
        yield return Weapon("weapon.dagger", "Sword", 55, false, 3, 1, 0, 1, true, CompanyWeaponArtCatalog.AlternateLightMelee);
        var labels = new[] { "Helmet", "Tunic", "Greaves", "Bracers" };
        var keys = new[] { "helmet", "torso", "legs", "arms" };
        var heavyPrices = new[] { new[] { 50, 100, 70, 60 }, new[] { 240, 460, 280, 280 }, new[] { 900, 1800, 1100, 1100 } };
        var lightPrices = new[] { new[] { 14, 24, 18, 12 }, new[] { 150, 240, 190, 130 }, new[] { 550, 950, 750, 500 } };
        // Retained only so existing saved evasion armor can still be resolved; new availability filters it out.
        var evasions = new[] { new[] { .03f, .04f, .06f, .03f }, new[] { .06f, .08f, .08f, .06f }, new[] { .08f, .10f, .14f, .08f } };
        for (int tier = 1; tier <= 3; tier++) for (int slot = 0; slot < 4; slot++)
        {
            string quality = tier == 1 ? "" : tier == 2 ? "Fine " : "Masterwork ";
            var stat = slot == 0 ? Stat.Agility : Stat.Strength;
            int bonus = slot == 1 ? 2 * tier + 2 : 2 * tier;
            // Tier-I helmet/tunic/bracers use their stable legacy IDs; greaves use a new non-evasion ID.
            if (tier > 1 || slot == 2)
                yield return Armor("armor." + keys[slot] + ".heavy." + tier, quality + labels[slot],
                    (CompanySlot)slot, heavyPrices[tier - 1][slot], stat, bonus, (slot == 1 ? 2 : 1) * tier, 0, tier);
            if (tier > 1 || slot != 2)
                yield return Armor("armor." + keys[slot] + ".light." + tier, quality + "Light " + labels[slot].ToLowerInvariant(),
                    (CompanySlot)slot, lightPrices[tier - 1][slot], stat, slot == 2 ? 1 : 0, 0, evasions[tier - 1][slot], tier);
        }
        foreach (var stat in WarbandStats.Active) for (int tier = 1; tier <= 3; tier++)
        {
            if (stat == Stat.Intelligence && tier == 1) continue;
            string quality = tier == 1 ? "" : tier == 2 ? "Fine " : "Masterwork ";
            yield return Armor("accessory." + WarbandStats.ShortName(stat).ToLowerInvariant() + "." + tier,
                quality + WarbandStats.Name(stat) + " charm", CompanySlot.Accessory, new[] { 30, 110, 400 }[tier - 1], stat, new[] { 1, 2, 4 }[tier - 1], tier: tier);
        }
    }
    static ItemRepository repository;
    internal static ItemRepository Repository { get { return repository ?? (repository = new ItemRepository()); } }
    static Definition Weapon(string id, string name, int cost, bool ranged, int damage, int range, int tier = 1, float accuracy = 1, bool retired = false, int graphic = -1)
    {
        if (ranged) range = 4;
        if (id != "weapon.dagger")
        {
            damage = ranged ? 3 + 2 * Math.Min(tier, 3) + Math.Max(0, tier - 3) :
                4 + 2 * Math.Min(tier, 4) + Math.Max(0, tier - 4);
            if (tier > 0) accuracy = 1;
        }
        if (graphic < 0) graphic = ranged ? CompanyWeaponArtCatalog.LightRanged : CompanyWeaponArtCatalog.LightMelee;
        var definition = new Definition { Id = id, Name = name, Cost = cost, Tier = tier, Retired = retired,
            Slot = ranged ? CompanySlot.Ranged : CompanySlot.Melee, Graphic = graphic };
        definition.Create = () => new Weapon(definition.Name, "Company weapon", cost, definition.Graphic, damage, range,
            id == "weapon.mace" ? 1.25f : accuracy);
        return definition;
    }
    static void AssignWeaponArtFamilies()
    {
        foreach (CompanySlot slot in new[] { CompanySlot.Melee, CompanySlot.Ranged })
        {
            // Range is fixed within each class, so damage times accuracy rating is a stable power proxy.
            var active = Catalog.Where(d => d.Slot == slot && !d.EnemyOnly && !d.Retired && d.Graphic >= 0)
                .OrderBy(d => WeaponPowerRank(d)).ThenBy(d => d.Tier).ThenBy(d => d.Cost)
                .ThenBy(d => d.Id, StringComparer.Ordinal).ToArray();
            // Integer division deliberately rounds the heavy-art share down.
            int heavyCount = active.Length / 2;
            var heavy = active.Skip(active.Length - heavyCount).ToArray();
            int lightGraphic = slot == CompanySlot.Melee ? CompanyWeaponArtCatalog.LightMelee : CompanyWeaponArtCatalog.LightRanged;
            int heavyGraphic = slot == CompanySlot.Melee ? CompanyWeaponArtCatalog.HeavyMelee : CompanyWeaponArtCatalog.HeavyRanged;

            foreach (var definition in Catalog.Where(d => d.Slot == slot && !d.EnemyOnly && d.Graphic >= 0))
            {
                if (definition.Id == "weapon.dagger") continue;
                var assignedWeapon = active.FirstOrDefault(d => d.Id == definition.Id) ?? active.FirstOrDefault(d => d.Tier == definition.Tier);
                definition.Graphic = assignedWeapon != null && heavy.Contains(assignedWeapon) ? heavyGraphic : lightGraphic;
            }
        }
    }
    static float WeaponPowerRank(Definition definition)
    {
        var weapon = definition.Create() as Weapon;
        return weapon == null ? 0 : weapon.Damage * weapon.AccuracyModifier;
    }
    internal static void BindCompanyItem(Item item)
    {
        if (item == null) return;
        var definition = Find(item.CompanyDefinitionId);
        if (definition == null) return;
        item.SetCompanyDisplayName(definition.Name);
        var weapon = item as Weapon;
        if (weapon != null)
        {
            if (definition.Graphic >= 0) weapon.SetCompanyGraphic(definition.Graphic);
            if (definition.Slot == CompanySlot.Ranged) weapon.SetCompanyRange(4);
            // Stable company weapon IDs retain ownership while adopting the current damage curve.
            if (!definition.EnemyOnly && (definition.Slot == CompanySlot.Melee || definition.Slot == CompanySlot.Ranged))
            {
                var current = definition.Create() as Weapon;
                if (current != null) weapon.SetCompanyDamage(current.Damage);
            }
        }
    }
    static Definition Armor(string id, string name, CompanySlot slot, int cost, Stat stat, int bonus, int armorClass = 0, float evasion = 0, int tier = 1)
    { return new Definition { Id = id, Name = name, Cost = cost, Tier = tier, Slot = slot, Protection = slot == CompanySlot.Accessory ? 0 : 1, ArmorClass = armorClass, HealthBonus = slot == CompanySlot.Accessory || armorClass <= 0 ? 0 : (slot == CompanySlot.Torso ? 4 : 2) * tier, Evasion = evasion,
        Create = () => new Accessory(name, bonus == 0 ? "Armor" : "+" + bonus + " " + WarbandStats.ShortName(stat), cost, (int)stat, bonus) }; }
    static Definition Book(string id, string name, SpellTypes spellType, int cost, CompanySpellCategory category, bool retired = false)
    {
        Spell spell;
        if (!SpellList.SpellDict.TryGetValue(spellType, out spell))
            throw new InvalidOperationException("The company spellbook references an unknown spell: " + spellType);
        int tier = spell.Tier;
        return new Definition { Id = id, Name = name, Slot = CompanySlot.Spell1, Cost = cost, Tier = Math.Max(1, tier),
            SpellPowerTier = tier, SpellCategory = category, Retired = retired || spell.IsRetired,
            Create = () => new SpellBook(name, "Company spell", cost, tier, spellType) };
    }
    internal static Definition Find(string id) { return Catalog.FirstOrDefault(d => d.Id == id); }
    // Keep old definitions resolvable for saved characters and inventories, but do not offer them to new campaigns.
    internal static bool IsRetiredEvasionArmor(Definition d)
    { return (int)d.Slot <= (int)CompanySlot.Arms && d.Evasion > 0; }
    internal static int RequiredReputation(int tier) { return 5 * Math.Max(0, tier - 1); }
    // Provisional unlock values: tiers I–IV at 0, 5, 10 and 15 company reputation.
    internal static int RequiredSpellReputation(int tier) { return new[] { 0, 5, 10, 15 }[Math.Max(1, Math.Min(4, tier)) - 1]; }
    internal static int UnlockedTier(int reputation) { return Math.Min(9, 1 + Math.Max(0, reputation) / 5); }
    internal static IEnumerable<Definition> Available(CompanyCampaign state)
    { return Catalog.Where(d => IsAvailable(d, state.Reputation) && !IsRetiredEvasionArmor(d)).OrderBy(d => d.Tier).ThenBy(d => d.Cost).ThenBy(d => d.Id, StringComparer.Ordinal); }
    static bool IsAvailable(Definition d, int reputation)
    {
        if (d.EnemyOnly || d.Retired) return false;
        if (d.Slot == CompanySlot.Spell1)
            return d.SpellPowerTier > 0 && reputation >= RequiredSpellReputation(d.SpellPowerTier);
        return reputation >= RequiredReputation(d.Tier);
    }
    internal static IEnumerable<Definition> Spellbooks(CompanyCampaign state, int maxPowerTier, bool ignoreReputation)
    {
        return Catalog.Where(d => d.Slot == CompanySlot.Spell1 && !d.Id.StartsWith("ability.", StringComparison.Ordinal) && !d.EnemyOnly && !d.Retired && d.SpellPowerTier > 0 &&
            d.SpellPowerTier <= maxPowerTier && (ignoreReputation || state.Reputation >= RequiredSpellReputation(d.SpellPowerTier)))
            .OrderBy(d => d.SpellPowerTier).ThenBy(d => d.Cost).ThenBy(d => d.Id, StringComparer.Ordinal);
    }
    internal static int SpellTierForLevel(int level)
    { return level >= 15 ? 4 : level >= 10 ? 3 : level >= 5 ? 2 : 1; }
    internal static IEnumerable<Definition> AvailableAtTown(CompanyCampaign state, CompanyTown town)
    {
        var stock = Available(state).Where(d => d.Slot != CompanySlot.Spell1).ToList();
        if (town == null) return stock;
        int paydayIndex = Math.Max(0, (state.NextPayday - 7) / 7);
        foreach (CompanySpellCategory category in Enum.GetValues(typeof(CompanySpellCategory)))
        {
            var choices = Spellbooks(state, 4, false).Where(d => d.SpellCategory == category).ToArray();
            if (choices.Length == 0) continue;
            var random = new System.Random(SpellStockSeed(state, town, paydayIndex, category));
            int highestUnlockedTier = choices.Max(d => d.SpellPowerTier);
            var highestTierChoices = choices.Where(d => d.SpellPowerTier == highestUnlockedTier).ToArray();
            Definition featured = highestTierChoices[random.Next(highestTierChoices.Length)];
            stock.Add(featured);
            if (choices.Length > 1 && random.Next(2) == 1)
            {
                var alternatives = choices.Where(d => d != featured).ToArray();
                stock.Add(alternatives[random.Next(alternatives.Length)]);
            }
        }
        return stock.OrderBy(d => d.Tier).ThenBy(d => d.Cost).ThenBy(d => d.Id, StringComparer.Ordinal);
    }
    static int SpellStockSeed(CompanyCampaign state, CompanyTown town, int paydayIndex, CompanySpellCategory category)
    {
        unchecked
        {
            int seed = state.Seed;
            string id = town.Id ?? "";
            for (int i = 0; i < id.Length; i++) seed = seed * 31 + id[i];
            seed = seed * 31 + town.Tile;
            seed = seed * 31 + paydayIndex;
            seed = seed * 31 + (int)category;
            return seed;
        }
    }
    internal static string SpellCategoryName(CompanySpellCategory category)
    { return new[] { "Damage", "Buff", "Debuff", "Other" }[(int)category]; }
    internal static int Value(Item item) { var d = item == null ? null : Find(item.CompanyDefinitionId); return d == null || d.EnemyOnly ? 0 : d.Cost; }
    internal static int GearPrice(Unit unit) { return checked(unit.Items.Where(item => item != null).Sum(Value)); }
    internal static Definition Generated(CompanyCampaign state, CompanySlot slot, int level)
    {
        int tier = slot == CompanySlot.Melee || slot == CompanySlot.Ranged ? Math.Min(9, Math.Max(1, (level + 1) / 2)) : level >= 10 ? 3 : level >= 5 ? 2 : 1;
        var choices = Catalog.Where(d => !d.EnemyOnly && !d.Retired && !IsRetiredEvasionArmor(d) && d.Slot == slot && d.Tier == tier).ToArray();
        return choices[state.Next(choices.Length)];
    }
    internal static string SlotName(CompanySlot slot)
    { return new[] { "Helmet", "Tunic", "Greaves", "Bracers", "Accessory", "Melee Weapon", "Ranged Weapon", "Spell 1", "Spell 2" }[(int)slot]; }
    internal static string Summary(Item item)
    {
        if (item == null) return "Empty";
        var weapon = item as Weapon;
        if (weapon != null) return "Dmg " + weapon.Damage + " | Range " + weapon.Range + " | Accuracy rating " + weapon.AccuracyModifier.ToString("0.##") + "x";
        var d = Find(item.CompanyDefinitionId);
        if (d != null && item is Accessory) return item.Description + (d.HealthBonus > 0 ? " | Max HP +" + d.HealthBonus : "") +
            (d.Evasion > 0 ? " | Evasion +" + (d.Evasion * 100).ToString("0") + "%" : "");
        var book = item as SpellBook;
        if (book != null)
        {
            Spell spell;
            if (SpellList.SpellDict.TryGetValue(book.ContainedSpell, out spell))
                return spell.Description + " | Mana " + spell.ManaCost + " | Range " + spell.Range.Min + "–" + spell.Range.Max;
        }
        return item.Description;
    }
    static IEnumerable<Definition> WornArmor(Unit unit)
    {
        if (unit.Items == null) yield break;
        for (int slot = 0; slot < 4; slot++)
        {
            if (unit.CompanyLoadout)
            {
                var item = slot < unit.Items.Length ? unit.Items[slot] : null;
                var d = item == null ? null : Find(item.CompanyDefinitionId);
                if (d != null && (int)d.Slot == slot) yield return d;
            }
            else if (Protection(unit, (CompanySlot)slot) > 0)
                yield return Catalog.First(d => (int)d.Slot == slot && !d.EnemyOnly);
        }
    }
    internal static int ArmorHealth(Unit unit) { return unit.CompanyLoadout ? WornArmor(unit).Sum(d => d.HealthBonus) : 0; }
    internal static int ArmorClass(Unit unit) { return (unit.CompanyLoadout ? 0 : WornArmor(unit).Sum(d => Math.Max(0, d.ArmorClass))) + WarbandStats.AnimalNaturalArmor(unit); }
    internal static float Evasion(Unit unit) { return Math.Min(1, WornArmor(unit).Sum(d => Math.Max(0, d.Evasion))); }
    internal static int Deflect(Unit unit, int damage)
    {
        int armor = ArmorClass(unit);
        return Math.Max(1, damage - (armor > 0 ? State.Rand.Next(armor + 1) : 0));
    }
    internal static double Deflect(Unit unit, double damage)
    {
        int armor = ArmorClass(unit);
        return Math.Max(1.0, damage - (armor > 0 ? State.Rand.Next(armor + 1) : 0));
    }
    internal static double ExpectedAfterArmor(double damage, int armor, int barrier = 0)
    {
        damage = Math.Max(1.0, damage); armor = Math.Max(0, armor); barrier = Math.Max(0, barrier);
        if (barrier == 0)
        {
            int useful = Math.Min(armor, (int)Math.Floor(damage - 1));
            return (damage * (useful + 1) - (double)useful * (useful + 1) / 2 + armor - useful) / (armor + 1.0);
        }
        int positive = Math.Min(armor + 1, Math.Max(0, (int)Math.Ceiling(damage - barrier)));
        return ((damage - barrier) * positive - (double)positive * (positive - 1) / 2) / (armor + 1.0);
    }
    // Exact average of max(1, damage - roll), without consuming combat RNG.
    internal static double ExpectedAfterArmor(int damage, int armor, int barrier = 0)
    {
        damage = Math.Max(1, damage); armor = Math.Max(0, armor); barrier = Math.Max(0, barrier);
        if (barrier == 0)
        {
            int useful = Math.Min(armor, damage - 1);
            return ((double)damage * (useful + 1) - (double)useful * (useful + 1) / 2 + armor - useful) / (armor + 1.0);
        }
        int positive = Math.Min(armor + 1, Math.Max(0, damage - barrier));
        return ((double)(damage - barrier) * positive - (double)positive * (positive - 1) / 2) / (armor + 1.0);
    }
    internal static Item Create(string id)
    {
        var d = Find(id); if (d == null) throw new InvalidOperationException("Unknown company gear definition.");
        Item item = d.Create(); item.CompanyDefinitionId = id; item.CompanyInstanceId = Guid.NewGuid().ToString("N"); return item;
    }
    internal static bool CanPlace(Item item, int slot)
    {
        if (slot < 0 || slot >= 9) return false;
        if (item == null) return true;
        var d = Find(item.CompanyDefinitionId);
        return d != null && ((int)d.Slot == slot || (d.Slot == CompanySlot.Spell1 && slot == (int)CompanySlot.Spell2));
    }
    internal static int Protection(Unit unit, CompanySlot slot)
    {
        if (unit.Items == null) return 0;
        if (unit.CompanyLoadout)
        {
            var item = (int)slot < unit.Items.Length ? unit.Items[(int)slot] : null;
            var d = item == null ? null : Find(item.CompanyDefinitionId);
            return d == null ? 0 : d.Protection;
        }
        // Pure Tactical retains the original two-item inventory; do not index it as nine slots.
        return unit.Items.Any(i => i != null && (slot == CompanySlot.Helmet ? i.Name == "Helmet" :
            slot == CompanySlot.Torso ? i.Name == "Body Armor" : slot == CompanySlot.Legs ? i.Name == "Shoes" :
            slot == CompanySlot.Arms && (i.Name == "Gauntlet" || i.Name == "Gloves"))) ? 1 : 0;
    }
    internal static int Power(Item item)
    { var d = item == null ? null : Find(item.CompanyDefinitionId); return d == null ? 0 : item is Weapon ? ((Weapon)item).Damage * (((Weapon)item).Range > 1 ? 2 : 1) : item is Accessory ? ((Accessory)item).StatBonus * 2 + d.Protection : 6; } // Provisional combat input for09, independent of price.
    internal static void Equip(CompanyCampaign state, CompanyCharacter who, Item item, int slot)
    {
        if (slot == (int)CompanySlot.Spell1 || slot == (int)CompanySlot.Spell2) throw new InvalidOperationException("Spells can only be replaced at a trainer.");
        if (state.InBattle || state.UpdatingDay || !state.Members.Any(m => m.CharacterId == who.Id)) throw new InvalidOperationException("Equipment can only change outside battle for current members.");
        if (!CanPlace(item, slot) || (item != null && !state.Inventory.Contains(item))) throw new InvalidOperationException("Invalid equipment selection.");
        if (item != null && state.Characters.Any(c => c.Unit.Items.Contains(item))) throw new InvalidOperationException("That item is already equipped.");
        var unit = who.Unit; Item previous = unit.Items[slot]; int hp = unit.Health, maximum = unit.MaxHealth;
        int uses = unit.ItemUses[slot], cooldown = unit.ItemCooldowns[slot];
        unit.SetItem(item, slot);
        int newHealth = hp + unit.MaxHealth - maximum;
        if (newHealth < 1)
        {
            unit.SetItem(previous, slot); unit.Health = hp; unit.ItemUses[slot] = uses; unit.ItemCooldowns[slot] = cooldown;
            throw new InvalidOperationException("Recover more health before removing this HP-granting item.");
        }
        unit.Health = Math.Min(unit.MaxHealth, newHealth);
        unit.UpdateSpells();
    }
    internal static void Buy(CompanyCampaign state, string id)
    {
        if (state.InBattle || state.Busy || !state.Towns.Any(t => t.Tile == state.Position)) throw new InvalidOperationException("Visit a town to shop.");
        var d = Find(id); var town = state.Towns.First(t => t.Tile == state.Position);
        if (d != null && d.Slot == CompanySlot.Spell1) throw new InvalidOperationException("Learn spells at the trainer.");
        if (d == null || !(d.Slot == CompanySlot.Spell1 ? AvailableAtTown(state, town) : Available(state)).Contains(d))
            throw new InvalidOperationException(d != null && d.Slot == CompanySlot.Spell1 ? "That spellbook is not in this town's current stock." : "That equipment is not available at the company's reputation.");
        if (state.Gold < d.Cost) throw new InvalidOperationException("Not enough gold.");
        Item item = Create(id); state.Inventory.Add(item); state.Gold -= d.Cost;
    }
    internal static void BuyAndEquip(CompanyCampaign state, string id, CompanyCharacter who)
    {
        var definition = Find(id);
        if (definition == null || (int)definition.Slot > (int)CompanySlot.Ranged || who == null)
            throw new InvalidOperationException("Choose equipment and a company member.");
        Buy(state, id);
        Item purchased = state.Inventory[state.Inventory.Count - 1];
        try { Equip(state, who, purchased, (int)definition.Slot); }
        catch
        {
            state.Inventory.Remove(purchased);
            state.Gold += definition.Cost;
            throw;
        }
    }
    internal static void Learn(CompanyCampaign state, string id, CompanyCharacter who, int slot)
    {
        if (state.InBattle || state.Busy || !state.Towns.Any(t => t.Tile == state.Position) || who == null || !state.Members.Any(m => m.CharacterId == who.Id))
            throw new InvalidOperationException("Visit a trainer with a company member.");
        if (slot != (int)CompanySlot.Spell1 && slot != (int)CompanySlot.Spell2) throw new InvalidOperationException("Choose a spell slot.");
        var d = Find(id); var town = state.Towns.First(t => t.Tile == state.Position);
        if (d == null || d.Slot != CompanySlot.Spell1 || !(id.StartsWith("ability.") || AvailableAtTown(state, town).Contains(d)))
            throw new InvalidOperationException("That ability is not available here.");
        if (state.Gold < d.Cost) throw new InvalidOperationException("Not enough gold.");
        Item previous = who.Unit.Items[slot]; Item learned = Create(id);
        who.Unit.SetItem(learned, slot); who.Unit.UpdateSpells();
        if (previous != null) state.Inventory.Remove(previous);
        state.Inventory.Add(learned); state.Gold -= d.Cost;
    }
    internal const int WeightTrainingCost = 200;
    internal static readonly string[] UniversalIds = { "weight-training", "giant-slayer", "escape-training" };
    internal static string UniversalName(string id) => id == "weight-training" ? "Weight Training" : id == "accelerated-training-4" ? "Accelerated Training (4)" : id == "accelerated-training-7" ? "Accelerated Training (7)" : id == "giant-slayer" ? "Giant Slayer" : id == "escape-training" ? "Escape Training" : "";
    internal static int UniversalCost(string id) => id == "weight-training" ? 200 : id == "accelerated-training-4" ? 300 : id == "accelerated-training-7" ? 700 : id == "giant-slayer" || id == "escape-training" ? 500 : 0;
    internal static int UniversalTrainingLevel(string id) => id == "accelerated-training-4" ? 4 : id == "accelerated-training-7" ? 7 : 0;
    internal static bool UniversalUnlocked(CompanyCampaign state, string id)
    {
        int level = UniversalTrainingLevel(id);
        return level == 0 || state.Members.Any(m => state.Characters.Any(c => c.Id == m.CharacterId && CompanyEconomy.EarnedWageLevel(c.Unit) >= level));
    }
    internal static void LearnUniversal(CompanyCampaign state, string id, CompanyCharacter who)
    {
        if (state.InBattle || state.Busy || !state.Towns.Any(t => t.Tile == state.Position) || who == null ||
            !state.Members.Any(m => m.CharacterId == who.Id) || !state.Characters.Contains(who)) throw new InvalidOperationException("Visit a trainer with a company member.");
        if (!UniversalIds.Contains(id) || !UniversalUnlocked(state, id)) throw new InvalidOperationException("That training is not available yet.");
        int level = UniversalTrainingLevel(id);
        if (who.Unit.HasUniversalSkill(id) || (level > 0 && CompanyEconomy.EarnedWageLevel(who.Unit) >= level)) throw new InvalidOperationException("This member cannot benefit from that training.");
        int cost = UniversalCost(id);
        if (state.Gold < cost) throw new InvalidOperationException("Not enough gold.");
        if (who.Unit.UniversalSkills == null) who.Unit.UniversalSkills = new List<string>();
        if (level > 0)
        {
            who.Unit.UniversalSkills.RemoveAll(skill => UniversalTrainingLevel(skill) > 0);
            who.Unit.SetExp(who.Unit.GetExperienceRequiredForLevel(level - 1));
        }
        else who.Unit.UniversalSkills.Add(id);
        state.Gold -= cost;
    }
    internal static void LearnWeightTraining(CompanyCampaign state, CompanyCharacter who)
    { LearnUniversal(state, "weight-training", who); }
    internal static void Sell(CompanyCampaign state, Item item)
    {
        if (state.InBattle || state.Busy || !state.Towns.Any(t => t.Tile == state.Position) || !state.Inventory.Contains(item) || state.Characters.Any(c => c.Unit.Items.Contains(item)))
            throw new InvalidOperationException("Only unequipped company items can be sold.");
        var d = Find(item.CompanyDefinitionId); if (d == null) throw new InvalidOperationException("Unknown gear.");
        state.Inventory.Remove(item); state.Gold += d.Cost / 2; state.TotalGoldEarned += d.Cost / 2;
        state.GoldFromItemSales = (int)Math.Min(int.MaxValue, (long)state.GoldFromItemSales + d.Cost / 2);
    }
}
