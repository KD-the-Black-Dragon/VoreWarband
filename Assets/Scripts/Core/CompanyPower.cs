// Added by this fork for the VoreWar mercenary-company conversion.
// 2026-12-22: Estimate contract payout strength at 85% health without injury penalties.
// 2026-12-19: Estimate percentage-based mana and magical defenses.
// 2026-12-19: Estimate hand-injury damage penalties as percentages.
// 2026-12-07: Reflect the revised baseline critical rate in power estimates.
// 2026-12-07: Increase the Mantis power estimate after repeated animal and squad comparisons.
// 2026-12-06: Account for the Mantis's combined pounce and double-melee threat.
// 2026-12-04: Improve campaign progression, leader AP, and contract estimates.
// 2026-12-01: Estimate percentage-based damage traits in formation power.
// 2026-12-01: Classify self-directed trainer abilities as combat abilities.
// 2026-11-30: Value slow melee mobility, natural armor and high-impact group spells.
// 2026-11-30: Include weapon abilities as situational options in formation budgets.
// 2026-11-29: Estimate improved animal natural-attack scaling.
// 2026-11-29: Reflect caster-level summons in company and enemy power estimates.
// 2026-11-28: Match the flatter weapon curve and two-grade graze probabilities.
// 2026-11-20: Account for combat specialties, mana capacity and the revised weapon and critical baselines.
// 2026-11-06: Score new summon, control, healing and area-vore spell options (spec 40C).
// Added by this fork for the VoreWar mercenary-company conversion.
// 2026-11-06: Score the actual frozen AP of existing characters (spec 40A).
// 2026-11-05: Remove the retired Flight capability estimate.
// 2026-11-05: Include rescued grazes and KeenEye in expected weapon capability (spec 38 phase A).
// 2026-11-04: Explainable healthy capability scoring, bounded health scaling and force estimates (spec 34 slice 3).
// 2026-11-04: Price existing weapon accuracy and equipment armor/evasion (spec 34 slice 4).
// See CHANGES.md and License.txt for GPL-3.0 terms; existing notices remain applicable.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

internal static class CompanyPower
{
    // Provisional point weights, not a promise of equal win rates. No RNG or live-state mutations.
    internal sealed class Report
    {
        internal readonly Dictionary<string,double> Parts=new Dictionary<string,double>();
        internal readonly List<string> Unpriced=new List<string>();
        internal double Total, Availability=1;
        internal double Strength, Agility, Intelligence, Voracity;
        internal string Describe(Unit unit)
        {
            var text=new StringBuilder("Healthy power: "+Total.ToString("0.00")+"\n");
            foreach(var p in Parts)text.AppendLine(p.Key+": "+p.Value.ToString("+0.00;-0.00;0.00"));
            text.AppendLine("Action availability multiplier: "+Availability.ToString("0.00"));
            text.AppendLine("Current-condition estimate: "+Current(unit,this).ToString("0.00")+" (diagnostic only)");
            if(Unpriced.Count>0)text.AppendLine("Not priced: "+string.Join(", ",Unpriced.ToArray()));
            return text.ToString();
        }
    }
    internal static Report Evaluate(Unit unit)
    {
        var report=new Report();var traits=unit.GetTraits;var boosts=new PermanentBoosts();
        foreach(var trait in traits)
        {
            var booster=TraitList.GetTrait(trait) as AbstractBooster;
            if(booster!=null)booster.Boost(boosts);
        }
        TieredTraits.Apply(boosts,traits);
        Func<TierEffect,double> tier=e=>boosts.TierValues[(int)e];
        Func<Stat,double> stat=s=>Math.Max(1,unit.GetStatBase(s)*boosts.Scale*boosts.StatMult*(s==Stat.Strength?Strongest(boosts.StrengthMult,boosts.EnduranceMult):
            s==Stat.Agility?Strongest(boosts.AgilityMult,boosts.DexterityMult):s==Stat.Intelligence?Strongest(boosts.MindMult,boosts.WillMult):Strongest(boosts.VoracityMult,boosts.StomachMult)));
        double str=stat(Stat.Strength),agi=stat(Stat.Agility),intel=stat(Stat.Intelligence),vor=stat(Stat.Voracity);
        report.Strength=str;report.Agility=agi;report.Intelligence=intel;report.Voracity=vor;
        report.Parts["Combat stats (healthy)"]=(str+agi+intel+vor)*.30;
        report.Parts["Normal maximum HP"]=unit.MaxHealth*.20;
        int baseAP = unit.HasTrait(Traits.VersatileLeader) ? 3 : unit.SpeciesSettings.GetBaseAP(unit.Race);
        report.Parts["Species AP access"]=(baseAP-2)*3;
        var melee=unit.GetBestMelee();var ranged=unit.GetBestRanged();
        double meleeStat=traits.Contains(Traits.BoundWeapon)?intel:str;
        double rangedStat=traits.Contains(Traits.BoundWeapon)?intel:agi;
        if(traits.Contains(Traits.SpellBlade)){meleeStat+=intel*.5;rangedStat+=intel*.5;}
        if(traits.Contains(Traits.Finesse)){meleeStat=.8*str+.3*agi;rangedStat=meleeStat;}
        double statScale=60;
        double m=((melee==null?2:melee.Damage)*(statScale+meleeStat)/statScale+(WarbandStats.IsAnimal(unit)?meleeStat/12:0))*(WarbandStats.IsAnimal(unit)?1:1.25)*WarbandStats.WeaponSpecialty(unit,false)*boosts.Outgoing.MeleeDamage;
        double r=ranged==null?0:(ranged.Damage*(statScale+rangedStat)/statScale+(WarbandStats.IsAnimal(unit)?rangedStat/12:0))*WarbandStats.WeaponSpecialty(unit,true)*boosts.Outgoing.RangedDamage;
        m=Math.Max(1,m+TieredTraits.DamageAdjustment(boosts.TierValues[(int)TierEffect.MeleeDamage],m));
        if(ranged!=null) r=Math.Max(1,r+TieredTraits.DamageAdjustment(boosts.TierValues[(int)TierEffect.RangedDamage],r));
        if(traits.Contains(Traits.Feral))m*=3;
        // A one-AP melee unit cannot close distance and attack in the same turn.
        if(baseAP == 1 && ranged == null) m *= .65;
        double meleeAim=Math.Max(.05,Math.Min(.95,WeaponAim(melee)+tier(TierEffect.MeleeAccuracy)-boosts.Outgoing.MeleeShift*.10));
        double rangedAim=Math.Max(.05,Math.Min(.95,WeaponAim(ranged)+tier(TierEffect.RangedAccuracy)-boosts.Outgoing.RangedShift*.10));
        double critical=Math.Max(0,Math.Min(1,.20+tier(TierEffect.CriticalChance)));
        double criticalDamage = Config.CritDamageMod * boosts.Outgoing.CritDamageMult;
        double grazeDamage = Config.GrazeDamageMod * boosts.Outgoing.GrazeDamageMult;
        bool keenEye = traits.Contains(Traits.KeenEye);
        m *= WeaponOutcomeFactor(meleeAim, critical, criticalDamage, grazeDamage, keenEye);
        r *= WeaponOutcomeFactor(rangedAim, critical, criticalDamage, grazeDamage, keenEye);
        if(ranged!=null)r+=Math.Min(8,ranged.Range)*.35;
        double weapons=Math.Max(m,r)+Math.Min(m,r)*.25;
        double baseMana=(WarbandStats.IsMage(unit)?4:2)*unit.GetStatBase(Stat.Intelligence)*boosts.ManaMultiplier;
        double maxMana=Math.Max(0,baseMana+TieredTraits.DamageAdjustment((float)tier(TierEffect.MaxMana),baseMana));
        var spells=(unit.UseableSpells??new List<Spell>()).Where(s=>!s.IsRetired && s.ManaCost<=maxMana).GroupBy(s=>s.SpellType).Select(g=>g.First()).ToArray();
        double spellAim=Math.Max(.05,Math.Min(.95,.65+tier(TierEffect.MagicAccuracy)-boosts.Outgoing.MagicShift*.10));
        var spellScores=spells.Where(s => !s.IsWeaponAbility && !s.IsSelfAbility).Select(s=>s.SpellType == SpellTypes.CinderField ? (8 + Math.Min(5, intel / 5)) * spellAim : s is DamageSpell?
            Math.Max(1,(3+intel*.12+Math.Min(4,s.Tier)*2)*WarbandStats.MagicSpecialty(unit)*boosts.Outgoing.MagicDamage+TieredTraits.DamageAdjustment(boosts.TierValues[(int)TierEffect.MagicDamage],(3+intel*.12+Math.Min(4,s.Tier)*2)*WarbandStats.MagicSpecialty(unit)*boosts.Outgoing.MagicDamage))*(s.Resistable?spellAim:1)+Math.Min(8,s.Range.Max)*.25+Math.Min(3,s.AreaOfEffect)*2:
            s.SpellType == SpellTypes.Summon ? WarbandStats.SummonPowerTarget(unit, intel) * .9 :
            s.SpellType == SpellTypes.MassValor || s.SpellType == SpellTypes.MassShield ? 12 + unit.Level * 1.2 :
            s.SpellType == SpellTypes.GateMaw ? 12 + Math.Min(5, intel / 5) :
            s.SpellType == SpellTypes.Trance ? 8 + Math.Min(4, intel / 8) :
            s.SpellType == SpellTypes.Mending ? 6 + Math.Min(3, intel / 10) :
            3+Math.Min(4,s.Tier)+Math.Min(3,s.AreaOfEffect)).OrderByDescending(x=>x).ToArray();
        double magic=spellScores.Length==0?0:spellScores[0]*.8+spellScores.Skip(1).Take(3).Sum()*.20;
        // Most attacks spend all remaining AP: alternatives add flexibility, not another full attack.
        report.Parts["Weapon options"]=weapons>=magic?weapons:weapons*.25;
        report.Parts["Spell options"]=magic>weapons?magic:magic*.25;
        // A group buff improves several allies, not just the caster's next action.
        report.Parts["Group support"]=spells.Any(s => s.SpellType == SpellTypes.MassValor || s.SpellType == SpellTypes.MassShield)
            ? 12 + unit.Level * .8 : 0;
        report.Parts["Mana endurance"]=spells.Length==0?0:Math.Min(120,maxMana)*.025;
        report.Parts["Weapon abilities"] = spells.Any(s => s.IsWeaponAbility || s.IsSelfAbility) ? 2.5 : 0;
        report.Parts["Damage defenses"]=(1-boosts.Incoming.MeleeDamage)*5+(1-boosts.Incoming.RangedDamage)*3+(1-boosts.Incoming.MagicDamage)*3-
            TieredTraits.DamageAdjustment(boosts.TierValues[(int)TierEffect.PhysicalDamageReceived],10+unit.Level*2)*1.25-TieredTraits.DamageAdjustment((float)tier(TierEffect.MagicDamageReceived),10+unit.Level*2)*.9;
        report.Parts["Evasion"]=-tier(TierEffect.AttackAccuracyReceived)*20+boosts.Incoming.MeleeShift*2+boosts.Incoming.RangedShift*2+boosts.Incoming.MagicShift*2;
        report.Parts["Injury protection"]=Enumerable.Range(0,4).Sum(i=>CompanyEquipment.Protection(unit,(CompanySlot)i))*.75;
        report.Parts["Armor / evasion"]=CompanyEquipment.ArmorClass(unit)*.8+CompanyEquipment.Evasion(unit)*20;
        report.Parts["Vore capability"]=!unit.Predator?0:vor*.05+tier(TierEffect.VoreAccuracy)*12+
            Log(boosts.Outgoing.VoreOddsMult)*3+Log(boosts.CapacityMult)*2+Log(boosts.Outgoing.DigestionRate)*2-Log(boosts.Outgoing.ChanceToEscape)*2;
        report.Parts["Vore survival"]=-tier(TierEffect.VoreAccuracyReceived)*12-Log(boosts.Incoming.VoreOddsMult)*3-
            Log(boosts.Incoming.DigestionRate)*2+Log(boosts.Incoming.ChanceToEscape)*2;
        report.Parts["Recovery in combat"]=boosts.HealthRegen*.6+boosts.ManaRegen*.3;
        double abilities=0;
        foreach(var trait in traits)
        {
            double value;
            if(Special.TryGetValue(trait,out value))abilities+=value;
            else if(TieredTraits.Find(trait)==null && !(TraitList.GetTrait(trait) is AbstractBooster) && !Included.Contains(trait))report.Unpriced.Add(TraitsMethods.DisplayName(trait));
        }
        report.Parts["Special / situational abilities"]=abilities;
        if (unit.Race == Race.Mantis) report.Parts["Mantis pounce and double attack synergy"] = 15 + 2 * unit.Level;
        if(traits.Contains(Traits.Juggernaut))report.Availability*=.70; // Half the turns; defenses remain present.
        report.Total=Math.Round(Math.Max(1,report.Parts.Values.Sum()*report.Availability),2);
        return report;
    }
    static double Strongest(double a,double b)=>Math.Abs(a-1)>=Math.Abs(b-1)?a:b;
    static double WeaponAim(Weapon weapon)
    { double rating=Math.Max(1,weapon==null?1:weapon.AccuracyModifier);return .65*rating/(.35+.65*rating); }
    static double Log(double value)=>Math.Log(Math.Max(.1,value),2);
    // Reference-target estimate. Native combat resolves target-specific floors and statuses.
    internal static double WeaponOutcomeFactor(double accuracy, double criticalChance, double criticalDamage, double grazeDamage, bool keenEye)
    {
        accuracy = Math.Max(0, Math.Min(1, accuracy));
        criticalChance = Math.Max(0, Math.Min(1, criticalChance));
        double factor = accuracy * (1 + criticalChance * (criticalDamage - 1));
        double initialMiss = 1 - accuracy;
        factor += initialMiss * (keenEye ? 1 : accuracy) * grazeDamage;
        if (!keenEye) factor += initialMiss * initialMiss * accuracy * grazeDamage * .5;
        return factor;
    }
    internal static double Healthy(Unit unit)=>Evaluate(unit).Total;
    internal static double Current(Unit unit,Report healthy)
    {
        if(unit.Downed || unit.Digested)return 0;
        double condition=Math.Min(1,(unit.GetStat(Stat.Strength)+unit.GetStat(Stat.Agility)+unit.GetStat(Stat.Intelligence)+unit.GetStat(Stat.Voracity))/
            Math.Max(1,healthy.Strength+healthy.Agility+healthy.Intelligence+healthy.Voracity));
        double hp=Math.Max(0,Math.Min(1,unit.LastingHealth/(double)Math.Max(1,unit.MaxHealth)));
        int baseAP = unit.HasTrait(Traits.VersatileLeader) ? 3 : unit.SpeciesSettings.GetBaseAP(unit.Race);
        double readiness=Math.Max(.1,1-CompanyInjuries.AccuracyPenalty(unit))*Math.Max(.1,1-CompanyInjuries.DamagePenaltyFraction(unit))*
            Math.Max(1,baseAP-CompanyInjuries.MovementPenalty(unit))/(double)baseAP;
        return Math.Round(healthy.Total*condition*Math.Sqrt(hp)*readiness,2);
    }
    // Price contracts at representative health without temporary or old injury penalties.
    internal static double Payout(Unit unit, Report healthy)
    {
        if(unit.Downed || unit.Digested)return 0;
        return Math.Round(healthy.Total*Math.Sqrt(.85),2);
    }
    internal static double FormationMultiplier(int count)=>1+Math.Min(.20,Math.Max(0,count-3)*.04);
    internal static double Force(IEnumerable<Unit> force)
    { var units=force.ToArray();return Math.Round(units.Sum(Healthy)*FormationMultiplier(units.Length),2); }
    internal static double HealthMultiplier(IEnumerable<Unit> company)
    {
        var units=company.ToArray();double maximum=units.Sum(u=>(double)Math.Max(1,u.MaxHealth));
        double hp=units.Sum(u=>(double)Math.Max(0,Math.Min(u.MaxHealth,u.LastingHealth)));
        double missing=maximum==0?0:1-hp/maximum;
        return 1-.5*Math.Min(.40,Math.Max(0,missing));
    }
    internal static double RecruitCeiling(int reputation)=>60+Math.Max(0,reputation)*.5;
    static readonly HashSet<Traits> Included=new HashSet<Traits>{Traits.NaturalCaster,Traits.KeenEye}; // Available spells and weapon outcomes already priced.
    static readonly Dictionary<Traits,double> Special=new Dictionary<Traits,double>
    {
        {Traits.Maul,3},{Traits.DoubleAttack,3},{Traits.FastCaster,3},{Traits.Pounce,4},{Traits.SlowReflexes,-3},
        {Traits.Frenzy,2},{Traits.ThrillSeeker,2},{Traits.Berserk,3},{Traits.Tenacious,3},
        {Traits.PackStrength,2},{Traits.PackDexterity,2},{Traits.PackMind,2},{Traits.PackVoracity,2},{Traits.PackTactics,5},
        {Traits.Paralyzer,3},{Traits.Stinger,2},{Traits.BoggingSlime,2},{Traits.Vampirism,2},{Traits.Biter,2},{Traits.VenomousBite,1},
        {Traits.Dazzle,3},{Traits.DefensiveStance,2},{Traits.FocusedDodge,2},{Traits.Intimidating,2},
        {Traits.MagicSynthesis,3},{Traits.ArcaneMagistrate,3},{Traits.ManaBurn,3},{Traits.ManaBarrier,3},{Traits.Petrifier,4},
        {Traits.SweepingStrikes,3},{Traits.ForcefulBlow,2},{Traits.DexterousDefense,3},{Traits.AllOutFirstStrike,2},
        {Traits.DyingStrike,2},{Traits.EvasiveBattler,1},{Traits.Cowardly,-4},{Traits.Timid,-2}
    };
}
