// Modified for the VoreWar mercenary-company conversion.
// 2026-12-05: Revise campaign balance, recovery and player feedback from playtesting.
// See CHANGES.md for the fork's change record and License.txt for GPL-3.0 terms.
// Modified for the VoreWar mercenary-company conversion.
// 2026-12-02: Increase basic buff and damage spell mana costs.
// 2026-12-01: Define warrior and archer trainer abilities.
// 2026-11-30: Price ultimate spells in mana and match animal summon power to caster aptitude.
// 2026-11-30: Count weapon-ability use in editor-only balance studies.
// 2026-11-30: Add weapon-based abilities using mana and three-turn cooldowns.
// 2026-11-30: Gate repeat Glue Bomb casts by a six-turn cooldown.
// 2026-11-29: Use role-based animal level choices and animal ability scaling.
// 2026-11-29: Level summoned units to match their caster.
// 2026-11-29: Add caster-centered mass buffs and ranged-weapon deflection.
// 2026-11-29: Prohibit casting spells while an enemy is adjacent.
// 2026-11-28: Limit Ice Blast terrain to four turns.
// 2026-11-28: Increase INT scaling of direct magical bolts.
// 2026-11-23: Apply shared summon limits and top-tier summon mana cost.
// 2026-11-20: Cap spell targeting range at five tiles.
// 2026-11-11: Preserve explicit name-kind metadata when creating a named doppelganger.
// 2026-11-09: Retire redundant spells and standardize active spell damage types (spell review).
// 2026-11-06: Clarify battle-only mending recovery for the spellbook catalog (spec 40C).
// Modified for the VoreWar mercenary-company conversion.
// 2026-10-30: Generic creature summoning requires an approved enabled animal; no fallback (spec 03A1).
// 2026-10-30: Preflight clone and mapped summon destinations before spending cast resources (spec 03A2).
// 2026-10-30: 04B2: Replace callback prose with neutral action and status notices.
// 2026-10-31: Retire Resurrection execution and reject retired spells before casting effects (spec 05A3B6).
// 2026-10-31: Retire Reanimate execution and include it in spell availability/casting retirement (spec 05A3B10).
// 2026-10-31: Retire Bind/Resummon callbacks and spell availability (spec 05A3B11).
// 2026-10-31: Retire Capture Net, Charm, Hypnotic Gas and Whispers casting callbacks/availability (spec 05A3B14).
// 2026-11-01: Reject commands by downed casters and intentional hostile targeting while preserving collateral spells (spec 10).
// See CHANGES.md for the fork change record and License.txt for GPL-3.0 terms.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using UnityEngine.Experimental.UIElements;

public struct Range
{
    internal int Min;
    internal int Max;

    public Range(int min, int max)
    {
        Min = min;
        Max = max;
    }
    public Range(int max)
    {
        Min = 0;
        Max = max;
    }
}

public enum AbilityTargets
{
    Enemy,
    Ally,
    Self,
    SurrenderedAlly,
    Tile,
}

public enum AreaOfEffectType
{
    /// <summary> Full(default) - used for non AOE and full box AOE spells</summary>
    Full,
    /// <summary> FixedPattern - Used for patterns that don't move</summary>
    FixedPattern,
    /// <summary> RotatablePattern - Used for patterns that rotate in relation to target and unit position</summary>
    RotatablePattern,
}

static class SpellList
{
    internal static int SummonExperience(Unit caster)
    {
        double accumulated = CompanyProgression.Threshold(caster.Level - 1, 1) + Math.Max(0, caster.Experience);
        return (int)(Math.Min(int.MaxValue - 1024L, accumulated) / 2);
    }

    static void LevelSummon(Unit summon, Unit caster)
    {
        while (summon.Level < caster.Level)
        {
            if (WarbandStats.IsAnimal(summon)) WarbandStats.LevelAnimal(summon);
            else
            {
                var choices = summon.GetLevelUpPossibilities(summon.Predator);
                int first = State.Rand.Next(choices.Length);
                int second = (first + 1 + State.Rand.Next(choices.Length - 1)) % choices.Length;
                summon.LevelUp(summon.GetStatBase(choices[first]) >= summon.GetStatBase(choices[second]) ? choices[first] : choices[second]);
            }
        }
        summon.Health = summon.MaxHealth;
        summon.RestoreManaPct(1f);
    }

    // Reject animals already much stronger than the caster's target at level 1,
    // then level the selected animal toward that target. A weaker caster gets
    // the weakest available animal if every species exceeds the target.
    internal static Unit CreatePowerMatchedAnimal(Unit caster, Race[] available)
    {
        if (available == null || available.Length == 0) return null;
        double target = WarbandStats.SummonPowerTarget(caster);
        var candidates = available.Distinct().ToList();
        Unit chosen = null, weakest = null;
        double initialPower = 0, weakestPower = double.MaxValue;
        while (candidates.Count > 0)
        {
            int index = State.Rand.Next(candidates.Count);
            Race race = candidates[index]; candidates.RemoveAt(index);
            var candidate = new Unit(caster.Side, race, 0, true, UnitType.Summon);
            double power = CompanyPower.Healthy(candidate);
            if (power < weakestPower) { weakest = candidate; weakestPower = power; }
            if (power <= target * 1.1) { chosen = candidate; initialPower = power; break; }
        }
        if (chosen == null) { chosen = weakest; initialPower = weakestPower; }
        int maxLevel = Math.Max(1, caster.Level + 5);
        int wantedLevel = Math.Max(1, Math.Min(maxLevel, 1 + (int)Math.Round((target - initialPower) / 8.0)));
        while (chosen.Level < wantedLevel) WarbandStats.LevelAnimal(chosen);
        chosen.Health = chosen.MaxHealth; chosen.RestoreManaPct(1f);
        return chosen;
    }

    static internal readonly DamageSpell Fireball;
    static internal readonly DamageSpell PowerBolt;
    static internal readonly DamageSpell Icicle;
    static internal readonly DamageSpell LightningBolt;
    static internal readonly DamageSpell ArcBolt;
    static internal readonly DamageSpell JoltCrash;
    static internal readonly StatusSpell Meditate;
    static internal readonly StatusSpell Shield;
    static internal readonly StatusSpell Deflect;
    static internal readonly Spell MassValor, MassShield, MassDeflect;
    static internal readonly DamageSpell CinderField;
    static internal readonly StatusSpell Mending;
    static internal readonly StatusSpell Speed;
    static internal readonly StatusSpell Valor;
    static internal readonly StatusSpell Predation;
    static internal readonly StatusSpell Charm;

    static internal readonly DamageSpell IceBlast;
    static internal readonly DamageSpell Pyre;
    static internal readonly DamageSpell CrossShock;
    static internal readonly DamageSpell ExplosiveHug;
    static internal readonly DamageSpell Explode;
    static internal readonly DamageSpell DiamondStorm;
    static internal readonly DamageSpell Flamberge;
    static internal readonly DamageSpell ForkLightning;
    //static internal readonly Spell Warp;
    //static internal readonly DamageSpell MagicWall;
    static internal readonly StatusSpell Poison;
    static internal readonly DamageSpell ForcePulse;
    static internal readonly StatusSpell Bloodrite;
    static internal readonly StatusSpell Trance;
    static internal readonly DamageSpell FlameWave;
    static internal readonly DamageSpell FireBomb;
    static internal readonly StatusSpell Bolas;
    static internal readonly Spell CaptureNet;
    static internal readonly Spell SummonDoppelganger;
    static internal readonly Spell SummonSpawn;
    static internal readonly DamageSpell PreysHex;

    //Quicksand
    static internal readonly StatusSpell PreysCurse;
    static internal readonly StatusSpell Enlarge;
    static internal readonly Spell Maw;
    static internal readonly Spell Summon;

    static internal readonly StatusSpell Diminishment;
    //Raze
    static internal readonly Spell GateMaw;
    static internal readonly Spell Reanimate;
    static internal readonly Spell Resurrection;

    static internal readonly Spell AmplifyMagic;
    static internal readonly Spell Evocation;
    static internal readonly DamageSpell ManaFlux;
    static internal readonly DamageSpell UnstableMana;
    static internal readonly DamageSpell ManaExpolsion;

    static internal readonly DamageSpell Conduit;

    static internal readonly StatusSpell AlraunePuff;
    static internal readonly StatusSpell Web;
    static internal readonly StatusSpell GlueBomb;
    static internal readonly StatusSpell Petrify;
    static internal readonly StatusSpell HypnoGas;
    static internal readonly StatusSpell Whispers;
    static internal readonly Spell ForceFeed;
    static internal readonly Spell AssumeForm;
    static internal readonly Spell RevertForm;
    static internal readonly Spell Bind;
    static internal readonly Spell DimensionShift;

    static internal readonly DamageSpell ViperPoisonDamage;
    static internal readonly StatusSpell ViperPoisonStatus;
    static internal readonly StatusSpell ViralInfection;
    static internal readonly StatusSpell DivinitysEmbrace;
    static internal readonly DamageSpell DivineNova;

    static internal Dictionary<SpellTypes, Spell> SpellDict;

    // A mass buff is centered on its caster, with no hostile targets or repeated casts.
    static Spell CreateMassBuff(string name, string id, SpellTypes kind, StatusEffectType status, float strength)
    {
        var spell = new Spell { Name = name, Id = id, SpellType = kind, Tier = 3,
            Description = "Applies " + name.Substring(5) + " to allies within 3 tiles, including the caster.",
            AcceptibleTargets = new List<AbilityTargets> { AbilityTargets.Self }, Range = new Range(0),
            AreaOfEffect = 3, Resistable = false };
        spell.OnExecute = (caster, target) =>
        {
            if (!caster.CastSpell(spell, caster)) return;
            int duration = 2 + caster.Unit.GetStat(Stat.Intelligence) / 10;
            foreach (var ally in TacticalUtilities.Units.Where(u => u != null && u.Unit != null && u.Targetable &&
                !u.Unit.IsDead && !u.Fled && !TacticalUtilities.TreatAsHostile(caster, u) &&
                u.Position.GetNumberOfMovesDistance(caster.Position) <= 3))
            {
                ally.Unit.ApplyStatusEffect(status, strength, duration, caster.Unit);
                TacticalGraphicalEffects.CreateGenericMagic(caster.Position, ally.Position, ally, TacticalGraphicalEffects.SpellEffectIcon.Buff);
            }
        };
        return spell;
    }

    static SpellList()
    {
        SpellDict = new Dictionary<SpellTypes, Spell>();
        Fireball = new DamageSpell()
        {
            Name = "Fireball",
            Id = "fireball",
            SpellType = SpellTypes.Fireball,
            Description = "Deals damage in an area",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Enemy, AbilityTargets.Tile },
            Range = new Range(5),
            AreaOfEffect = 1,
            Tier = 1,
            Resistable = true,
            DamageType = DamageTypes.Generic,
            Damage = (a, t) => 5 + WarbandStats.AbilityStat(a.Unit) / 10,
            OnExecute = (a, t) =>
            {
                a.CastOffensiveSpell(Fireball, t);
                TacticalGraphicalEffects.CreateFireBall(a.Position, t.Position, t);
            },
            OnExecuteTile = (a, l) =>
            {
                a.CastOffensiveSpell(Fireball, null, l);
                TacticalGraphicalEffects.CreateFireBall(a.Position, l, null);
            },
        };
        SpellDict[SpellTypes.Fireball] = Fireball;

        PowerBolt = new DamageSpell()
        {
            Name = "Power Bolt",
            Id = "power-bolt",
            SpellType = SpellTypes.PowerBolt,
            Description = "Deals damage to a single target, not resistable",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Enemy },
            Range = new Range(5),
            AreaOfEffect = 0,
            Tier = 1,
            Resistable = false,
            Damage = (a, t) => 1 + a.Unit.GetStat(Stat.Mind) / 5 + a.Unit.GetStat(Stat.Intelligence) / 6,
            OnExecute = (a, t) =>
            {
                a.CastOffensiveSpell(PowerBolt, t);
                TacticalGraphicalEffects.CreateGenericMagic(a.Position, t.Position, t);
            },
        };
        SpellDict[SpellTypes.PowerBolt] = PowerBolt;

        Icicle = new DamageSpell()
        {
            Name = "Icicle",
            Id = "icicle",
            SpellType = SpellTypes.Icicle,
            Description = "Deals ice damage to a single target, 1 in 3 chance to freeze target. Frozen units cannot take any actions or dodge, but take reduced damage and are slightly harder to eat.",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Enemy },
            Range = new Range(5),
            AreaOfEffect = 0,
            Tier = 1,
            Resistable = true,
            DamageType = DamageTypes.Ice,
            Damage = (a, t) => 5 + a.Unit.GetStat(Stat.Mind) / 10,
            OnExecute = (a, t) =>
            {
                int curr = t.Unit.Health;
                a.CastOffensiveSpell(Icicle, t);
                TacticalGraphicalEffects.CreateIcicle(a.Position, t.Position, t);
                State.GameManager.SoundManager.PlaySpellCast(PowerBolt, a);
                bool didSpellHit = curr != t.Unit.Health;
                if (didSpellHit && State.Rand.Next(3) == 0)
                {
                    State.GameManager.TacticalMode.Log.RegisterMiscellaneous($"{t.Unit.Name} was frozen.");
                    t.Unit.ApplyStatusEffect(StatusEffectType.Frozen, 1f, 2);
                }
            },
        };
        SpellDict[SpellTypes.Icicle] = Icicle;

        LightningBolt = new DamageSpell()
        {
            Name = "Lightning Bolt",
            Id = "lightning-bolt",
            SpellType = SpellTypes.LightningBolt,
            Description = "Deals electric damage to a single target.",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Enemy },
            Range = new Range(5),
            AreaOfEffect = 0,
            Tier = 1,
            Resistable = true,
            DamageType = DamageTypes.Generic,
            Damage = (a, t) => 5 + a.Unit.GetStat(Stat.Mind) / 10 + a.Unit.GetStat(Stat.Intelligence) / 6,
            OnExecute = (a, t) =>
            {
                a.CastOffensiveSpell(LightningBolt, t);
                TacticalGraphicalEffects.CreateGenericMagic(a.Position, t.Position, t);
            },
        };
        SpellDict[SpellTypes.LightningBolt] = LightningBolt;

        ArcBolt = new DamageSpell()
        {
            Name = "Arc Bolt",
            Id = "arc-bolt",
            SpellType = SpellTypes.ArcBolt,
            Description = "Deals high electric damage to a single target",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Enemy },
            Range = new Range(5),
            AreaOfEffect = 0,
            Tier = 2,
            Resistable = true,
            DamageType = DamageTypes.Generic,
            Damage = (a, t) => 15 + a.Unit.GetStat(Stat.Mind) / 5,
            OnExecute = (a, t) =>
            {
                a.CastOffensiveSpell(ArcBolt, t);
                State.GameManager.SoundManager.PlaySpellCast(LightningBolt, a);
                TacticalGraphicalEffects.CreateGenericMagic(a.Position, t.Position, t);
            },
        };
        SpellDict[SpellTypes.ArcBolt] = ArcBolt;

        JoltCrash = new DamageSpell()
        {
            Name = "Jolt Crash",
            Id = "joltcrash",
            SpellType = SpellTypes.JoltCrash,
            Description = "Deals damage to a single target and knocks them back.",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Enemy },
            Range = new Range(1),
            AreaOfEffect = 0,
            Tier = 1,
            Resistable = true,
            ResistanceMult = .90f,
            DamageType = DamageTypes.Generic,
            Damage = (a, t) => 6 + a.Unit.GetStat(Stat.Mind) / 10,
            OnExecute = (a, t) =>
            {
                float crashDamage = 1.2f;
                int curr = t.Unit.Health;
                a.CastOffensiveSpell(JoltCrash, t);
                bool didSpellHit = curr != t.Unit.Health;
                if (didSpellHit)
                {
                    TacticalUtilities.CheckKnockBack(a, t, ref crashDamage);
                    TacticalUtilities.KnockBack(a, t);
                    State.GameManager.SoundManager.PlaySpellCast(LightningBolt, a);
                }
                else
                {State.GameManager.SoundManager.PlaySwing(a);}
            },
        };
        SpellDict[SpellTypes.JoltCrash] = JoltCrash;

        Meditate = new StatusSpell()
        {
            Name = "Meditate",
            Id = "meditate",
            SpellType = SpellTypes.Meditate,
            Description = "Unit recovers 10 Mana and gains a stack of focus",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Self },
            Range = new Range(1),
            Tier = -1,
            Resistable = false,
            OnExecute = (a, t) =>
            {
                a.CastSpell(Meditate, t);
                t.Unit.RestoreMana(10);
                t.Unit.AddFocus(1);
                TacticalGraphicalEffects.CreateGenericMagic(a.Position, t.Position, t, TacticalGraphicalEffects.SpellEffectIcon.Managen);
            },
        };
        SpellDict[SpellTypes.Meditate] = Meditate;

        Shield = new StatusSpell()
        {
            Name = "Shield",
            Id = "shield",
            SpellType = SpellTypes.Shield,
            Description = "Causes target to take reduced damage",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Ally },
            Range = new Range(5),
            Duration = (a, t) => 2 + a.Unit.GetStat(Stat.Mind) / 10,
            Effect = (a, t) => .25f,
            Type = StatusEffectType.Shielded,
            Tier = 1,
            Resistable = false,
            OnExecute = (a, t) =>
            {
                a.CastStatusSpell(Shield, t);
                TacticalGraphicalEffects.CreateGenericMagic(a.Position, t.Position, t, TacticalGraphicalEffects.SpellEffectIcon.Buff);
            },
        };
        SpellDict[SpellTypes.Shield] = Shield;

        Deflect = new StatusSpell
        {
            Name = "Deflect", Id = "deflect", SpellType = SpellTypes.Deflect,
            Description = "Reduces incoming ranged weapon damage by 35%.",
            AcceptibleTargets = new List<AbilityTargets> { AbilityTargets.Ally }, Range = new Range(5),
            Duration = (a, t) => 2 + a.Unit.GetStat(Stat.Intelligence) / 10,
            Effect = (a, t) => .35f, Type = StatusEffectType.Deflect, Tier = 2, Resistable = false,
            OnExecute = (a, t) => { a.CastStatusSpell(Deflect, t); TacticalGraphicalEffects.CreateGenericMagic(a.Position, t.Position, t, TacticalGraphicalEffects.SpellEffectIcon.Buff); }
        };
        SpellDict[SpellTypes.Deflect] = Deflect;
        MassValor = CreateMassBuff("Mass Valor", "mass-valor", SpellTypes.MassValor, StatusEffectType.Valor, .25f);
        MassShield = CreateMassBuff("Mass Shield", "mass-shield", SpellTypes.MassShield, StatusEffectType.Shielded, .25f);
        MassDeflect = CreateMassBuff("Mass Deflect", "mass-deflect", SpellTypes.MassDeflect, StatusEffectType.Deflect, .35f);
        SpellDict[SpellTypes.MassValor] = MassValor;
        SpellDict[SpellTypes.MassShield] = MassShield;
        SpellDict[SpellTypes.MassDeflect] = MassDeflect;

        Mending = new StatusSpell()
        {
            Name = "Mending",
            Id = "mending",
            SpellType = SpellTypes.Mending,
            Description = "Grants temporary health over time during battle",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Ally },
            Range = new Range(4),
            Duration = (a, t) => 1 + a.Unit.GetStat(Stat.Mind) / 10,
            Effect = (a, t) => Math.Max(1, a.Unit.GetStat(Stat.Mind) / 2),
            Type = StatusEffectType.Mending,
            Tier = 1,
            Resistable = false,
            OnExecute = (a, t) =>
            {
                a.CastStatusSpell(Mending, t);
                TacticalGraphicalEffects.CreateGenericMagic(a.Position, t.Position, t, TacticalGraphicalEffects.SpellEffectIcon.Heal);
            },
        };
        SpellDict[SpellTypes.Mending] = Mending;

        Speed = new StatusSpell()
        {
            Name = "Speed",
            Id = "speed",
            SpellType = SpellTypes.Speed,
            Description = "Makes target faster",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Ally },
            Range = new Range(4),
            Duration = (a, t) => 3 + a.Unit.GetStat(Stat.Mind) / 10,
            Effect = (a, t) => .3f + a.Unit.GetStat(Stat.Mind) / 1000,
            Type = StatusEffectType.Fast,
            Tier = 1,
            Resistable = false,
            OnExecute = (a, t) =>
            {
                a.CastStatusSpell(Speed, t);
                TacticalGraphicalEffects.CreateGenericMagic(a.Position, t.Position, t, TacticalGraphicalEffects.SpellEffectIcon.Buff);
            },
        };
        SpellDict[SpellTypes.Speed] = Speed;

        Valor = new StatusSpell()
        {
            Name = "Valor",
            Id = "valor",
            SpellType = SpellTypes.Valor,
            Description = "Target does more damage",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Ally },
            Range = new Range(5),
            Duration = (a, t) => 2 + a.Unit.GetStat(Stat.Mind) / 10,
            Effect = (a, t) => .25f,
            Type = StatusEffectType.Valor,
            Tier = 1,
            Resistable = false,
            OnExecute = (a, t) =>
            {
                a.CastStatusSpell(Valor, t);
                TacticalGraphicalEffects.CreateGenericMagic(a.Position, t.Position, t, TacticalGraphicalEffects.SpellEffectIcon.Buff);
            },
        };
        SpellDict[SpellTypes.Valor] = Valor;

        Predation = new StatusSpell()
        {
            Name = "Predation",
            Id = "predation",
            SpellType = SpellTypes.Predation,
            Description = "Target is better at vore",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Ally },
            Range = new Range(5),
            Duration = (a, t) => 2 + a.Unit.GetStat(Stat.Mind) / 10,
            Effect = (a, t) => a.Unit.GetStat(Stat.Mind) / 4,
            Type = StatusEffectType.Predation,
            Tier = 1,
            Resistable = false,
            OnExecute = (a, t) =>
            {
                a.CastStatusSpell(Predation, t);
                TacticalGraphicalEffects.CreateGenericMagic(a.Position, t.Position, t, TacticalGraphicalEffects.SpellEffectIcon.Buff);
            },
        };
        SpellDict[SpellTypes.Predation] = Predation;

        IceBlast = new DamageSpell()
        {
            Name = "Ice Blast",
            Id = "ice-blast",
            SpellType = SpellTypes.IceBlast,
            Description = "Deals damage in an area and lays down ice.",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Enemy, AbilityTargets.Tile },
            Range = new Range(5),
            AreaOfEffect = 1,
            Tier = 2,
            Resistable = true,
            DamageType = DamageTypes.Generic,
            Damage = (a, t) => 5 + a.Unit.GetStat(Stat.Mind) / 10,
            OnExecute = (a, t) =>
            {
                a.CastOffensiveSpell(IceBlast, t);
                TacticalUtilities.CreateEffect(t.Position, TileEffectType.IcePatch, 1, 2, 4);
                TacticalGraphicalEffects.CreateIceBlast(t.Position);
            },
            OnExecuteTile = (a, l) =>
            {
                a.CastOffensiveSpell(IceBlast, null, l);
                TacticalUtilities.CreateEffect(l, TileEffectType.IcePatch, 1, 2, 4);
                TacticalGraphicalEffects.CreateIceBlast(l);
            },
        };
        SpellDict[SpellTypes.IceBlast] = IceBlast;

        Pyre = new DamageSpell()
        {
            Name = "Pyre",
            Id = "pyre",
            SpellType = SpellTypes.Pyre,
            Description = "Deals damage in an area, sets the ground on fire for a few turns",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Enemy, AbilityTargets.Tile },
            Range = new Range(5),
            AreaOfEffect = 1,
            Tier = 2,
            Resistable = true,
            DamageType = DamageTypes.Fire,
            Damage = (a, t) => 7 + a.Unit.GetStat(Stat.Mind) / 10,
            OnExecute = (a, t) =>
            {
                a.CastOffensiveSpell(Pyre, t);
                TacticalUtilities.CreateEffect(t.Position, TileEffectType.Fire, 1, 1 + a.Unit.GetStat(Stat.Mind) / 30, 4);
                State.GameManager.SoundManager.PlaySpellCast(Fireball, a);
            },
            OnExecuteTile = (a, l) =>
            {
                a.CastOffensiveSpell(Pyre, null, l);
                TacticalUtilities.CreateEffect(l, TileEffectType.Fire, 1, 1 + a.Unit.GetStat(Stat.Mind) / 30, 4);
                State.GameManager.SoundManager.PlaySpellCast(Fireball, a);
            },
        };
        SpellDict[SpellTypes.Pyre] = Pyre;

        CinderField = new DamageSpell()
        {
            Name = "Cinder Field", Id = "cinder-field", SpellType = SpellTypes.CinderField,
            Description = "Damages all units in the area and leaves burning ground for three side turns.",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Enemy, AbilityTargets.Tile },
            Range = new Range(5), AreaOfEffect = 1, Tier = 2, Resistable = true,
            DamageType = DamageTypes.Generic,
            Damage = (a, t) => 2 + a.Unit.GetStat(Stat.Intelligence) / 15,
            OnExecute = (a, t) =>
            {
                a.CastOffensiveSpell(CinderField, t);
                TacticalUtilities.CreateEffect(t.Position, TileEffectType.Fire, 1, 3 + a.Unit.GetStat(Stat.Intelligence) / 12, 3, a.Unit.Side, a.Unit);
                State.GameManager.SoundManager.PlaySpellCast(Fireball, a);
            },
            OnExecuteTile = (a, location) =>
            {
                a.CastOffensiveSpell(CinderField, null, location);
                TacticalUtilities.CreateEffect(location, TileEffectType.Fire, 1, 3 + a.Unit.GetStat(Stat.Intelligence) / 12, 3, a.Unit.Side, a.Unit);
                State.GameManager.SoundManager.PlaySpellCast(Fireball, a);
            },
        };
        SpellDict[SpellTypes.CinderField] = CinderField;

        CrossShock = new DamageSpell()
        {
            Name = "Cross Shock",
            Id = "crossshock",
            SpellType = SpellTypes.CrossShock,
            Description = "Deals damage in an X pattern.",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Enemy, AbilityTargets.Tile },
            Range = new Range(5),
            AOEType = AreaOfEffectType.FixedPattern,
            Tier = 2,
            Pattern = new int[3, 3] { { 1, 0, 1 }, { 0, 1, 0 }, { 1, 0, 1 } },
            Resistable = true,
            DamageType = DamageTypes.Generic,
            Damage = (a, t) => 8 + a.Unit.GetStat(Stat.Mind) / 10,
            OnExecute = (a, t) =>
            {
                TacticalGraphicalEffects.CreateCrossShock(t.Position);
                State.GameManager.SoundManager.PlaySpellCast(LightningBolt, a);
                a.CastOffensiveSpell(CrossShock, t);
            },
            OnExecuteTile = (a, l) =>
            {
                TacticalGraphicalEffects.CreateCrossShock(l);
                State.GameManager.SoundManager.PlaySpellCast(LightningBolt, a);
                a.CastOffensiveSpell(CrossShock, null, l);
            },
        };
        SpellDict[SpellTypes.CrossShock] = CrossShock;

        ExplosiveHug = new DamageSpell()
        {
            Name = "Explosive Hug",
            Id = "explosivehug",
            SpellType = SpellTypes.ExplosiveHug,
            Description = "Unit detonates, killing itself and dealing 2/3 of it's current HP in damage to targeted unit",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Enemy },
            Range = new Range(1),
            Tier = -1,
            Resistable = true,
            ResistanceMult = .50f,
            Damage = (a, t) => (a.Unit.Health / 3) * 2,
            OnExecute = (a, t) =>
            {
                a.CastOffensiveSpell(ExplosiveHug, t);
                if(a.Unit.HasTrait(Traits.Fearless))//Auto-surrender prevention
                    a.CastOffensiveSpell(Explode, a);
                else
                {
                    a.Unit.AddPermanentTrait(Traits.Fearless);
                    a.CastOffensiveSpell(Explode, a);
                    a.Unit.RemoveTrait(Traits.Fearless);
                }
                State.GameManager.SoundManager.PlaySpellCast(Fireball, a);
            },
        };
        SpellDict[SpellTypes.ExplosiveHug] = ExplosiveHug;

        Explode = new DamageSpell()
        {
            Name = "Explosive Hug",
            Id = "explode",
            SpellType = SpellTypes.Explode,
            Description = "Used to kill the exploding unit.",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Self },
            Range = new Range(1),
            Tier = -1,
            Resistable = false,
            Damage = (a, t) => a.Unit.Health + 5,
            OnExecute = (a, t) =>
            {
                a.CastOffensiveSpell(Explode, a);
            },
        };
        SpellDict[SpellTypes.Explode] = Explode;

        DiamondStorm = new DamageSpell()
        {
            Name = "Diamond Storm",
            Id = "diamond-storm",
            SpellType = SpellTypes.DiamondStorm,
            Description = "Deals damage in a cross pattern with razor sharp leaves",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Enemy, AbilityTargets.Tile },
            Range = new Range(5),
            AOEType = AreaOfEffectType.FixedPattern,
            Tier = 3,
            Pattern = new int[3, 3] { { 0, 1, 0 }, { 1, 1, 1 }, { 0, 1, 0 } },
            Resistable = true,
            ResistanceMult = .95f,
            Damage = (a, t) => 5 + a.Unit.GetStat(Stat.Mind) / 5,
            OnExecute = (a, t) =>
            {
                a.CastOffensiveSpell(DiamondStorm, t);
                TacticalGraphicalEffects.CreateDiamondStorm(a.Position, t.Position, t);
                State.GameManager.SoundManager.PlaySpellCast(PowerBolt, a);
            },
            OnExecuteTile = (a, l) =>
            {
                a.CastOffensiveSpell(DiamondStorm, null, l);
                TacticalGraphicalEffects.CreateDiamondStorm(a.Position, l, null);
                State.GameManager.SoundManager.PlaySpellCast(PowerBolt, a);
            },
        };
        SpellDict[SpellTypes.DiamondStorm] = DiamondStorm;

        //Warp = new Spell() //Implemented this and forgot it was supposed to be target and then location, only the caster makes it highly situational
        //{
        //    Name = "Warp",
        //    SpellType = SpellTypes.Warp,
        //    Description = "Teleports the Unit to the target tile",
        //    AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Tile },
        //    Range = new Range(16),
        //    Tier = 2,
        //    Resistable = false,
        //    OnExecuteTile = (a, loc) =>
        //    {
        //        if (TacticalUtilities.OpenTile(loc, null) && a.CastSpell(Warp, null))
        //        {
        //            a.Position.x = loc.x;
        //            a.Position.y = loc.y;
        //            TacticalUtilities.UpdateActorLocations();
        //        }               
        //    },
        //};
        //SpellDict[SpellTypes.Warp] = Warp;

        Poison = new StatusSpell()
        {
            Name = "Poison",
            Id = "poison",
            SpellType = SpellTypes.Poison,
            Description = "Deals damage over time, can not kill targets",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Enemy },
            Range = new Range(5),
            Duration = (a, t) => 3 + a.Unit.GetStat(Stat.Mind) / 15,
            Effect = (a, t) => 3 + a.Unit.GetStat(Stat.Mind) / 9,
            Type = StatusEffectType.Poisoned,
            Tier = 2,
            Resistable = true,
            ResistanceMult = .85f,
            OnExecute = (a, t) =>
            {
                if (a.CastStatusSpell(Poison, t))
                    TacticalGraphicalEffects.CreateGenericMagic(a.Position, t.Position, t, TacticalGraphicalEffects.SpellEffectIcon.Poison);
            },
        };
        SpellDict[SpellTypes.Poison] = Poison;

        Trance = new StatusSpell()
        {
            Name = "Trance",
            Id = "trance",
            SpellType = SpellTypes.Trance,
            Description = "Puts target to sleep; duration increases with Intelligence",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Enemy },
            Range = new Range(5),
            Duration = (a, t) => 1 + a.Unit.GetStat(Stat.Mind) / 20,
            Effect = (a, t) => 1,
            Type = StatusEffectType.Sleeping,
            Tier = 2,
            Resistable = true,
            ResistanceMult = 1.10f,
            OnExecute = (a, t) =>
            {
                if (a.CastStatusSpell(Trance, t))
                    TacticalGraphicalEffects.CreateGenericMagic(a.Position, t.Position, t, TacticalGraphicalEffects.SpellEffectIcon.Debuff);
            },
        };
        SpellDict[SpellTypes.Trance] = Trance;

        PreysHex = new DamageSpell()
        {
            Name = "Prey's Hex",
            Id = "preysHex",
            SpellType = SpellTypes.PreysHex,
            Description = "A hex that causes immense nausea and dizziness forcing a predator to release one of their prey, deals minimal damage.",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Enemy },
            Range = new Range(5),
            Tier = 1,
            Resistable = true,
            ResistanceMult = 0.90f,
            Damage = (a, t) => 1 + a.Unit.GetStat(Stat.Mind) / 25,
            OnExecute = (a, t) =>
            {
                int curr = t.Unit.Health;
                a.CastOffensiveSpell(PreysHex, t);
                bool didSpellHit = curr != t.Unit.Health;
                if (didSpellHit)
                {
                    if (t.PredatorComponent.AlivePrey == 0)
                    {
                        State.GameManager.TacticalMode.Log.RegisterMiscellaneous($"{t.Unit.Name} has no contained units to release.");
                        TacticalGraphicalEffects.CreateGenericMagic(a.Position, t.Position, t, TacticalGraphicalEffects.SpellEffectIcon.Poison);
                    }
                    else
                    {
                        t.PredatorComponent.FreeRandomPreyNow();
                        TacticalGraphicalEffects.CreateGenericMagic(a.Position, t.Position, t, TacticalGraphicalEffects.SpellEffectIcon.Poison);
                    }
                }
            },
        };
        SpellDict[SpellTypes.PreysHex] = PreysHex;

        FlameWave = new DamageSpell()
        {
            Name = "Flame Wave",
            Id = "FlameWave",
            SpellType = SpellTypes.FlameWave,
            Description = "Creates a 3 tile wide wall of flame next to the user",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Enemy, AbilityTargets.Tile },
            Range = new Range(1),
            AOEType = AreaOfEffectType.RotatablePattern,
            Tier = 1,
            Pattern = new int[3, 3] { { 0, 0, 0 }, { 1, 1, 1 }, { 0, 0, 0 } },
            Resistable = true,
            DamageType = DamageTypes.Generic,
            Damage = (a, t) => 5 + a.Unit.GetStat(Stat.Mind) / 7,
            OnExecute = (a, t) =>
            {
                a.CastOffensiveSpell(FlameWave, t);
                TacticalUtilities.CreateEffectWithPattern(t.Position, a.Position, TileEffectType.Fire, 1 + a.Unit.GetStat(Stat.Mind) / 30, 4, FlameWave.Pattern, FlameWave.AOEType);
                State.GameManager.SoundManager.PlaySpellCast(Fireball, a);
            },
            OnExecuteTile = (a, l) =>
            {
                a.CastOffensiveSpell(FlameWave, null, l);
                TacticalUtilities.CreateEffectWithPattern(l, a.Position, TileEffectType.Fire, 1 + a.Unit.GetStat(Stat.Mind) / 30, 4, FlameWave.Pattern, FlameWave.AOEType);
                State.GameManager.SoundManager.PlaySpellCast(Fireball, a);
            },
        };
        SpellDict[SpellTypes.FlameWave] = FlameWave;

        FireBomb = new DamageSpell()
        {
            Name = "Fire Bomb",
            Id = "FireBomb",
            SpellType = SpellTypes.FireBomb,
            Description = "A heavy incendiary explosive that detonates in a cross pattern(Damage scales with Dexterity)",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Enemy, AbilityTargets.Tile },
            Range = new Range(5),
            AOEType = AreaOfEffectType.FixedPattern,
            Tier = 3,
            Pattern = new int[3, 3] { { 0, 1, 0 }, { 1, 1, 1 }, { 0, 1, 0 } },
            Resistable = true,
            ResistanceMult = .80f,
            DamageType = DamageTypes.Generic,
            Damage = (a, t) => 8 + a.Unit.GetStat(Stat.Dexterity) / 9,
            OnExecute = (a, t) =>
            {
                a.CastOffensiveSpell(FireBomb, t);
                TacticalGraphicalEffects.CreateFireBomb(a.Position, t.Position, t);
            },
            OnExecuteTile = (a, l) =>
            {
                a.CastOffensiveSpell(FireBomb, null, l);
                TacticalGraphicalEffects.CreateFireBomb(a.Position, l, null);
            },
        };
        SpellDict[SpellTypes.FireBomb] = FireBomb;

        Bolas = new StatusSpell()
        {
            Name = "Bolas",
            Id = "bolas",
            SpellType = SpellTypes.Bolas,
            Description = "Ensnares the target, lowering their movement to 1 for a few turns",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Enemy },
            Range = new Range(5),
            Duration = (a, t) => 2,
            Effect = (a, t) => 1,
            Type = StatusEffectType.Snared,
            Tier = 2,
            Resistable = true,
            ResistanceMult = 0.4f,
            OnExecute = (a, t) =>
            {
                a.CastStatusSpell(Bolas, t);
                TacticalGraphicalEffects.CreateBola(a.Position, t.Position, t);
                State.GameManager.SoundManager.PlaySwing(a);
            },

        };
        SpellDict[SpellTypes.Bolas] = Bolas;

        CaptureNet = new Spell()
        {
            Name = "Capture Net",
            Id = "captureNet",
            SpellType = SpellTypes.CaptureNet,
            Description = "Retired in the mercenary-company conversion.",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Enemy },
            Range = new Range(5),
            Tier = -1,
            Resistable = false,
        };
        SpellDict[SpellTypes.CaptureNet] = CaptureNet;

        ForcePulse = new DamageSpell()
        {
            Name = "Force Pulse",
            Id = "forcepulse",
            SpellType = SpellTypes.ForcePulse,
            Description = "Deals damage in an area and knocks back enemies. ALL enemies are knocked back even if the attack misses.",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Enemy, AbilityTargets.Tile },
            Range = new Range(5),
            AreaOfEffect = 1,
            Tier = 1,
            Resistable = true,
            Damage = (a, t) => 3 + a.Unit.GetStat(Stat.Mind) / 10,
            OnExecute = (a, t) =>
            {
                a.CastOffensiveSpell(ForcePulse, t);
                float pulseDamage = 1.2f;
                foreach (var splashTarget in TacticalUtilities.UnitsWithinTiles(t.Position, ForcePulse.AreaOfEffect))
                {
                    TacticalUtilities.CheckSpellKnockBack(t.Position, a, splashTarget, ref pulseDamage);
                    TacticalUtilities.SpellKnockBack(t.Position, a, splashTarget);
                }
                TacticalUtilities.CheckKnockBack(a, t, ref pulseDamage);
                TacticalUtilities.KnockBack(a, t);
                TacticalGraphicalEffects.CreateGenericMagic(a.Position, t.Position, t);
                State.GameManager.SoundManager.PlaySpellCast(PowerBolt, a);
            },
            OnExecuteTile = (a, l) =>
            {
                a.CastOffensiveSpell(ForcePulse, null, l);
                float pulseDamage = 1.2f;
                foreach (var splashTarget in TacticalUtilities.UnitsWithinTiles(l, ForcePulse.AreaOfEffect))
                {
                    TacticalUtilities.CheckSpellKnockBack(l, a, splashTarget, ref pulseDamage);
                    TacticalUtilities.SpellKnockBack(l, a, splashTarget);
                }
                TacticalGraphicalEffects.CreateGenericMagic(a.Position, l, null);
                State.GameManager.SoundManager.PlaySpellCast(PowerBolt, a);
            },
        };
        SpellDict[SpellTypes.ForcePulse] = ForcePulse;

        Bloodrite = new StatusSpell()
        {
            Name = "Bloodrite",
            Id = "bloodrite",
            SpellType = SpellTypes.Bloodrite,
            Description = "Target sacrifices 1/2 of their current hp for 150% bonus melee damage and a 10% bonus ranged damage for 10 turns",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Self },
            Range = new Range(1),
            Tier = 0,
            Resistable = false,
            OnExecute = (a, t) =>
            {
                a.CastSpell(Bloodrite, t);
                a.Unit.UseableSpells.Remove(SpellList.Bloodrite);
                t.Unit.StatusEffects.Add(new StatusEffect(StatusEffectType.Bloodrite, 1f, 11));
                t.Unit.Heal(-(t.Unit.Health) / 2);
                TacticalGraphicalEffects.CreateGenericMagic(a.Position, t.Position, t, TacticalGraphicalEffects.SpellEffectIcon.Buff);
            },
        };
        SpellDict[SpellTypes.Bloodrite] = Bloodrite;

        PreysCurse = new StatusSpell()
        {
            Name = "Prey's Curse",
            Id = "preys-curse",
            SpellType = SpellTypes.PreysCurse,
            Description = "Makes target into a semi-willing prey, increasing vore chance on them (and changing some flavor text)",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Enemy },
            Range = new Range(5),
            Duration = (a, t) => 2 + a.Unit.GetStat(Stat.Mind) / 10,
            Effect = (a, t) => 0,
            Type = StatusEffectType.WillingPrey,
            Tier = 3,
            Resistable = true,
            OnExecute = (a, t) =>
            {
                if (a.CastStatusSpell(PreysCurse, t))
                    TacticalGraphicalEffects.CreateGenericMagic(a.Position, t.Position, t, TacticalGraphicalEffects.SpellEffectIcon.Debuff);
            },
        };
        SpellDict[SpellTypes.PreysCurse] = PreysCurse;

        Maw = new Spell()
        {
            Name = "Maw",
            Id = "maw",
            SpellType = SpellTypes.Maw,
            Description = "Attempts to teleport the target into caster's belly, adding caster's Power to Voracity.",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Enemy },
            Range = new Range(4),
            Tier = 3,
            Resistable = true,
            OnExecute = (a, t) => a.CastMawWithLocation(Maw, t),
        };
        SpellDict[SpellTypes.Maw] = Maw;

        Charm = new StatusSpell()
        {
            Name = "Charm",
            Id = "charm",
            SpellType = SpellTypes.Charm,
            Description = "Retired in the mercenary-company conversion.",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Enemy },
            Range = new Range(5),
            Duration = (a, t) => 2 + a.Unit.GetStat(Stat.Mind) / 10,
            Effect = (a, t) => a.Unit.GetApparentSide(t.Unit),         // the unit will act to the best of its knowledge
            Type = StatusEffectType.Charmed,
            Tier = 3,
            Resistable = true,
        };
        SpellDict[SpellTypes.Charm] = Charm;

        Summon = new Spell()
        {
            Name = "Summon",
            Id = "summon",
            SpellType = SpellTypes.Summon,
            Description = "Summons an animal whose strength depends on the caster's level and magical aptitude. Each side may summon twice per battle.",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Tile },
            Range = new Range(4),
            Tier = 3,
            Resistable = false,
            OnExecuteTile = (a, loc) =>
            {
                Race[] available = SpeciesPolicy.GetAvailable(SpeciesUse.CreatureSummon);
                if (available.Length == 0)
                    return;
                if (TacticalUtilities.OpenTile(loc, null) && a.CastSpell(Summon, null))
                {
                    Unit unit = CreatePowerMatchedAnimal(a.Unit, available);
                    var actorCharm = a.Unit.GetStatusEffect(StatusEffectType.Charmed) ?? a.Unit.GetStatusEffect(StatusEffectType.Hypnotized);
                    if (actorCharm != null)
                    {
                        unit.ApplyStatusEffect(StatusEffectType.Charmed, actorCharm.Strength, actorCharm.Duration);
                    }

                    State.GameManager.TacticalMode.AddUnitToBattle(unit, loc);
                    State.GameManager.TacticalMode.RecordSummon(a);
                    State.GameManager.TacticalMode.Log.RegisterMiscellaneous($"<b>{a.Unit.Name}</b> has summoned the {InfoPanel.RaceSingular(unit)} <b>{unit.Name}</b>.");
                }
            },
        };
        SpellDict[SpellTypes.Summon] = Summon;


        SummonDoppelganger = new Spell()
        {
            Name = "Summon Doppelganger",
            Id = "summondoppelganger",
            SpellType = SpellTypes.SummonDoppelganger,
            Description = "Summons a feral copy at the caster's level.",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Tile },
            Range = new Range(4),
            Tier = 3,
            Resistable = false,
            OnExecuteTile = (a, loc) =>
            {
                if (!SpeciesPolicy.IsAllowed(a.Unit.Race, SpeciesUse.Copy))
                    return;
                if (TacticalUtilities.OpenTile(loc, null) && a.CastSpell(SummonDoppelganger, null))
                {
                    bool checkResourceful = false;
                    Unit unit = new Unit(a.Unit.Side, a.Unit.Race, SummonExperience(a.Unit), true, UnitType.Summon);
                    unit.CopyNameFrom(a.Unit);
                    foreach (Traits trait in a.Unit.GetTraits)
                    {
                        unit.AddTrait(trait);
                        if (trait == Traits.Resourceful)
                            checkResourceful = true;
                    }
                    unit.CopyAppearance(a.Unit);
                    unit.AddTrait(Traits.Feral);
                    if (checkResourceful == true)
                        unit.Items = new Item[3];
                    var actorCharm = a.Unit.GetStatusEffect(StatusEffectType.Charmed) ?? a.Unit.GetStatusEffect(StatusEffectType.Hypnotized);
                    if (actorCharm != null)
                    {
                        unit.ApplyStatusEffect(StatusEffectType.Charmed, actorCharm.Strength, actorCharm.Duration);
                    }
                    LevelSummon(unit, a.Unit);
                    State.GameManager.TacticalMode.AddUnitToBattle(unit, loc);
                    State.GameManager.TacticalMode.RecordSummon(a);
                    State.GameManager.TacticalMode.Log.RegisterMiscellaneous($"<b>{a.Unit.Name}</b> has summoned a Doppelganger!");
                    State.GameManager.SoundManager.PlaySpellCast(Summon, a);
                }
            },
        };
        SpellDict[SpellTypes.SummonDoppelganger] = SummonDoppelganger;

        SummonSpawn = new Spell()
        {
            Name = "Summon Spawn",
            Id = "summonspawn",
            SpellType = SpellTypes.SummonSpawn,
            Description = "Summons a feral spawn of the caster's race at the caster's level.",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Tile },
            Range = new Range(4),
            Tier = 3,
            Resistable = false,
            OnExecuteTile = (a, loc) =>
            {
                Race spawnRace = a.Unit.DetermineSpawnRace();
                Race trueSpawnRace = a.Unit.HiddenUnit.DetermineSpawnRace();
                if (spawnRace != trueSpawnRace)
                    spawnRace = trueSpawnRace;
                if (!SpeciesPolicy.IsAllowed(spawnRace, SpeciesUse.Spawn) || !SpeciesPolicy.IsAllowed(spawnRace, SpeciesUse.CreatureSummon))
                    return;
                if (TacticalUtilities.OpenTile(loc, null) && a.CastSpell(SummonSpawn, null))
                {
                    Unit unit = new Unit(a.Unit.Side, spawnRace, SummonExperience(a.Unit), true, UnitType.Summon);
                    unit.AddTrait(Traits.Feral);
                    var actorCharm = a.Unit.GetStatusEffect(StatusEffectType.Charmed) ?? a.Unit.GetStatusEffect(StatusEffectType.Hypnotized);
                    if (actorCharm != null)
                    {
                        unit.ApplyStatusEffect(StatusEffectType.Charmed, actorCharm.Strength, actorCharm.Duration);
                    }
                    LevelSummon(unit, a.Unit);
                    State.GameManager.TacticalMode.AddUnitToBattle(unit, loc);
                    State.GameManager.TacticalMode.RecordSummon(a);
                    State.GameManager.TacticalMode.Log.RegisterMiscellaneous($"<b>{a.Unit.Name}</b> has summoned a spawn.");
                    State.GameManager.SoundManager.PlaySpellCast(Summon, a);
                }
            },
        };
        SpellDict[SpellTypes.SummonSpawn] = SummonSpawn;


        Reanimate = new Spell()
        {
            Name = "Reanimate",
            Id = "Reanimate",
            SpellType = SpellTypes.Reanimate,
            Description = "Retired in the mercenary-company conversion.",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Tile },
            Range = new Range(4),
            Tier = 3,
            Resistable = false,
        };
        SpellDict[SpellTypes.Reanimate] = Reanimate;

        Enlarge = new StatusSpell()
        {
            Name = "Enlarge",
            Id = "enlarge",
            SpellType = SpellTypes.Enlarge,
            Description = "Makes target unit 20% bigger, increasing stats and increasing body size and stomach size",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Ally },
            Range = new Range(4),
            Tier = 3,
            Resistable = false,
            Duration = (a, t) => 2 + a.Unit.GetStat(Stat.Mind) / 15,
            Type = StatusEffectType.Enlarged,
            Effect = (a, t) => .2f,
            OnExecute = (a, t) =>
            {
                a.CastStatusSpell(Enlarge, t);
                TacticalGraphicalEffects.CreateGenericMagic(a.Position, t.Position, t, TacticalGraphicalEffects.SpellEffectIcon.Buff);
            },
        };
        SpellDict[SpellTypes.Enlarge] = Enlarge;


        Diminishment = new StatusSpell()
        {
            Name = "Diminishment",
            Id = "diminishment",
            SpellType = SpellTypes.Diminishment,
            Description = "Reduces target in size greatly, cutting all its statistics (including size) by 75%.",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Enemy },
            Range = new Range(5),
            Duration = (a, t) => 1 + a.Unit.GetStat(Stat.Mind) / 20,
            Effect = (a, t) => .75f,
            Type = StatusEffectType.Diminished,
            Tier = 4,
            Resistable = true,
            ResistanceMult = 1.5f,
            OnExecute = (a, t) => a.CastStatusSpell(Diminishment, t),
        };
        SpellDict[SpellTypes.Diminishment] = Diminishment;

        GateMaw = new Spell()
        {
            Name = "Gate Maw",
            Id = "gate-maw",
            SpellType = SpellTypes.GateMaw,
            Description = "Attempts to teleport all targets in radius into caster's belly, adding caster's Power to Voracity. If caster doesn't have enough stomach space, targets are unaffected.",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Enemy, AbilityTargets.Tile },
            Range = new Range(4),
            Tier = 4,
            AreaOfEffect = 1,
            Resistable = true,
            OnExecute = (a, t) => a.CastMawWithLocation(GateMaw, t),
            OnExecuteTile = (a, l) => a.CastMawWithLocation(GateMaw, null, l),
        };
        SpellDict[SpellTypes.GateMaw] = GateMaw;


        Resurrection = new Spell()
        {
            Name = "Resurrection",
            Id = "resurrection",
            SpellType = SpellTypes.Resurrection,
            Description = "Retired in the mercenary-company conversion.",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Tile },
            Range = new Range(4),
            Tier = 4,
            Resistable = false,
        };
        SpellDict[SpellTypes.Resurrection] = Resurrection;

        ViperPoisonDamage = new DamageSpell()
        {
            Name = "Viper Spit",
            Id = "viperDamage",
            SpellType = SpellTypes.ViperDamage,
            Description = "(Designed as part of the Viper spit spell)",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Enemy, AbilityTargets.Tile },
            Range = new Range(5),
            AreaOfEffect = 1,
            Tier = 0,
            Resistable = true,
            DamageType = DamageTypes.Poison,
            Damage = (a, t) => 5 + WarbandStats.AbilityStat(a.Unit) / 10,
            OnExecute = (a, t) =>
            {

            },
            OnExecuteTile = (a, l) =>
            {

            },
        };
        SpellDict[SpellTypes.ViperDamage] = ViperPoisonDamage;

        ViperPoisonStatus = new StatusSpell()
        {
            Name = "Poison Spit",
            Id = "viper-poison",
            SpellType = SpellTypes.ViperPoison,
            Description = "Deals damage and applies a strong short lived poison in a 3x3 area",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Enemy, AbilityTargets.Tile },
            Range = new Range(5),
            Duration = (a, t) => 4,
            Effect = (a, t) => 2 + WarbandStats.AbilityStat(a.Unit) / 10,
            AreaOfEffect = 1,
            Type = StatusEffectType.Poisoned,
            Tier = 0,
            Resistable = true,
            ResistanceMult = 1f,
            OnExecute = (a, t) =>
            {
                a.CastStatusSpell(ViperPoisonStatus, t);
                a.Unit.RestoreMana(2);
                a.CastOffensiveSpell(ViperPoisonDamage, t);
                TacticalGraphicalEffects.CreatePoisonCloud(t.Position);
            },
            OnExecuteTile = (a, loc) =>
            {
                a.CastStatusSpell(ViperPoisonStatus, null, loc);
                a.Unit.RestoreMana(2);
                a.CastOffensiveSpell(ViperPoisonDamage, null, loc);
                TacticalGraphicalEffects.CreatePoisonCloud(loc);
            }

        };
        SpellDict[SpellTypes.ViperPoison] = ViperPoisonStatus;

        AlraunePuff = new StatusSpell()
        {
            Name = "Pollen Cloud",
            Id = "alraune-spell",
            SpellType = SpellTypes.AlraunePuff,
            Description = "Applies a variety of status effects in a 3x3 area",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Enemy, AbilityTargets.Tile },
            Range = new Range(5),
            Duration = (a, t) => 3,
            Effect = (a, t) => .15f,
            AreaOfEffect = 1,
            Type = StatusEffectType.Shaken,
            Tier = 0,
            Resistable = true,
            ResistanceMult = 1f,
            Alraune = true,
            OnExecute = (a, t) =>
            {
                a.CastStatusSpell(AlraunePuff, t);
                TacticalGraphicalEffects.CreatePollenCloud(t.Position);
            },
            OnExecuteTile = (a, loc) =>
            {
                a.CastStatusSpell(AlraunePuff, null, loc);
                TacticalGraphicalEffects.CreatePollenCloud(loc);
            }

        };
        SpellDict[SpellTypes.AlraunePuff] = AlraunePuff;

        Web = new StatusSpell()
        {
            Name = "Web",
            Id = "web",
            SpellType = SpellTypes.Web,
            Description = "Webs the target, lowering their movement to 1 for a few turns and lowering their stats",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Enemy },
            Range = new Range(4),
            Duration = (a, t) => 3,
            Effect = (a, t) => 1,
            Type = StatusEffectType.Webbed,
            Tier = 0,
            Resistable = true,
            ResistanceMult = 0.55f,
            OnExecute = (a, t) =>
            {
                a.CastStatusSpell(Web, t);
                TacticalGraphicalEffects.CreateSpiderWeb(a.Position, t.Position, t);
            },

        };
        SpellDict[SpellTypes.Web] = Web;

        GlueBomb = new StatusSpell()
        {
            Name = "Glue Bomb",
            Id = "glueBomb",
            SpellType = SpellTypes.GlueBomb,
            Description = "Glues a 3x3 area, greatly slowing them down for a significant number of turns.",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Enemy, AbilityTargets.Tile },
            Range = new Range(5),
            Duration = (a, t) => 8,
            Effect = (a, t) => 1,
            AreaOfEffect = 1,
            Type = StatusEffectType.Glued,
            Tier = 0,
            Resistable = true,
            ResistanceMult = 0.45f,
            OnExecute = (a, t) =>
            {
                a.CastStatusSpell(GlueBomb, t);
                TacticalGraphicalEffects.CreateGlueBomb(a.Position, t.Position);
            },
            OnExecuteTile = (a, loc) =>
            {
                a.CastStatusSpell(GlueBomb, null, loc);
                TacticalGraphicalEffects.CreateGlueBomb(a.Position, loc);
            }

        };
        SpellDict[SpellTypes.GlueBomb] = GlueBomb;

        Petrify = new StatusSpell()
        {
            Name = "Petrify",
            Id = "petrify",
            SpellType = SpellTypes.Petrify,
            Description = "Petrifies the target, preventing them from taking any action or dodging, but reducing damage taken and making them harder to eat.",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Enemy },
            Range = new Range(4),
            Duration = (a, t) => 4,
            Effect = (a, t) => 1,
            Type = StatusEffectType.Petrify,
            Tier = 0,
            Resistable = true,
            ResistanceMult = .9f,
            OnExecute = (a, t) =>
            {
                a.CastStatusSpell(Petrify, t);
            },

        };
        SpellDict[SpellTypes.Petrify] = Petrify;

        HypnoGas = new StatusSpell()
        {
            Name = "Hypnotic Gas",
            Id = "hypno-fart",
            SpellType = SpellTypes.HypnoGas,
            Description = "Retired in the mercenary-company conversion.",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Tile, AbilityTargets.Enemy },
            Range = new Range(1),
            Duration = (a, t) => 5,
            Effect = (a, t) => a.Unit.GetApparentSide(t.Unit),
            AreaOfEffect = 1,
            Type = StatusEffectType.Hypnotized,
            Tier = 0,
            Resistable = true,
            ResistanceMult = 0.5f,
        };
        SpellDict[SpellTypes.HypnoGas] = HypnoGas;

        Bind = new Spell()
        {
            Name = "Bind/Resummon",
            Id = "Bind",
            SpellType = SpellTypes.Bind,
            Description = "Retired in the mercenary-company conversion.",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Enemy, AbilityTargets.Ally, AbilityTargets.Tile },
            Range = new Range(4),
            Tier = 2,
            Resistable = false,
        };
        SpellDict[SpellTypes.Bind] = Bind;

        DimensionShift = new Spell()
        {
            Name = "Dimension Shift",
            Id = "DimensionShift",
            SpellType = SpellTypes.DimensionShift,
            Description = "Teleports the User to a random open tile within 20 tiles",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Self },
            Range = new Range(1),
            Tier = 1,
            Resistable = false,
            OnExecute = (a, t) =>
            {
                a.CastSpell(DimensionShift, t);
                var teleport_tiles = TacticalUtilities.TilesWithinRange(a.Position, 20).Where(loc => TacticalUtilities.OpenTile(loc.x, loc.y, a)).ToList();
                var target_tile = teleport_tiles[State.Rand.Next(0, teleport_tiles.Count())];
                if (target_tile != null)
                {
                    a.SetPos(target_tile);
                    State.GameManager.TacticalMode.Translator.SetTranslator(a.UnitSprite.transform, a.Position, target_tile, 0, State.GameManager.TacticalMode.IsPlayerTurn);
                    State.GameManager.TacticalMode.Log.RegisterMiscellaneous($"{a.Unit.Name} teleported.");
                }
                else
                    State.GameManager.TacticalMode.Log.RegisterMiscellaneous($"{a.Unit.Name}'s teleport failed.");
            },
        };
        SpellDict[SpellTypes.DimensionShift] = DimensionShift;

        ForceFeed = new Spell()
        {
            Name = "Force Feed",
            Id = "force-feed",
            SpellType = SpellTypes.ForceFeed,
            Description = "",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Enemy },
            Range = new Range(1),
            Tier = 0,
            Resistable = false,
            OnExecute = (a, t) =>
            {
                TacticalUtilities.ForceFeed(a, t);
            },
        };
        SpellDict[SpellTypes.ForceFeed] = ForceFeed;

        RevertForm = new Spell()
        {
            Name = "Revert Form",
            Id = "revert-form",
            SpellType = SpellTypes.RevertForm,
            Description = "",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Self },
            Range = new Range(1),
            Tier = 0,
            Resistable = false,
            OnExecute = (a, t) =>
            {
                TacticalUtilities.RevertForm(a, t);
            },
        };
        SpellDict[SpellTypes.RevertForm] = RevertForm;

        AssumeForm = new Spell()
        {
            Name = "Assume Form",
            Id = "assume-form",
            SpellType = SpellTypes.AssumeForm,
            Description = "Assumes the form of a random Prey",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Self },
            Range = new Range(1),
            Tier = 0,
            Resistable = false,
            OnExecute = (a, t) =>
            {
                TacticalUtilities.AssumeForm(a, t);
            },
        };
        SpellDict[SpellTypes.AssumeForm] = AssumeForm;


        Whispers = new StatusSpell()
        {
            Name = "Whispers",
            Id = "whispers-spell",
            SpellType = SpellTypes.Whispers,
            Description = "Retired in the mercenary-company conversion.",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Enemy },
            Range = new Range(1),
            Duration = (a, t) => 3,
            Effect = (a, t) => a.Unit.GetApparentSide(t.Unit),
            Type = StatusEffectType.Charmed,
            Tier = 3,
            Resistable = true,
        };
        SpellDict[SpellTypes.Whispers] = Whispers;

        ViralInfection = new StatusSpell()
        {
            Name = "ViralInfection",
            Id = "viralinfection",
            SpellType = SpellTypes.ViralInfection,
            Description = "Applies virus to enemy, dealing damage over time.",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Ally, AbilityTargets.Enemy, AbilityTargets.Self},
            Range = new Range(5),
            Duration = (a, t) => 4 + a.Unit.GetStat(Stat.Mind) / 5,
            Effect = (a, t) => 1 + a.Unit.GetStat(Stat.Mind) / 10,
            Type = StatusEffectType.Virus,
            Tier = 2,
            Resistable = false,
            OnExecute = (a, t) =>
            {
                if (a.CastStatusSpell(ViralInfection, t))
                    TacticalGraphicalEffects.CreateGenericMagic(a.Position, t.Position, t, TacticalGraphicalEffects.SpellEffectIcon.Poison);
            },
        };
        SpellDict[SpellTypes.ViralInfection] = ViralInfection;

        AmplifyMagic = new Spell()
        {
            Name = "Amplify Magic",
            Id = "amplify-magic",
            SpellType = SpellTypes.AmplifyMagic,
            Description = "Grant nearby units stacks of Focus, scaling with will.",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Ally },
            Range = new Range(1),
            Tier = 0,
            AreaOfEffect = 1,
            Resistable = false,
            IsFree = true,
            OnExecute = (a, t) =>
            {
                a.CastSpell(AmplifyMagic, t);
                int amt = a.Unit.GetStat(Stat.Will) / 25;
                foreach (var ally in TacticalUtilities.UnitsWithinTiles(t.Position, 1).Where(s => s.Unit.IsDead == false && s.Unit.Side == a.Unit.Side))
                {
                    ally.Unit.AddFocus(((amt > 1) ? amt : 1));
                    TacticalGraphicalEffects.CreateGenericMagic(a.Position, ally.Position, ally, TacticalGraphicalEffects.SpellEffectIcon.Buff);
                }
            }
        };
        SpellDict[SpellTypes.AmplifyMagic] = AmplifyMagic;

        DivinitysEmbrace = new StatusSpell()
        {
            Name = "Divinity's Embrace",
            Id = "divinitysembrace",
            SpellType = SpellTypes.DivinitysEmbrace,
            Description = "Shower an ally in divine light, providing instant healing as well as damage mitigation for a few turns.",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Ally },
            Range = new Range(4),
            Duration = (a, t) => 2 + a.Unit.GetStat(Stat.Mind) / 10,
            Effect = (a, t) => .25f,
            Type = StatusEffectType.DivineShield,
            Tier = 3,
            Resistable = false,
            OnExecute = (a, t) =>
            {
                a.CastStatusSpell(DivinitysEmbrace, t);
                TacticalGraphicalEffects.CreateGenericMagic(a.Position, t.Position, t, TacticalGraphicalEffects.SpellEffectIcon.Buff);
                t.Damage(-5 - a.Unit.GetStat(Stat.Mind));
            },
        };
        SpellDict[SpellTypes.DivinitysEmbrace] = DivinitysEmbrace;

        Evocation = new Spell()
        {
            Name = "Evocation",
            Id = "evocation",
            SpellType = SpellTypes.Evocation,
            Description = "Draw all nearby Unit's Focus onto a target, inspiring it. Grants the target equivalent SpellForce stacks and half as much MP.",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Ally },
            Range = new Range(1),
            Tier = 0,
            AreaOfEffect = 1,
            Resistable = false,
            IsFree = true,
            OnExecute = (a, t) =>
            {
                a.CastSpell(Evocation, a);
                int stacks = 0;
                foreach (var ally in TacticalUtilities.UnitsWithinTiles(t.Position, 1).Where(s => s.Unit.GetStatusEffect(StatusEffectType.Focus) != null))
                {
                    for (int i = 0; i < ally.Unit.GetStatusEffect(StatusEffectType.Focus).Duration; i++)
                    {
                        t.Unit.AddSpellForce();
                        stacks++;
                    }
                    ally.Unit.StatusEffects.Remove(ally.Unit.GetStatusEffect(StatusEffectType.Focus));
                    TacticalGraphicalEffects.CreateGenericMagic(ally.Position, t.Position, t);
                }
                t.Movement += stacks/2;
                TacticalGraphicalEffects.CreateGenericMagic(a.Position, t.Position, t, TacticalGraphicalEffects.SpellEffectIcon.PurplePlus);
            }
        };
        SpellDict[SpellTypes.Evocation] = Evocation;

        ManaFlux = new DamageSpell()
        {
            Name = "Mana Flux",
            Id = "mana-flux",
            SpellType = SpellTypes.ManaFlux,
            Description = "Deals damage which is increased by missing mana.",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Enemy },
            Range = new Range(5),
            Tier = 1,
            AreaOfEffect = 0,
            Damage = (a, t) => (a.Unit.GetStat(Stat.Mind) / 5) + ((a.Unit.MaxMana - a.Unit.Mana)/10),
            Resistable = true,
            OnExecute = (a, t) =>
            {
                a.CastOffensiveSpell(ManaFlux, t);
                TacticalGraphicalEffects.CreateGenericMagic(a.Position, t.Position, t);
            }
        };
        SpellDict[SpellTypes.ManaFlux] = ManaFlux;
        UnstableMana = new DamageSpell()
        {
            Name = "Unstable Mana",
            Id = "unstable-mana",
            SpellType = SpellTypes.UnstableMana,
            Description = "Deals damage increased by unit's current mana, then uses it all. The target explodes, dealing half of their current mana as damage around them.",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Enemy },
            Range = new Range(5),
            Tier = 0,
            AreaOfEffect = 0,
            Damage = (a, t) => (a.Unit.Mana / 4) + a.Unit.GetStat(Stat.Mind) / 5,
            Resistable = true,
            OnExecute = (a, t) =>
            {
                int curr = t.Unit.Health;
                a.CastOffensiveSpell(UnstableMana, t);
                bool didSpellHit = curr != t.Unit.Health;
                TacticalGraphicalEffects.CreateHugeMagic(a.Position, t.Position, t, didSpellHit);
                if (didSpellHit)
                {
                    a.CastOffensiveSpell(ManaExpolsion, t);
                }
                a.Unit.SpendMana(a.Unit.Mana);
            }
        };
        SpellDict[SpellTypes.UnstableMana] = UnstableMana;

        ManaExpolsion = new DamageSpell()
        {
            Name = "Mana Expolsion",
            Id = "mana-expolsion",
            SpellType = SpellTypes.ManaExpolsion,
            Description = "(Second half of Unstable Mana Spell)",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Enemy },
            Range = new Range(5),
            Tier = 0,
            AreaOfEffect = 1,
            Damage = (a, t) => t.Unit.Mana / 2,
            Resistable = true,
            ResistanceMult = 0.2f,
            OnExecute = (a, t) =>
            {
            }
        };
        SpellDict[SpellTypes.ManaExpolsion] = ManaExpolsion;

        Conduit = new DamageSpell()
        {
            Name = "Conduit",
            Id = "conduit",
            SpellType = SpellTypes.Conduit,
            Description = "Deals damage around a target, but not to it. Scales with both Unit's mind and Target's",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Enemy, AbilityTargets.Ally},
            Range = new Range(5),
            Tier = 1,
            AOEType = AreaOfEffectType.FixedPattern,
            Pattern = new int[3,3] { { 1, 1, 1 }, { 1, 0, 1 }, { 1, 1, 1 } },
            Damage = (a, t) => (a.Unit.GetStat(Stat.Mind) / 10) + (t.Unit.GetStat(Stat.Mind) / 10),
            Resistable = true,
            OnExecute = (a, t) =>
            {
                a.CastOffensiveSpell(Conduit, t);
                TacticalGraphicalEffects.CreateGenericMagic(a.Position, t.Position, t);
            }
        };
        SpellDict[SpellTypes.Conduit] = Conduit;

        Flamberge = new DamageSpell()
        {
            Name = "Flamberge",
            Id = "flamberge",
            SpellType = SpellTypes.Flamberge,
            Description = "Deals damage to a target and targets behind, sets ground on fire for a few turns",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Enemy, AbilityTargets.Tile },
            Range = new Range(5),
            AOEType = AreaOfEffectType.RotatablePattern,
            Tier = 4,
            Pattern = new int[5, 5] { { 1, 1, 1, 1, 1 }, { 0, 1, 1, 1, 0 }, { 0, 0, 1, 0, 0 }, { 0, 0, 0, 0, 0 }, { 0, 0, 0, 0, 0 } },
            Resistable = true,
            DamageType = DamageTypes.Generic,
            Damage = (a, t) => 10 + a.Unit.GetStat(Stat.Mind) / 7,
            OnExecute = (a, t) =>
            {
                a.CastOffensiveSpell(Flamberge, t);
                TacticalGraphicalEffects.CreateFireBall(a.Position, t.Position, t);
                TacticalUtilities.CreateEffectWithPattern(t.Position, a.Position, TileEffectType.Fire, 1 + a.Unit.GetStat(Stat.Mind) / 30, 4, Flamberge.Pattern, Flamberge.AOEType, a.Unit);
            },
            OnExecuteTile = (a, l) =>
            {
                a.CastOffensiveSpell(Flamberge, null, l);
                TacticalGraphicalEffects.CreateFireBall(a.Position, l, null);
                TacticalUtilities.CreateEffectWithPattern(l, a.Position, TileEffectType.Fire, 1 + a.Unit.GetStat(Stat.Mind) / 30, 4, Flamberge.Pattern, Flamberge.AOEType, a.Unit);
            },
        };
        SpellDict[SpellTypes.Flamberge] = Flamberge;

        ForkLightning = new DamageSpell()
        {
            Name = "ForkLightning",
            Id = "fork-lightning",
            SpellType = SpellTypes.ForkLightning,
            Description = "Deals damage to a target and targets behind, sets ground on fire for a few turns",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Enemy},
            Range = new Range(5),
            AOEType = AreaOfEffectType.Full,
            AreaOfEffect = 2,
            Tier = 4,
            Resistable = true,
            Damage = (a, t) => 10 + a.Unit.GetStat(Stat.Mind) / 7,
            OnExecute = (a, t) =>
            {
                a.CastOffensiveSpell(ForkLightning, t);
                TacticalGraphicalEffects.CreateFireBall(a.Position, t.Position, t);
                TacticalUtilities.CreateEffectWithPattern(t.Position, a.Position, TileEffectType.Fire, 1 + a.Unit.GetStat(Stat.Mind) / 30, 4, Flamberge.Pattern, Flamberge.AOEType, a.Unit);
            },
        };
        SpellDict[SpellTypes.ForkLightning] = ForkLightning;

        DivineNova = new DamageSpell()
        {
            Name = "Divine Nova",
            Id = "divine-nova",
            SpellType = SpellTypes.DivineNova,
            Description = "The user expends all mana to deal damage based on the mana spent to a large area",
            AcceptibleTargets = new List<AbilityTargets>() { AbilityTargets.Enemy, AbilityTargets.Tile },
            Range = new Range(5),
            Tier = 0,
            AOEType = AreaOfEffectType.FixedPattern,
            Pattern = new int[5, 5] { { 0, 1, 1, 1, 0 }, { 1, 1, 1, 1, 1 }, { 1, 1, 1, 1, 1 }, { 1, 1, 1, 1, 1 }, { 0, 1, 1, 1, 0 }},
            Damage = (a, t) => (a.Unit.Mana / 4) + a.Unit.GetStat(Stat.Mind) / 4,
            Resistable = true,
            ResistanceMult = 0.2f,
            OnExecute = (a, t) =>
            {
                a.CastOffensiveSpell(DivineNova, t);
                TacticalGraphicalEffects.CreateDivineNova(t.Position);
                State.GameManager.SoundManager.PlaySpellCast(PowerBolt, a);
                State.GameManager.SoundManager.PlaySpellCast(Fireball, a);
                a.Unit.SpendMana(a.Unit.Mana);
            },
            OnExecuteTile = (a, l) =>
            {
                a.CastOffensiveSpell(DivineNova, null, l);
                TacticalGraphicalEffects.CreateDivineNova(l);
                State.GameManager.SoundManager.PlaySpellCast(PowerBolt, a);
                State.GameManager.SoundManager.PlaySpellCast(Fireball, a);
                a.Unit.SpendMana(a.Unit.Mana);
            },
        };
        SpellDict[SpellTypes.DivineNova] = DivineNova;
        SpellDict[SpellTypes.Push] = new Spell { Name = "Push", Id = "push", SpellType = SpellTypes.Push,
            Description = "Make a melee attack. Normal and critical hits deal 75% damage and push the target away.",
            AcceptibleTargets = new List<AbilityTargets> { AbilityTargets.Enemy }, Range = new Range(1), Tier = 1, Resistable = true,
            OnExecute = (a, t) => { } };
        SpellDict[SpellTypes.CalledShot] = new Spell { Name = "Called Shot", Id = "called-shot", SpellType = SpellTypes.CalledShot,
            Description = "Make a ranged attack with +20% accuracy.",
            AcceptibleTargets = new List<AbilityTargets> { AbilityTargets.Enemy }, Range = new Range(4), Tier = 1, Resistable = true,
            OnExecute = (a, t) => { } };
        SpellDict[SpellTypes.GutPunch] = new Spell { Name = "Gut Punch", Id = "gut-punch", SpellType = SpellTypes.GutPunch, Description = "Melee attack for 80% damage. A hit increases the target's captive escape chance by 15% for 3 turns.", AcceptibleTargets = new List<AbilityTargets> { AbilityTargets.Enemy }, Range = new Range(1), Tier = 1, OnExecute = (a, t) => { } };
        SpellDict[SpellTypes.Defend] = new Spell { Name = "Defend", Id = "defend", SpellType = SpellTypes.Defend, Description = "Spend remaining AP to halve incoming damage until the next turn.", AcceptibleTargets = new List<AbilityTargets> { AbilityTargets.Self }, Range = new Range(0), Tier = 1, OnExecute = (a, t) => { } };
        SpellDict[SpellTypes.Rush] = new Spell { Name = "Rush", Id = "rush", SpellType = SpellTypes.Rush, Description = "Ignore opportunity attacks for the rest of this turn. Costs no AP.", AcceptibleTargets = new List<AbilityTargets> { AbilityTargets.Self }, Range = new Range(0), Tier = 1, OnExecute = (a, t) => { } };
        SpellDict[SpellTypes.PinDown] = new Spell { Name = "Pin Down", Id = "pin-down", SpellType = SpellTypes.PinDown, Description = "Ranged attack for 80% damage. A hit removes 1 AP next turn, to a minimum of 1.", AcceptibleTargets = new List<AbilityTargets> { AbilityTargets.Enemy }, Range = new Range(4), Tier = 1, OnExecute = (a, t) => { } };
        SpellDict[SpellTypes.Suppress] = new Spell { Name = "Suppress", Id = "suppress", SpellType = SpellTypes.Suppress, Description = "Ranged attack. A hit reduces the target's ranged and magic accuracy by 15% until the end of its next turn.", AcceptibleTargets = new List<AbilityTargets> { AbilityTargets.Enemy }, Range = new Range(4), Tier = 1, OnExecute = (a, t) => { } };
    }
}


public class Spell
{
#if UNITY_EDITOR
    internal static int AuditEnemyPushCasts, AuditEnemyPushMoves, AuditEnemyCalledCasts;
#endif
    internal string Name;
    internal string Id;
    internal string Description;
    internal List<AbilityTargets> AcceptibleTargets;
    internal SpellTypes SpellType;
    internal Range Range;
    internal int Tier;
    /// <summary>The number of tiles away a target is affected (i.e. 1 = 9 total tiles)</summary>
    internal int AreaOfEffect;
    /// <summary> The type of AOE the spell will use, tells the code which functions to implement so it runs faster:
    /// Full - The normal AOE type
    /// FixedPattern - Will cause AreaOfEffect to be ignored and will use Pattern instead
    /// RotatablePattern - Same as above, but will apply the rotation to the patetrn based on target's position
    /// </summary>
    internal AreaOfEffectType AOEType = AreaOfEffectType.Full;
    /// <summary>The vector representing the spell's pattern
    /// The game reads tiles from top left to bottom right so
    /// [[0,0,0],[0,1,0],[1,1,1]] OR
    /// [[0,0,0]
    ///  [0,1,0]
    ///  [1,1,1]]
    ///  will have of shape
    ///  O O O
    ///  O X O
    ///  X X X
    ///  Length MUST be a odd perfect square (9, 25, 49, 81, ...) As the spell is centered on the target
    /// </summary>
    internal int[,] Pattern;
    internal Action<Actor_Unit, Vec2i> OnExecuteTile;
    internal bool Resistable;
    internal float ResistanceMult = 1;
    internal Action<Actor_Unit, Actor_Unit> OnExecute;
    internal bool IsFree = false;

    internal bool IsRetired => SpellType == SpellTypes.Resurrection || SpellType == SpellTypes.Reanimate ||
        SpellType == SpellTypes.Bind || SpellType == SpellTypes.CaptureNet || SpellType == SpellTypes.Charm ||
        SpellType == SpellTypes.HypnoGas || SpellType == SpellTypes.Whispers ||
        SpellType == SpellTypes.Speed || SpellType == SpellTypes.Trance || SpellType == SpellTypes.Meditate ||
        SpellType == SpellTypes.Icicle || SpellType == SpellTypes.Pyre || SpellType == SpellTypes.FireBomb;
    

    internal bool IsSummoning => SpellType == SpellTypes.Summon || SpellType == SpellTypes.SummonDoppelganger || SpellType == SpellTypes.SummonSpawn;
    internal bool IsWeaponAbility => SpellType == SpellTypes.Push || SpellType == SpellTypes.CalledShot || SpellType == SpellTypes.GutPunch || SpellType == SpellTypes.PinDown || SpellType == SpellTypes.Suppress;
    internal bool IsRangedWeaponAbility => SpellType == SpellTypes.CalledShot || SpellType == SpellTypes.PinDown || SpellType == SpellTypes.Suppress;
    internal bool IsSelfAbility => SpellType == SpellTypes.Defend || SpellType == SpellTypes.Rush;
    internal int Cooldown(Actor_Unit actor) => SpellType == SpellTypes.Push ? actor.Unit.PushCooldown : SpellType == SpellTypes.CalledShot ? actor.Unit.CalledShotCooldown : SpellType == SpellTypes.GlueBomb ? actor.Unit.GlueBombCooldown : SpellType == SpellTypes.GutPunch ? actor.Unit.GutPunchCooldown : SpellType == SpellTypes.Defend ? actor.Unit.DefendCooldown : SpellType == SpellTypes.Rush ? actor.Unit.RushCooldown : SpellType == SpellTypes.PinDown ? actor.Unit.PinDownCooldown : SpellType == SpellTypes.Suppress ? actor.Unit.SuppressCooldown : 0;
    internal string UnavailableReason(Actor_Unit actor) => Cooldown(actor) > 0 ? "cooldown: " + Cooldown(actor) : IsWeaponAbility ? "weapon required" : "limit reached";
    internal float HitChance(Actor_Unit actor, Actor_Unit target) => IsWeaponAbility ? Math.Max(0f, Math.Min(1f, target.GetAttackChance(actor, IsRangedWeaponAbility, true) + (SpellType == SpellTypes.CalledShot ? .2f : 0))) : Resistable ? target.GetMagicChance(actor, this) : 1f;
    internal bool AvailableFor(Actor_Unit actor) => (SpellType != SpellTypes.GlueBomb || actor.Unit.GlueBombCooldown <= 0) &&
        (!(IsWeaponAbility || IsSelfAbility) || (Cooldown(actor) <= 0 && (IsSelfAbility || (IsRangedWeaponAbility ? actor.BestRanged != null : actor.Unit.Items.Any(i => i is Weapon w && w.Range <= 1))))) &&
        (!IsSummoning || State.GameManager.TacticalMode.CanSummon(actor));
    internal bool CanCastFrom(Actor_Unit actor, Vec2i position) => AvailableFor(actor) && (IsSelfAbility || (IsWeaponAbility && !IsRangedWeaponAbility) || !OpportunityAttacks.HasAdjacentEnemy(actor, position));

    internal bool IsConsumption { get { return SpellType == SpellTypes.Maw || SpellType == SpellTypes.GateMaw || SpellType == SpellTypes.ForceFeed; } }
    internal bool AllowsDownedTarget { get { return IsConsumption || SpellType == SpellTypes.SummonDoppelganger; } }

    internal bool TryCast(Actor_Unit actor, Vec2i location)
    {
        if (actor.Surrendered || !CanCastFrom(actor, actor.Position)) return false;
        if (IsRetired)
            return false;
        if ((actor.Unit.Mana >= ManaCost || IsFree) && actor.Movement > 0)
        {
            int startMana = actor.Unit.Mana;
            OnExecuteTile(actor, location);
            if (SpellType == SpellTypes.GlueBomb && actor.Unit.Mana != startMana) actor.Unit.GlueBombCooldown = 6;
            if ((actor.Unit.SingleUseSpells?.Contains(SpellType) ?? false) && actor.Unit.Mana != startMana)
            {
                actor.Unit.SingleUseSpells.Remove(SpellType);
                actor.Unit.UpdateSpells();
            }
            return true;
        }
        return false;
    }
    internal bool TryCast(Actor_Unit actor, Actor_Unit target)
    {
        if (IsSelfAbility)
        {
            if (target != actor || actor.Surrendered || (SpellType == SpellTypes.Defend && actor.Movement <= 0) || !CanCastFrom(actor, actor.Position) || !actor.Unit.SpendMana(ManaCost)) return false;
            if (SpellType == SpellTypes.Defend) { actor.Unit.DefendCooldown = 3; actor.Unit.ApplyStatusEffect(StatusEffectType.Defending, .5f, 1); actor.ClearMovement(); }
            else { actor.Unit.RushCooldown = 3; actor.Unit.ApplyStatusEffect(StatusEffectType.Rushing, 1, 1); }
            return true;
        }
        if (IsWeaponAbility)
        {
            if (target == null || target.Surrendered || actor.Surrendered || actor.Movement <= 0 || !CanCastFrom(actor, actor.Position) || actor.Unit.Mana < ManaCost) return false;
            bool ranged = IsRangedWeaponAbility;
            int distance = actor.Position.GetNumberOfMovesDistance(target.Position);
            if (distance < 1 || distance > (ranged ? actor.BestRanged.Range : 1) || (ranged && distance < 2)) return false;
            if (!actor.Unit.SpendMana(ManaCost)) return false;
            if (SpellType == SpellTypes.CalledShot) actor.Unit.CalledShotCooldown = 3;
            else if (SpellType == SpellTypes.Push) actor.Unit.PushCooldown = 3;
            else if (SpellType == SpellTypes.GutPunch) actor.Unit.GutPunchCooldown = 3;
            else if (SpellType == SpellTypes.PinDown) actor.Unit.PinDownCooldown = 2;
            else if (SpellType == SpellTypes.Suppress) actor.Unit.SuppressCooldown = 2;
#if UNITY_EDITOR
            int beforeX = target.Position.x, beforeY = target.Position.y;
            if (actor.Unit.Side == 1) { if (SpellType == SpellTypes.CalledShot) AuditEnemyCalledCasts++; else if (SpellType == SpellTypes.Push) AuditEnemyPushCasts++; }
#endif
            actor.Attack(target, ranged, damageMultiplier: SpellType == SpellTypes.GutPunch || SpellType == SpellTypes.PinDown ? .8f : 1f, push: SpellType == SpellTypes.Push, accuracyBonus: SpellType == SpellTypes.CalledShot ? .2f : 0, weaponSkill: SpellType);
            if (SpellType == SpellTypes.GutPunch) actor.ClearMovement();
#if UNITY_EDITOR
            if (actor.Unit.Side == 1 && SpellType == SpellTypes.Push && (target.Position.x != beforeX || target.Position.y != beforeY)) AuditEnemyPushMoves++;
#endif
            return true;
        }
        if (!CanCastFrom(actor, actor.Position) || actor.Surrendered || (target.Surrendered && !AllowsDownedTarget && (this is DamageSpell || AcceptibleTargets.Contains(AbilityTargets.Enemy)))) return false;
        if (IsRetired)
            return false;
        if ((actor.Unit.Mana >= ManaCost || IsFree) && actor.Movement > 0)
        {
            int startMana = actor.Unit.Mana;
            OnExecute(actor, target);
            if (SpellType == SpellTypes.GlueBomb && actor.Unit.Mana != startMana) actor.Unit.GlueBombCooldown = 6;
            if ((actor.Unit.SingleUseSpells?.Contains(SpellType) ?? false) && actor.Unit.Mana != startMana)
            {
                actor.Unit.SingleUseSpells.Remove(SpellType);
                actor.Unit.UpdateSpells();
            }
            return true;
        }
        return false;
    }

    internal int ManaCost => IsWeaponAbility || IsSelfAbility ? 12 : SpellType == SpellTypes.Summon || SpellType == SpellTypes.MassValor || SpellType == SpellTypes.MassShield ? 48 : IsSummoning ? 32 :
        SpellType == SpellTypes.Valor || SpellType == SpellTypes.Shield ? 16 :
        Tier == 1 && this is DamageSpell ? 6 : Math.Max(16, 4 * (int)Math.Pow(2, Tier));


}

//May redo this with interfaces later on

class DamageSpell : Spell
{

    internal Func<Actor_Unit, Actor_Unit, int> Damage;
    internal DamageTypes DamageType = DamageTypes.Generic;
}

class StatusSpell : Spell
{
    internal Func<Actor_Unit, Actor_Unit, int> Duration;
    internal Func<Actor_Unit, Actor_Unit, float> Effect;
    internal Func<Actor_Unit, Actor_Unit, StatusEffect> ExpireEffect = null;
    internal StatusEffectType Type;
    internal bool Alraune = false;
}

//class MultiTargetSpell : Spell
//{
//    internal Range SecondRange;
//}
