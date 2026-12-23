// Modified for the VoreWar mercenary-company conversion.
// 2026-12-01: Use situational trainer skills in tactical decisions.
// 2026-12-01: Keep Rock Slugs focused on nearby opponents.
// 2026-11-30: Limit repeated carrier retreat reactions and price risky pursuit against its payoff.
// 2026-11-30: Use Called Shot on selected low-accuracy shots and reserve Push for protecting allies.
// 2026-11-30: Evaluate Push and Called Shot as weapon attacks.
// 2026-11-29: Evaluate caster-centered group buffs and ranged protection.
// 2026-11-29: Respect melee disruption of spells and advance with a stronger melee weapon.
// 2026-11-29: Prioritize plausible finishes and swallowing downed opponents.
// 2026-11-29: Prioritize securing live prey immediately and defend in place when no safer move exists.
// 2026-11-30: Complete planned melee pounces and avoid treating failed pounces as actions.
// 2026-11-30: Classify natural casters as support during opening coordination.
// 2026-11-28: Coordinate early formation movement and prioritize prey-carrier protection and rescue.
// 2026-11-28: Reserve pounce for ranged or magic threats while any remain.
// 2026-11-28: Avoid ranged attacks from positions adjacent to enemies.
// 2026-11-27: Avoid rewarding needless movement beside an already adjacent target.
// 2026-11-23: Skip exhausted shared summons when choosing AI actions.
// 2026-11-21: Evaluate target-specific spell damage in editor-only balance trials.
// 2026-11-12: Prioritize available summons and avoid stacking magic buffs and debuffs.
// 2026-11-06: Consider available spell alternatives and valid ally targets (spec 40C).
// Modified for the VoreWar mercenary-company conversion.
// 2026-11-05: Use the shared downed-prey capacity rule in prey selection and cleanup planning.
// See CHANGES.md and License.txt for GPL-3.0 terms.
// Modified for the VoreWar mercenary-company conversion.
// 2026-11-04: Account for equipment armor in tactical previews and planning (spec 34 slice 4).
// 2026-11-04: Correct caster targeting and share side-effect-free spell damage estimates (spec 34 slice 1).
// 2026-10-30: 04B2: Replace retreat flavor with a functional objective notice.
// 2026-10-31: Retire obsolete Resurrection AI action and planning calls (spec 05A3B9).
// 2026-10-31: Retire obsolete Reanimate and Bind actions/planning (spec 05A3B12).
// 2026-11-01: Keep downed opponents off direct attack lists; retain consumption cleanup and normal battle AI (spec 10).
// 2026-11-02: Restore vore terminology in the existing tactical retreat log (Options feedback).
// 2026-11-03: Remove permanently retired identity branches/entries while preserving shared behavior (spec 21).
// See CHANGES.md for the fork change record and License.txt for GPL-3.0 terms.
// 2026-11-03: Implement four active stats and agreed combat rules (spec 29).
// 2026-11-04: Reassess reaction-aware routes, same-turn charges and interrupted movement actions (spec 30).
// 2026-11-04: Preserve the final AP for reachable melee attacks and execute completed plans before ranged replanning (spec 30 feedback).
// 2026-11-09: Share combat choice scoring, guard zero-damage targeting and remove unused predator scan (tactical AI review).
// 2026-11-09: Add distance-aware spell choices and safer long-range positioning (tactical AI follow-up).
// 2026-11-09: Keep route-risk and movement-cost values in scope for spell and vore plan scoring (integrity review).
using OdinSerializer;
using System;
using System.Collections.Generic;
using System.Linq;
using static UnityEngine.UI.CanvasScaler;


public abstract class TacticalAI : ITacticalAI
{
    private sealed class CombatPosition
    {
        internal Vec2i Tile;
        internal List<PathNode> Route;
        internal int Cost;
        internal float OpportunityRisk;
    }

    private sealed class CombatPlan
    {
        internal Actor_Unit Target;
        internal CombatPosition Position;
        internal Spell Spell;
        internal bool Ranged;
        internal bool Vore;
        internal float Score;
    }


    public class RetreatConditions
    {
        [OdinSerialize]
        protected internal float MinPowerRatio;
        [OdinSerialize]
        protected internal int targetsEaten;
        [OdinSerialize]
        protected internal float acceptableLossRatio;

        public RetreatConditions(float minPowerRatio, int targetsEaten, float lossRatio = 0f)
        {
            MinPowerRatio = minPowerRatio;
            this.targetsEaten = targetsEaten;
            this.acceptableLossRatio = lossRatio;
        }
    }

    protected class PotentialTarget
    {
        internal Actor_Unit actor;
        internal float chance;
        internal int distance;
        internal float utility;

        public PotentialTarget(Actor_Unit actor, float chance, int distance, int damage, float setUtility = 0)
        {
            this.actor = actor;
            this.chance = chance;
            this.distance = distance;
            if (setUtility != 0)
                utility = setUtility;
            else
                utility = damage <= 0 ? 0 : chance / Math.Max(actor.Unit.Health / (float)damage, 1f);
        }
    }

    protected bool onlySurrenderedEnemies;
    protected bool onlyForeignTroopsLeft;

    protected bool didAction;
    protected bool foundPath;
    [OdinSerialize]
    protected List<Actor_Unit> actors;
    [OdinSerialize]
    protected int enemySide;
    [OdinSerialize]
    protected readonly TacticalTileType[,] tiles;
    [OdinSerialize]
    protected readonly int AISide;
    [OdinSerialize]
    protected int targetsEaten;
    [OdinSerialize]
    public RetreatConditions retreatPlan;
    [OdinSerialize]
    protected bool retreating;
    [OdinSerialize]
    protected readonly bool defendingVillage;
    [OdinSerialize]
    protected int currentTurn = 0;
    [OdinSerialize]
    public bool foreignTurn;

    bool ITacticalAI.ForeignTurn
    {
        get
        {
            return foreignTurn;
        }
        set => foreignTurn = value;
    }

    protected AIPlottedPath path;


    RetreatConditions ITacticalAI.RetreatPlan
    {
        get { return retreatPlan; }
        set
        {
            retreatPlan = value;
        }
    }

    public TacticalAI(List<Actor_Unit> actors, TacticalTileType[,] tiles, int AISide, bool defendingVillage = false)
    {
        this.AISide = AISide;
        this.tiles = tiles;
        this.actors = actors;
        this.defendingVillage = defendingVillage;
        enemySide = State.GameManager.TacticalMode.GetAttackerSide() == AISide ? State.GameManager.TacticalMode.GetDefenderSide() : State.GameManager.TacticalMode.GetAttackerSide();
    }
    public void TurnAI()
    {
        if (actors == null)
            actors = TacticalUtilities.Units;
        path = null;
        var actorsThatMatter = actors.Where(a => a.Targetable && a.Unit.IsDead == false && a.Surrendered == false && a.Unit.Side == AISide);
        onlyForeignTroopsLeft = actorsThatMatter.All(a => TacticalUtilities.GetMindControlSide(a.Unit) == -1 && TacticalUtilities.GetPreferredSide(a.Unit, enemySide, AISide) == enemySide);
        onlySurrenderedEnemies = actors.Where(s => s.Unit.Side != AISide && s.Unit.IsDead == false && s.Surrendered == false && !s.Fled).Any() == false;

        if (retreatPlan != null && currentTurn >= 4)
        {
            if (currentTurn >= 8 && retreatPlan.targetsEaten > 0 && retreatPlan.targetsEaten <= targetsEaten && onlySurrenderedEnemies == false)
            {
                if (retreating == false)
                {
                    State.GameManager.TacticalMode.Log.RegisterMiscellaneous($"<color=orange>{(actors[0].Unit.Side == AISide ? "Attackers" : "Defenders")} are retreating (vore objective met)</color>");
                }
                retreating = true;
            }
            else if (retreatPlan.MinPowerRatio > 0.0001)
            {
                double friendlyPower = StrategicUtilities.ArmyPower(actors.Where(s => s.Unit.Side == AISide && s.Unit.IsDead == false && s.Surrendered == false).Select(s => s.Unit).ToList());
                double enemyPower = StrategicUtilities.ArmyPower(actors.Where(s => s.Unit.Side != AISide && s.Unit.IsDead == false && s.Surrendered == false).Select(s => s.Unit).ToList());

                if (defendingVillage)
                    friendlyPower *= 2;

                if ((enemyPower > 0) && (friendlyPower / enemyPower) < retreatPlan.MinPowerRatio)
                {
                    if (retreating == false)
                    {
                        State.GameManager.TacticalMode.Log.RegisterMiscellaneous($"<color=orange>{(actors[0].Unit.Side == AISide ? "Attackers" : "Defenders")} are now fleeing because they are significantly outmatched</color>");
                    }
                    retreating = true;
                }
                else
                {
                    if (retreating && (enemyPower > 0) && (friendlyPower / enemyPower) > 1.2f * retreatPlan.MinPowerRatio && !onlyForeignTroopsLeft)
                    {
                        State.GameManager.TacticalMode.Log.RegisterMiscellaneous($"<color=orange>{(actors[0].Unit.Side == AISide ? "Attackers" : "Defenders")} are no longer fleeing</color>");
                        retreating = false;
                    }
                }
            }
            else if (retreatPlan.acceptableLossRatio > 0.0001) // Made because it somewhat considers how the battle is developing instead of just a snapshot metric
            {
                bool aIisAttacker = actors[0].Unit.Side == AISide;

                var friendlies = actors.Where(s => s.Unit.Side == AISide && s.Unit.IsDead == false && s.Surrendered == false).Select(s => s.Unit).ToList();
                var enemies = actors.Where(s => s.Unit.Side != AISide && s.Unit.IsDead == false && s.Surrendered == false).Select(s => s.Unit).ToList();

                double friendlyPower = 0d;
                double enemyPower = 0d;

                actors.ForEach(actor =>
                {
                    if (AISide == actor.Unit.Side)
                    {
                        friendlyPower += actor.Unit.HealthPct * StrategicUtilities.ArmyPower(new List<Unit> { actor.Unit });  // More accurately than an average health pct, this correctly considers health loss on fodder units as less important
                    }
                    else
                    {
                        enemyPower += actor.Unit.HealthPct * StrategicUtilities.ArmyPower(new List<Unit> { actor.Unit });
                    }
                });

                double friendLoss;
                double enemyLoss;

                // This fails to accurately consider units that already started with less than full health, but I find that worth it in exchange for recognizing the peril in having many half digested and wounded units
                // Also viable retreat plan for 1 man armies and somesuch 
                // (Would go great with dragon monster packs, now that I think about it) (((they lowkey need their own AI where the kobolds serve and rub them and the dragons sometimes devour them for heals OwO)))
                if (aIisAttacker)
                {
                    enemyLoss = State.GameManager.TacticalMode.StartingDefenderPower - enemyPower * enemies.Count;
                    friendLoss = State.GameManager.TacticalMode.StartingAttackerPower - friendlyPower * friendlies.Count;
                }
                else
                {
                    friendLoss = State.GameManager.TacticalMode.StartingDefenderPower - friendlyPower * friendlies.Count;
                    enemyLoss = State.GameManager.TacticalMode.StartingAttackerPower - enemyPower * enemies.Count;
                }

                if ((enemyLoss > 0) && (friendLoss / enemyLoss) > retreatPlan.acceptableLossRatio || (enemyLoss <= 0 && friendLoss > 0))
                {
                    if (retreating == false)
                    {
                        State.GameManager.TacticalMode.Log.RegisterMiscellaneous($"<color=orange>{(aIisAttacker ? "Attackers" : "Defenders")} are now fleeing because the battle isn't developing favorably enough</color>");
                    }
                    retreating = true;
                }
                else
                {
                    if (retreating && (enemyLoss > 0) && (friendLoss / enemyLoss) < 0.8f * retreatPlan.acceptableLossRatio && !onlyForeignTroopsLeft)
                    {
                        State.GameManager.TacticalMode.Log.RegisterMiscellaneous($"<color=orange>{(aIisAttacker ? "Attackers" : "Defenders")} are no longer fleeing</color>");
                        retreating = false;
                    }
                }
            }
        }
    }

    public virtual bool RunAI()
    {
        if (actors == null)
            actors = TacticalUtilities.Units;
        if (currentTurn != State.GameManager.TacticalMode.currentTurn)
        {
            TurnAI();
            currentTurn = State.GameManager.TacticalMode.currentTurn;
        }
        if (path != null && !OpportunityAttacks.CanAct(path.Actor)) path = null;
        // During the opening, let the frontline establish its position before support moves.
        // A unit already following a planned path must finish that path first.
        IEnumerable<Actor_Unit> turnOrder = path != null ? actors.OrderBy(a => a == path.Actor ? 0 : 1) :
            currentTurn <= 2 ? actors.OrderBy(a => a == null || a.Unit == null || a.Unit.Side != AISide ? 2 : IsFrontline(a) ? 0 : 1) :
            actors.AsEnumerable();
        foreach (Actor_Unit actor in turnOrder)
        {
            if (actor.Unit.Side == AISide && !OpportunityAttacks.CanAct(actor))
            {
                actor.ClearMovement();
                continue;
            }
            if (State.World.IsNight)
            {
                int unitSightRange = Config.DefualtTacticalSightRange + actor.Unit.TraitBoosts.SightRangeBoost;
                foreach (var seenUnit in TacticalUtilities.UnitsWithinTiles(actor.Position, unitSightRange).Where(s => TacticalUtilities.TreatAsHostile(actor, s)))
                {
                    seenUnit.InSight = true;
                }
            }
            if (actor.Targetable == true && actor.Unit.Side == AISide && (foreignTurn ? !TacticalUtilities.IsUnitControlledByPlayer(actor.Unit) : true) && actor.Movement > 0)
            {
                if (TacticalUtilities.IsUnitControlledByPlayer(actor.Unit) && State.GameManager.TacticalMode.RunningFriendlyAI == false && !State.GameManager.TacticalMode.IgnorePseudo && !State.GameManager.TacticalMode.turboMode)
                {
                    if (State.GameManager.TacticalMode.SkipPseudo)
                    {
                        actor.Movement = 0;
                        return true;
                    }
                    State.GameManager.TacticalMode.PseudoTurn = true;
                    State.GameManager.TacticalMode.StatusUI.EndTurn.interactable = true;
                    return true;
                }
                State.GameManager.TacticalMode.PseudoTurn = false;
                if (path != null && path.Actor == actor)
                {
                    if (retreating && actor.Movement == 1 && TacticalUtilities.TileContainsMoreThanOneUnit(actor.Position.x, actor.Position.y) == false)
                    {
                        FightWithoutMoving(actor);
                        if (actor.Movement == 0)
                            return true;
                    }
                    if (path.Path.Count == 0)
                    {
                        path.Action?.Invoke();
                        if (path.Action == null)
                            actor.Movement = 0;
                        path = null;
                        continue;
                    }
                    Vec2i newLoc = new Vec2i(path.Path[0].X, path.Path[0].Y);
                    if (!retreating && ShouldWaitForSupport(actor, newLoc))
                    {
                        path = null; actor.Movement = 0; return true;
                    }
                    if (actor.Movement == 1 && TacticalUtilities.OpenTile(newLoc.x, newLoc.y, actor) == false)
                    {
                        actor.Movement = 0;
                        return true;
                    }

                    // Reassess the remaining route after every step/reaction. Never
                    // execute a destination action just because movement was blocked.
                    if (!State.GameManager.TacticalMode.Opportunities.Busy && path.CarrierRetreat &&
                        actor.OpportunityAttacksSinceSwallow > 0 && OpportunityAttacks.RouteHasReaction(actor, path.Path))
                    {
                        path = null; didAction = false; FightWithoutMoving(actor); actor.Movement = 0; return true;
                    }
                    if (!State.GameManager.TacticalMode.Opportunities.Busy && !retreating &&
                        !(path.HazardEscape ? HazardEscapeAllowed(actor, path.Path) :
                            path.AllowsAIRouteRisk ? OpportunityAttacks.AIRouteRiskAllowed(actor, path.Path, path.MaximumAIRouteRisk) :
                            OpportunityAttacks.RouteAllowed(actor, path.Path, path.ChargeTarget)))
                    {
                        path = null;
                        return true;
                    }
                    if (actor.MoveTo(newLoc, tiles, (State.GameManager.TacticalMode.RunningFriendlyAI ? Config.TacticalFriendlyAIMovementDelay : Config.TacticalAIMovementDelay)) == false)
                    {
                        if (State.GameManager.TacticalMode.Opportunities.Busy) return true;
                        path = null;
                        return true;
                    }
                    path.Path.RemoveAt(0);
                    if (path.Path.Count == 0 || actor.Movement == 0)
                    {
                        if (path.Path.Count == 0 && actor.Movement > 0 && OpportunityAttacks.CanAct(actor)) path.Action?.Invoke();
                        if (path.Action == null)
                            actor.Movement = 0;
                        path = null;
                    }
                    else if (actor.Movement == 1 && IsRanged(actor) && TacticalUtilities.TileContainsMoreThanOneUnit(actor.Position.x, actor.Position.y) == false)
                    {
                        path = null;
                    }
                    return true;
                }
                else
                {
                    if (onlyForeignTroopsLeft)
                        HandleLeftoverForeigns(actor);
                    if (!retreating && TryLeaveHazard(actor)) return true;
                    if (!retreating && TryTrainerSelfAbility(actor)) return true;
                    if (!retreating && TryProtectOwnPrey(actor)) return true;
                    if (!retreating && actors.Any(target => HoldsAlly(actor, target)) && TryChooseCombatPlan(actor)) return true;
                    if (!retreating && TryPrioritySummon(actor)) return true;
                    if (!retreating && actor.Unit.Race != Race.RockSlugs && this is StandardTacticalAI && TryOpportunityCharge(actor)) return true;
                    GetNewOrder(actor);
                    return true; 
                }
            }
        }

        return false;
    }

    protected abstract void GetNewOrder(Actor_Unit actor);

    protected virtual int CheckActionEconomyOfActorFromPositionWithAP(Actor_Unit actor, Vec2i position, int ap)
    {
        int apRequired = -1;
        if (actor.Unit.GetStatusEffect(StatusEffectType.Temptation) != null)
        {
            apRequired = CheckForceFeed(actor, position, ap);
            if (apRequired > 0)
                return ap - apRequired;
        }
        if (actor.Unit.HasTrait(Traits.Pounce) && ap >= 2)
        {
            apRequired = CheckVorePounce(actor, position, ap);
            if (apRequired > 0)
                return ap - apRequired;
        }
        apRequired = CheckPred(actor, position, ap);
        if (apRequired > 0)
            return ap - apRequired;




        if (State.Rand.Next(2) == 0 || actor.Unit.HasWeapon == false)
            apRequired = CheckSpells(actor, position, ap);
        if (apRequired > 0)
            return ap - apRequired;

        if (actor.Unit.HasTrait(Traits.Pounce) && ap >= 2)
        {
            apRequired = CheckMeleePounce(actor, position, ap);
            if (apRequired > 0)
                return ap - apRequired;
        }
        if (IsRanged(actor))
            apRequired = CheckRanged(actor, position, ap);
        else
            apRequired = CheckMelee(actor, position, ap);
        if (apRequired > 0)
            return ap - apRequired;
        // Everything else is less important than belly rubs.
        return ap;
    }

    protected virtual int CheckForceFeed(Actor_Unit actor, Vec2i position, int ap)
    {
        StatusEffect temptation = actor.Unit.GetStatusEffect(StatusEffectType.Temptation);
        List<PotentialTarget> targets = new List<PotentialTarget>();

        foreach (Actor_Unit unit in actors)
        {
            if (unit.Targetable == true && unit.Unit.Predator && unit.Unit.FixedSide == temptation.Strength && TacticalUtilities.GetMindControlSide(unit.Unit) == -1 && !unit.Surrendered)
            {
                int distance = unit.Position.GetNumberOfMovesDistance(position);
                if (distance < ap)
                {
                    if (distance > 1 && TacticalUtilities.FreeSpaceAroundTarget(unit.Position, actor) == false)
                        continue;
                targets.Add(new PotentialTarget(unit, 100, distance, 4, -distance));
                }

            }
        }
        targets = targets.OrderByDescending(t => t.utility).ToList();

        if (!targets.Any())
            return -1;
        Actor_Unit reserveTarget = targets[0].actor;
        while (targets.Any())
        {
            if (targets[0].distance < 2)
            {
                return 1;
            }
            else
            {
                if (targets[0].actor.Position.GetNumberOfMovesDistance(position) < ap) //discard the clearly impossible
                {
                    int distance = CheckMoveTo(actor, position, targets[0].actor.Position, 1, ap);
                    if (distance < ap && distance >= 0)
                        return distance + 1;
                }
            }
            targets.RemoveAt(0);
        }

        return -1;
    }

    protected virtual void RunForceFeed(Actor_Unit actor)
    {
        StatusEffect temptation = actor.Unit.GetStatusEffect(StatusEffectType.Temptation);
        List<PotentialTarget> targets = new List<PotentialTarget>();

        foreach (Actor_Unit unit in actors)
        {
            if (unit.Targetable == true && unit.Unit.Predator && unit.Unit.FixedSide == temptation.Strength && TacticalUtilities.GetMindControlSide(unit.Unit) == -1 && !unit.Surrendered)
            {
                int distance = unit.Position.GetNumberOfMovesDistance(actor.Position);
                if (distance < actor.Movement)
                {
                    if (distance > 1 && TacticalUtilities.FreeSpaceAroundTarget(unit.Position, actor) == false)
                        continue;
                    targets.Add(new PotentialTarget(unit, 100, distance, 4, -distance));
                }

            }
        }
        targets = targets.OrderByDescending(t => t.utility).ToList();

        if (!targets.Any())
            return;
        Actor_Unit reserveTarget = targets[0].actor;
        while (targets.Any())
        {
            if (targets[0].distance < 2)
            {
                TacticalUtilities.ForceFeed(actor, targets[0].actor);
                didAction = true;
                break;
            }
            else
            {
                if (targets[0].actor.Position.GetNumberOfMovesDistance(actor.Position) < actor.Movement) //discard the clearly impossible
                {
                    MoveToAndAction(actor, targets[0].actor.Position, 1, actor.Movement, () => TacticalUtilities.ForceFeed(actor, targets[0].actor));
                    if (foundPath && path.Path.Count() < actor.Movement)
                        return;
                }
            }
            targets.RemoveAt(0);
        }
        if (didAction == false)
        {
            if (reserveTarget != null)
            {
                //Get as close to the target as you can if you can't reach it
                MoveToAndAction(actor, reserveTarget.Position, -1, 999, null);
                if (foundPath)
                    return;
                RandomWalkAndEndTurn(actor);
            }
            else
            {
                RandomWalkAndEndTurn(actor);
            }
        }
    }

    protected virtual int CheckVorePounce(Actor_Unit actor, Vec2i position, int ap)
    {
        if (!actor.Unit.Predator)
            return -1;
        List<PotentialTarget> targets = GetListOfPotentialVorePouncePrey(actor, position, ap);
        if (!targets.Any())
            return -1;
        Actor_Unit reserveTarget = targets[0].actor;
        while (targets.Any())
        {
            if (targets[0].distance == 1)
            {
                return 1;
            }
            if (targets[0].distance <= 4 && targets[0].distance > 1)
            {
                if (ap >= 2)
                {
                    return 2;
                }
            }
            int distance = CheckMoveTo(actor, position, targets[0].actor.Position, 4, 2 + ap);
            if (distance + 1 < ap && distance >= 0)
                return distance + 2;
            targets.RemoveAt(0);
        }
        return -1;
    }

    protected virtual void RunBellyRub(Actor_Unit actor, int spareAP)
    {
        int cost = Math.Max(1, actor.MaxMovement() / 3);
        List<PotentialTarget> targets = GetListOfPotentialRubTargets(actor, actor.Position, spareAP);

        if (!targets.Any())
        {
            return;
        }


        // no looping for now, due to gameplay concerns
        //while (spareAP > 0)
        //{
        while (targets.Any())
        {
            if (targets[0].distance < 2)
            {
                int before = actor.Movement;
                actor.BellyRub(targets[0].actor);
                if (actor.Movement == before) // The issue that caused this was fixed, so it's now a failsafe that should never actually run.
                {
                    targets.RemoveAt(0);
                    continue;
                }
                didAction = true;
                return;
                //spareAP -= cost;
                //targets.RemoveAt(0);
                //break;
            }
            else
            {
                // at this point we know that we have enough ap for both the distance to an enemy and doing something useful, AND for the distance to an ally and bellyrub, from where we stand. 
                // But could they still reach an enemy after changing position to be adjacent to ally?
                var rubPath = TacticalPathfinder.GetPath(actor.Position, targets[0].actor.Position, 1, actor, spareAP);
                if (rubPath != null && rubPath.Count > 0)
                {
                    PathNode destination = rubPath.Last();
                    var nextToAlly = new Vec2i(destination.X, destination.Y);
                    if (CheckActionEconomyOfActorFromPositionWithAP(actor, nextToAlly, actor.Movement - (rubPath.Count + cost)) >= 0)
                    {
                        MoveToAndAction(actor, nextToAlly, 0, spareAP, () => actor.BellyRub(targets[0].actor));
                        return;
                    }

                }

            }
            targets.RemoveAt(0);
        }
        return;
        //}
    }

    protected virtual List<PotentialTarget> GetListOfPotentialRubTargets(Actor_Unit actor, Vec2i position, int moves)
    {
        List<PotentialTarget> targets = new List<PotentialTarget>();

        foreach (Actor_Unit unit in actors)
        {
            if (unit.Targetable == true && unit.Unit.Predator && !TacticalUtilities.TreatAsHostile(actor, unit) && TacticalUtilities.GetMindControlSide(unit.Unit) == -1 && !unit.Surrendered && unit.PredatorComponent?.PreyCount > 0 && !unit.ReceivedRub) // includes self
            {
                int distance = unit.Position.GetNumberOfMovesDistance(position);
                if (distance - 1 + (Math.Max(1, actor.MaxMovement() / 3)) <= moves)
                {
                    if (distance > 1 && TacticalUtilities.FreeSpaceAroundTarget(unit.Position, actor) == false)
                        continue;
                    if (unit.PredatorComponent.CanFeed() || unit.PredatorComponent.CanFeedCum())
                        continue;
                    targets.Add(new PotentialTarget(unit, 100, distance, 4, 100 - (unit == actor ? 100 - unit.Unit.HealthPct + 10 : 100 - unit.Unit.HealthPct))); // self is weighted a little lower than the rest
                }

            }
        }
        return targets.OrderByDescending(t => t.utility).ToList();
    }

    protected virtual void FightWithoutMoving(Actor_Unit actor)
    {
        List<PotentialTarget> targets;
        if (actor.Unit.Predator)
        {
            targets = GetListOfPotentialPrey(actor, false, actor.Position, actor.Movement);
            while (targets.Any())
            {
                if (targets[0].distance < 2)
                {
                    if (actor.PredatorComponent.UsePreferredVore(targets[0].actor))
                        targetsEaten++;
                    didAction = true;
                    break;
                }
                targets.RemoveAt(0);
            }
        }
        if (didAction == false && IsRanged(actor))
        {
            targets = GetListOfPotentialRangedTargets(actor, actor.Position);
            while (targets.Any())
            {
                if (targets[0].distance <= actor.BestRanged.Range && targets[0].distance > 1)
                {
                    UseRangedAttack(actor, targets[0].actor);
                    didAction = true;
                    break;
                }
                targets.RemoveAt(0);
            }
        }
        if (didAction == false)
        {
            targets = GetListOfPotentialMeleeTargets(actor, actor.Position, actor.Movement);
            while (targets.Any())
            {
                if (targets[0].distance < 2)
                {
                    actor.Attack(targets[0].actor, false);
                    didAction = true;
                    return;
                }
                targets.RemoveAt(0);
            }
        }
    }

    protected virtual int CheckPred(Actor_Unit actor, Vec2i position, int ap, bool anyDistance = false)
    {
        int distance = -1;
        if (!actor.Unit.Predator)
            return -1;
        List<PotentialTarget> targets = GetListOfPotentialPrey(actor, anyDistance, position, ap);
        if (!targets.Any())
            return -1;

        while (targets.Any())
        {
            if (targets[0].distance < 2)
            {
                return 1;
            }
            else
            {
                if (actor.Unit.HasTrait(Traits.RangedVore))
                {
                    distance = CheckMoveTo(actor, position, targets[0].actor.Position, 1, ap);
                    if (distance < ap && distance >= 0)
                        return distance + 1;
                    distance = CheckMoveTo(actor, position, targets[0].actor.Position, 4, ap);
                    if (distance < ap && distance >= 0)
                        return distance + 1;
                }
                else
                    distance = CheckMoveTo(actor, position, targets[0].actor.Position, 1, ap);
                if (distance < ap && distance >= 0)
                    return distance + 1;
            }
            targets.RemoveAt(0);
        }
        return -1;
    }

    protected virtual void RunPred(Actor_Unit actor, bool anyDistance = false)
    {

        if (actor.Unit.Predator == false)
            return;
        List<PotentialTarget> targets = GetListOfPotentialPrey(actor, anyDistance, actor.Position, actor.Movement);
        if (!targets.Any())
            return;

        while (targets.Any())
        {
            if (targets[0].distance < 2)
            {
                if (actor.PredatorComponent.UsePreferredVore(targets[0].actor))
                    targetsEaten++;
                didAction = true;
                break;
            }
            else
            {
                if (actor.Unit.HasTrait(Traits.RangedVore))
                {
                    MoveToAndAction(actor, targets[0].actor.Position, 1, 999, () =>
                    {
                        if (actor.PredatorComponent.UsePreferredVore(targets[0].actor))
                            targetsEaten++;
                    }); //If anydistance is off, this will already be limited to the units move radius
                    if (foundPath && path.Path.Count() < actor.Movement)
                        break;
                    MoveToAndAction(actor, targets[0].actor.Position, 4, 999, () =>
                    {
                        if (actor.PredatorComponent.UsePreferredVore(targets[0].actor))
                            targetsEaten++;
                    }); //If anydistance is off, this will already be limited to the units move radius                                      
                }
                else
                    MoveToAndAction(actor, targets[0].actor.Position, 1, 999, () =>
                    {
                        if (actor.PredatorComponent.UsePreferredVore(targets[0].actor))
                            targetsEaten++;
                    }); //If anydistance is off, this will already be limited to the units move radius
                if (foundPath && path.Path.Count() < actor.Movement)
                {
                    break;
                }
                else
                {
                    if (anyDistance)
                        break;
                    //If you can't get there in one turn, discard it
                    foundPath = false;
                    path = null;
                }
            }
            targets.RemoveAt(0);
        }
    }

    protected virtual List<PotentialTarget> GetListOfPotentialPrey(Actor_Unit actor, bool anyDistance, Vec2i position, int movement,
        float minimumChance = 0f, bool includeAllAdjacent = false)
    {
        List<PotentialTarget> targets = new List<PotentialTarget>();
        if (State.GameManager.TacticalMode.IsOnlyOneSideVisible() && actor.Unit.IsInfiltratingSide(AISide)) // should prevent aggressive action while within a foreign army when the battle is basically over
            return targets;
        //check if we have at least 1 unit of capacity free
        float cap = actor.PredatorComponent.FreeCap();
        if (cap >= 1 || actor.PredatorComponent.PreyCount == 0)
        {
            foreach (Actor_Unit unit in actors)
            {

                if (unit.Targetable && (unit.InSight || !State.World.IsNight) && (TacticalUtilities.TreatAsHostile(actor, unit) || (unit.Unit.GetStatusEffect(StatusEffectType.Hypnotized)?.Duration < 3 && unit != actor)) && actor.PredatorComponent.HasCapacityFor(unit))
                {
                    int distance = unit.Position.GetNumberOfMovesDistance(position);
                    if (distance <= movement || anyDistance)
                    {
                        float chance = unit.GetDevourChance(actor, true);
                        bool normallyEligible = chance > .5f ||
                            (actor.Unit.HasTrait(Traits.Biter) && chance > .25f && actor.Unit.GetBestMelee().Damage > 2) ||
                            actor.Unit.HasTrait(Traits.VoreObsession);
                        if (unit.AIAvoidEat <= 0)
                        {
                            if (distance > 1 && TacticalUtilities.FreeSpaceAroundTarget(unit.Position, actor) == false)
                                continue;
                            if (unit.Unit.HasTrait(Traits.AcidImmunity)) //More interesting if mostly ignored
                                chance *= .5f;
                            if (normallyEligible || (minimumChance > 0f && chance >= minimumChance))
                                targets.Add(new PotentialTarget(unit, chance, distance, 4, chance));
                        }
                    }
                }
            }
            if (actor.Unit.Race == Race.RockSlugs)
            {
                var nearby = actors.Where(other => other != null && other.Unit != null && other.Targetable &&
                    !other.Unit.IsDead && !other.Fled && TacticalUtilities.TreatAsHostile(actor, other)).ToList();
                if (nearby.Count > 0)
                {
                    int nearest = nearby.Min(other => other.Position.GetNumberOfMovesDistance(position));
                    targets = targets.Where(target => target.distance == nearest).ToList();
                }
            }
            PotentialTarget primeTarget = targets.Where(t => t.distance < 2).OrderByDescending(s => s.chance).FirstOrDefault();
            if (primeTarget != null && !includeAllAdjacent)
                return new List<PotentialTarget>() { primeTarget };
            return targets.OrderByDescending(t => t.chance).ToList();
        }
        return targets;
    }

    bool IsFrontline(Actor_Unit actor)
    {
        return actor != null && TacticalUtilities.IsFrontline(actor.Unit);
    }

    bool HasLiveEnemyPrey(Actor_Unit carrier)
    {
        return carrier != null && carrier.Unit != null && carrier.PredatorComponent != null && carrier.PredatorComponent.PreyCount > 0 &&
            carrier.PredatorComponent.GetAllPrey().Any(prey => prey != null && prey.Actor != null && prey.Unit != null &&
                !prey.Unit.IsDead && TacticalUtilities.TreatAsHostile(carrier, prey.Actor));
    }

    bool HoldsAlly(Actor_Unit ally, Actor_Unit carrier)
    {
        return ally != null && carrier != null && carrier.Unit != null && carrier.Targetable && !carrier.Fled &&
            !carrier.Unit.IsDead && !carrier.Surrendered && carrier.PredatorComponent != null && carrier.PredatorComponent.PreyCount > 0 &&
            TacticalUtilities.TreatAsHostile(ally, carrier) && carrier.PredatorComponent.GetAllPrey().Any(prey =>
                prey != null && prey.Actor != null && prey.Unit != null && !prey.Unit.IsDead &&
                !TacticalUtilities.TreatAsHostile(ally, prey.Actor));
    }

    float RescueAndProtectionValue(Actor_Unit actor, Actor_Unit target)
    {
        if (HoldsAlly(actor, target)) return Math.Max(8f, target.Unit.MaxHealth * .6f);
        bool threatensCarrier = actors.Any(ally => ally != null && ally != target && ally.Unit != null && ally.Targetable &&
            !ally.Fled && !ally.Surrendered && !ally.Unit.IsDead && !TacticalUtilities.TreatAsHostile(actor, ally) &&
            HasLiveEnemyPrey(ally) && ally.Position.GetNumberOfMovesDistance(target.Position) <= 2);
        return threatensCarrier ? Math.Max(3f, target.Unit.MaxHealth * .2f) : 0f;
    }

    // Favour a credible one- or two-hit finish without treating a distant or
    // unlikely attack as guaranteed; route risks are still charged separately.
    float FinishingValue(Actor_Unit target, float expectedDamage)
    {
        if (target == null || target.Unit == null || expectedDamage <= 0 || target.Unit.Health <= 0) return 0;
        float hits = (target.Unit.Health + target.Unit.Barrier) / Math.Max(.1f, expectedDamage);
        if (hits <= 1.25f) return expectedDamage;
        if (hits <= 2.5f) return expectedDamage * .5f;
        return 0;
    }

    bool ShouldWaitForSupport(Actor_Unit actor, Vec2i next)
    {
        if (currentTurn > 2 || !IsFrontline(actor) || HasLiveEnemyPrey(actor) || path == null) return false;
        if (path.Action != null && path.Path.Sum(node => OpportunityAttacks.MoveCost(actor, node)) < actor.Movement) return false;
        var supports = actors.Where(ally => ally != null && ally != actor && ally.Unit != null && ally.Unit.Side == actor.Unit.Side &&
            ally.Targetable && !ally.Fled && !ally.Surrendered && !ally.Unit.IsDead && !IsFrontline(ally)).ToArray();
        if (supports.Length == 0) return false;
        int enemyDistance = actors.Where(enemy => enemy != null && enemy.Unit != null && enemy.Targetable && !enemy.Fled &&
            !enemy.Surrendered && !enemy.Unit.IsDead && TacticalUtilities.TreatAsHostile(actor, enemy))
            .Select(enemy => enemy.Position.GetNumberOfMovesDistance(actor.Position)).DefaultIfEmpty(99).Min();
        if (enemyDistance <= 2) return false;
        int currentGap = supports.Min(ally => ally.Position.GetNumberOfMovesDistance(actor.Position));
        int nextGap = supports.Min(ally => ally.Position.GetNumberOfMovesDistance(next));
        return nextGap > 3 && nextGap > currentGap;
    }

    float NearbyEnemyPressure(Actor_Unit actor, Vec2i position)
    {
        return actors.Where(enemy => OpportunityAttacks.CanAct(enemy) && TacticalUtilities.TreatAsHostile(actor, enemy))
            .Sum(enemy => { int distance = enemy.Position.GetNumberOfMovesDistance(position); return distance > 5 ? 0f : 1f / Math.Max(1, distance); });
    }

    bool TryProtectOwnPrey(Actor_Unit actor)
    {
        if (!HasLiveEnemyPrey(actor) || actor.Movement <= 0) return false;
        float initial = NearbyEnemyPressure(actor, actor.Position);
        // A carrier already beyond nearby threats should wait for digestion, not resume a charge.
        if (initial <= 0) { actor.Movement = 0; return true; }
        List<PathNode> best = null; float bestScore = 0, bestRisk = 0;
        foreach (var destination in TacticalUtilities.TilesWithinRange(actor.Position, actor.Movement))
        {
            if (destination.Matches(actor.Position) || !TacticalUtilities.OpenTile(destination, actor) ||
                TacticalPathfinder.IsBurning(destination.x, destination.y)) continue;
            var route = TacticalPathfinder.GetPath(actor.Position, destination, 0, actor, actor.Movement, avoidHazard: true);
            if (route == null || route.Count == 0) continue;
            if (actor.OpportunityAttacksSinceSwallow > 0 && OpportunityAttacks.RouteHasReaction(actor, route)) continue;
            int cost; float risk = OpportunityAttacks.AIRouteRisk(actor, actor.Position, route, out cost);
            if (cost > actor.Movement || risk >= Math.Max(1, actor.Unit.Health * .75f)) continue;
            float reduction = initial - NearbyEnemyPressure(actor, destination);
            float score = reduction * Math.Max(10, actor.Unit.MaxHealth * .8f) - risk * .5f - cost * .05f;
            if (reduction > .005f && score > bestScore) { bestScore = score; best = route; bestRisk = risk; }
        }
        if (best == null)
        {
            // If movement cannot improve safety, defend in place rather than advancing.
            didAction = false; FightWithoutMoving(actor); actor.Movement = 0; return true;
        }
        path = new AIPlottedPath { Actor = actor, Path = best, CarrierRetreat = true, AllowsAIRouteRisk = true, MaximumAIRouteRisk = bestRisk, Action = () => { } };
        foundPath = true; return true;
    }

    protected bool TryChooseCombatPlan(Actor_Unit actor)
    {
        if (actor == null || actor.Unit == null || actor.Movement <= 0 ||
            (State.GameManager.TacticalMode.IsOnlyOneSideVisible() && actor.Unit.IsInfiltratingSide(AISide)))
            return false;

        actor.UpdateBestWeapons();
        var liveTargets = actors.Where(target => target != null && target.Unit != null && target.Targetable &&
            !target.Unit.IsDead && !target.Surrendered && !target.Fled &&
            TacticalUtilities.TreatAsHostile(actor, target) && (target.InSight || !State.World.IsNight)).ToList();
        if (liveTargets.Count == 0)
            return false;

        if (actor.Unit.Race == Race.RockSlugs)
        {
            int closest = liveTargets.Min(target => target.Position.GetNumberOfMovesDistance(actor.Position));
            liveTargets = liveTargets.Where(target => target.Position.GetNumberOfMovesDistance(actor.Position) == closest).ToList();
        }

        float currentMeleeThreat = actor.BestRanged != null ? MeleeThreatAt(actor, actor.Position) : 0;
        int nearestEnemyDistance = liveTargets.Min(target => target.Position.GetNumberOfMovesDistance(actor.Position));
        int longestAttackRange = actor.BestRanged == null ? 0 : actor.BestRanged.Range;
        var availableSpells = (actor.Unit.UseableSpells ?? new List<Spell>())
            .Where(spell => spell != null && spell.AcceptibleTargets != null && !spell.IsRetired && !spell.IsConsumption && !spell.IsSelfAbility && spell.AvailableFor(actor) &&
                (spell.IsFree || actor.Unit.Mana >= spell.ManaCost))
            .ToList();
        longestAttackRange = Math.Max(longestAttackRange, availableSpells.OfType<DamageSpell>()
            .Where(spell => spell.OnExecute != null && spell.AcceptibleTargets.Contains(AbilityTargets.Enemy))
            .Select(spell => spell.Range.Max).DefaultIfEmpty(0).Max());
        int longRangeThreshold = Math.Max(4, longestAttackRange - 2);
        bool enemyIsAtLongRange = nearestEnemyDistance >= longRangeThreshold;

        var positions = new List<CombatPosition>
        {
            new CombatPosition { Tile = actor.Position, Route = new List<PathNode>(), Cost = 0, OpportunityRisk = 0 }
        };

        // Consider movement before an attack for every weapon setup, not only
        // ranged units already in danger. Movement is optional: the current tile
        // stays in the candidate set and movement must improve the attack choice.
        if (actor.Movement > 1 && liveTargets.Count > 0)
        {
            foreach (Vec2i destination in TacticalUtilities.TilesWithinRange(actor.Position, actor.Movement - 1))
            {
                if (destination.Matches(actor.Position) || !TacticalUtilities.OpenTile(destination, actor))
                    continue;

                List<PathNode> route = TacticalPathfinder.GetPath(actor.Position, destination, 0, actor,
                    actor.Movement - 1, avoidHazard: true);
                if (route == null || route.Count == 0)
                    continue;

                int cost = route.Sum(node => OpportunityAttacks.MoveCost(actor, node));
                if (cost <= 0 || cost >= actor.Movement)
                    continue;

                int riskCost;
                float risk = OpportunityAttacks.AIRouteRisk(actor, actor.Position, route, out riskCost);
                if (riskCost != cost || (risk > 0 && risk >= actor.Unit.Health * .25f))
                    continue;

                positions.Add(new CombatPosition
                {
                    Tile = destination,
                    Route = route,
                    Cost = cost,
                    OpportunityRisk = risk
                });
            }
        }

        CombatPlan best = null;
        CombatPlan bestDamage = null;
        CombatPlan bestBuff = null;
        CombatPlan bestRangedBuff = null;
        CombatPlan bestDebuff = null;
        foreach (CombatPosition position in positions)
        {
            float positionMeleeThreat = position.Cost == 0 ? currentMeleeThreat : MeleeThreatAt(actor, position.Tile);
            float movementCostPenalty = position.Cost * .05f;
            float routeRisk = position.OpportunityRisk;
            foreach (Actor_Unit target in liveTargets)
            {
                int distance = target.Position.GetNumberOfMovesDistance(position.Tile);

                if (actor.BestMelee != null && distance == 1)
                {
                    float attackValue = OpportunityAttacks.ExpectedWeaponDamage(actor, target, false, false, distance);
                    bool chargingPriority = OpportunityAttacks.IsPriorityTarget(target) &&
                        actor.Position.GetNumberOfMovesDistance(target.Position) > 1;
                    float score = position.Cost == 0 ? attackValue :
                        attackValue * (chargingPriority ? 1.75f : 1f) - routeRisk - movementCostPenalty;
                    score += RescueAndProtectionValue(actor, target) + FinishingValue(target, attackValue);
                    if (routeRisk <= attackValue)
                    {
                        ConsiderPlan(ref best, target, position, false, false, score);
                        ConsiderPlan(ref bestDamage, target, position, false, false, score);
                    }
                }

                if (actor.BestRanged != null && !OpportunityAttacks.HasAdjacentEnemy(actor, position.Tile) && distance > 0 && distance <= actor.BestRanged.Range &&
                    (distance > 1 || actor.BestRanged.Omni))
                {
                    float attackValue = OpportunityAttacks.ExpectedWeaponDamage(actor, target, true, false, distance);
                    float spacingGain = position.Cost == 0 ? 0 :
                        Math.Max(0, currentMeleeThreat - positionMeleeThreat) * .65f;
                    int currentTargetDistance = target.Position.GetNumberOfMovesDistance(actor.Position);
                    float rangePreference = position.Cost == 0 ? 0 :
                        Math.Max(0, Math.Min(distance, actor.BestRanged.Range) - Math.Min(currentTargetDistance, actor.BestRanged.Range)) * .35f;
                    if (position.Cost > 0 && HasEquippedMeleeWeapon(actor) && distance < currentTargetDistance &&
                        OpportunityAttacks.ExpectedWeaponDamage(actor, target, false, false, 1) > attackValue)
                        rangePreference += Math.Min(currentTargetDistance - distance, position.Cost) * attackValue * .35f;
                    float score = attackValue + spacingGain + rangePreference - routeRisk - movementCostPenalty + RescueAndProtectionValue(actor, target) + FinishingValue(target, attackValue);
                    if (routeRisk <= attackValue)
                    {
                        ConsiderPlan(ref best, target, position, true, false, score);
                        ConsiderPlan(ref bestDamage, target, position, true, false, score);
                    }
                }
            }

            foreach (Spell spell in availableSpells)
            {
                if (routeRisk > 0 && !(spell is DamageSpell)) continue;
                if (!spell.CanCastFrom(actor, position.Tile)) continue;
                if (spell.IsWeaponAbility)
                {
                    // Called Shot upgrades an already selected shot during execution; it must
                    // not change target or route selection merely because it is available.
                    if (spell.IsRangedWeaponAbility || position.Cost != 0) continue;
                    foreach (Actor_Unit target in liveTargets)
                    {
                        int distance = target.Position.GetNumberOfMovesDistance(position.Tile);
                        if (spell.SpellType == SpellTypes.GutPunch)
                        {
                            if (distance == 1 && HoldsAlly(actor, target))
                            {
                                float rescueScore = OpportunityAttacks.ExpectedWeaponDamage(actor, target, false, false, 1) * .8f + target.Unit.MaxHealth * .75f;
                                ConsiderPlan(ref best, target, position, false, false, rescueScore, spell);
                                ConsiderPlan(ref bestDamage, target, position, false, false, rescueScore, spell);
                            }
                            continue;
                        }
                        if (distance != 1 || !PushProtectsAlly(actor, target)) continue;
                        float expected = OpportunityAttacks.ExpectedWeaponDamage(actor, target, false, false, distance);
                        float score = expected * .75f + Math.Max(3f, target.Unit.MaxHealth * .2f) + RescueAndProtectionValue(actor, target);
                        ConsiderPlan(ref best, target, position, false, false, score, spell);
                        ConsiderPlan(ref bestDamage, target, position, false, false, score, spell);
                    }
                    continue;
                }
                if (spell.SpellType == SpellTypes.MassValor || spell.SpellType == SpellTypes.MassShield || spell.SpellType == SpellTypes.MassDeflect)
                {
                    var allies = actors.Where(ally => ally != null && ally != actor && ally.Unit != null && ally.Targetable &&
                        !ally.Unit.IsDead && !ally.Surrendered && !ally.Fled && !TacticalUtilities.TreatAsHostile(actor, ally) &&
                        ally.Position.GetNumberOfMovesDistance(position.Tile) <= 3 && !HasActiveMagicBuff(ally.Unit)).ToList();
                    if (allies.Count > 0)
                    {
                        var group = new CombatPlan { Target = actor, Position = position, Spell = spell,
                            Score = 2f + allies.Count * 2f - routeRisk - movementCostPenalty };
                        ConsiderStatusSpellPlan(ref bestBuff, group);
                        if (spell.SpellType == SpellTypes.MassValor && allies.Any(ally => ally.BestRanged != null))
                            ConsiderStatusSpellPlan(ref bestRangedBuff, group);
                        if (spell.SpellType == SpellTypes.MassDeflect && liveTargets.Any(enemy => enemy.BestRanged != null))
                            ConsiderStatusSpellPlan(ref bestRangedBuff, group);
                    }
                    continue;
                }
                if (spell.OnExecute == null || spell.AcceptibleTargets == null ||
                    (!spell.AcceptibleTargets.Contains(AbilityTargets.Enemy) && !spell.AcceptibleTargets.Contains(AbilityTargets.Ally)))
                    continue;

                if (spell is StatusSpell statusSpell)
                {
                    bool allyBuff = spell.AcceptibleTargets.Contains(AbilityTargets.Ally);
                    bool enemyDebuff = spell.AcceptibleTargets.Contains(AbilityTargets.Enemy);
                    if (allyBuff || enemyDebuff)
                    {
                        foreach (PotentialTarget target in GetListOfPotentialSpellTargets(actor, spell, position.Tile))
                        {
                            int spellDistance = target.actor == null ? int.MaxValue :
                                target.actor.Position.GetNumberOfMovesDistance(position.Tile);
                            if (target.actor == null || target.actor == actor || target.actor.Surrendered ||
                                !target.actor.Targetable || spellDistance < spell.Range.Min || spellDistance > spell.Range.Max)
                                continue;

                            bool isAlly = !TacticalUtilities.TreatAsHostile(actor, target.actor);
                            if ((allyBuff && !isAlly) || (enemyDebuff && isAlly))
                                continue;
                            if (allyBuff && HasActiveMagicBuff(target.actor.Unit))
                                continue;

                            float targetValue = allyBuff ? target.actor.Unit.Level * .01f : target.chance;
                            float score = 2f + statusSpell.Tier * .1f + targetValue - routeRisk - movementCostPenalty;
                            if (score <= 0)
                                continue;

                            var spellPlan = new CombatPlan
                            {
                                Target = target.actor,
                                Position = position,
                                Spell = spell,
                                Score = score
                            };
                            if (allyBuff)
                            {
                                ConsiderStatusSpellPlan(ref bestBuff, spellPlan);
                                // Valor improves weapon damage; give it to an ally who can actually use a ranged weapon.
                                target.actor.UpdateBestWeapons();
                                if (statusSpell.Type == StatusEffectType.Valor && target.actor.BestRanged != null)
                                    ConsiderStatusSpellPlan(ref bestRangedBuff, spellPlan);
                            }
                            if (enemyDebuff)
                                ConsiderStatusSpellPlan(ref bestDebuff, spellPlan);
                        }
                    }
                }
                else if (spell.AcceptibleTargets.Contains(AbilityTargets.Ally))
                {
                    foreach (PotentialTarget target in GetListOfPotentialSpellTargets(actor, spell, position.Tile))
                    {
                        if (target.actor == null || target.actor == actor || target.actor.Surrendered || !target.actor.Targetable ||
                            target.actor.Position.GetNumberOfMovesDistance(position.Tile) < spell.Range.Min ||
                            target.actor.Position.GetNumberOfMovesDistance(position.Tile) > spell.Range.Max ||
                            HasActiveMagicBuff(target.actor.Unit))
                            continue;
                        float score = 2f + spell.Tier * .1f + target.actor.Unit.Level * .01f - routeRisk - movementCostPenalty;
                        ConsiderStatusSpellPlan(ref bestBuff, new CombatPlan
                        {
                            Target = target.actor,
                            Position = position,
                            Spell = spell,
                            Score = score
                        });
                    }
                }

                if (spell is DamageSpell damageSpell && spell.AcceptibleTargets.Contains(AbilityTargets.Enemy))
                {
                    foreach (Actor_Unit target in liveTargets)
                    {
                        int distance = target.Position.GetNumberOfMovesDistance(position.Tile);
                        if (distance < spell.Range.Min || distance > spell.Range.Max)
                            continue;

                        float damageScore = ExpectedSpellDamage(actor, target, damageSpell);
                        if (routeRisk > damageScore) continue;
                        float directChance = damageSpell.Resistable ? target.GetMagicChance(actor, damageSpell) : 1f;
                        float directDamage = damageSpell.Damage == null ? 0 : target.PreviewSpellDamage(actor, damageSpell.Damage(actor, target), damageSpell.DamageType) * directChance;
                        float score = damageScore - routeRisk - movementCostPenalty + RescueAndProtectionValue(actor, target) + FinishingValue(target, directDamage);
                        ConsiderPlan(ref bestDamage, target, position, false, false, score, spell);
                    }
                }
            }

            if (actor.Unit.Predator)
            {
                bool riskyRangedOnly = IsSapient(actor) && actor.BestRanged != null && !HasEquippedMeleeWeapon(actor);
                List<PotentialTarget> prey = GetListOfPotentialPrey(actor, false, position.Tile,
                    actor.Movement - position.Cost, riskyRangedOnly ? .25f : 0f, true);
                foreach (PotentialTarget target in prey.Where(candidate => candidate.distance < 2))
                {
                    if (actor.Unit.Race == Race.RockSlugs && !liveTargets.Contains(target.actor) && !target.actor.Surrendered) continue;
                    float voreValue = target.actor.Surrendered ? 1000f :
                        target.chance * (Math.Max(1, target.actor.Unit.MaxHealth) * .5f + 2f);
                    float score = voreValue - routeRisk - movementCostPenalty;
                    if (routeRisk <= voreValue) ConsiderPlan(ref best, target.actor, position, false, true, score);
                }
            }
        }

        CombatPlan selectedPlan = best;
        if (enemyIsAtLongRange)
        {
            if (bestRangedBuff != null)
                selectedPlan = bestRangedBuff;
            else if (bestDamage != null)
                selectedPlan = bestDamage;
            else if (bestDebuff != null)
                selectedPlan = bestDebuff;
            else if (bestBuff != null)
                selectedPlan = bestBuff;
        }
        else if (nearestEnemyDistance < longRangeThreshold)
        {
            selectedPlan = ChooseCloseRangeSpellOrDamage(bestDamage, bestBuff, bestDebuff) ?? best;
            if (best != null && best.Vore && (selectedPlan == null || best.Score > selectedPlan.Score))
                selectedPlan = best;
        }

        // A downed opponent can be swallowed now; don't overlook it for routine ranged fire.
        if (best != null && best.Vore && best.Target != null && best.Target.Surrendered) selectedPlan = best;
        // Rescue takes precedence over routine buffs or a less reliable vore attempt.
        if (bestDamage != null && RescueAndProtectionValue(actor, bestDamage.Target) > 0) selectedPlan = bestDamage;

        if (selectedPlan == null)
            return false;

        if (selectedPlan.Position.Cost == 0)
        {
            ExecuteCombatPlan(actor, selectedPlan);
            return true;
        }

        var capturedPlan = selectedPlan;
        path = new AIPlottedPath
        {
            Actor = actor,
            Path = selectedPlan.Position.Route,
            AllowsAIRouteRisk = true,
            MaximumAIRouteRisk = selectedPlan.Position.OpportunityRisk,
            Action = () => ExecuteCombatPlan(actor, capturedPlan)
        };
        foundPath = true;
        return true;
    }

    void ConsiderPlan(ref CombatPlan best, Actor_Unit target, CombatPosition position,
        bool ranged, bool vore, float score, Spell spell = null)
    {
        if (score <= 0 || (best != null && score <= best.Score))
            return;

        best = new CombatPlan
        {
            Target = target,
            Position = position,
            Spell = spell,
            Ranged = ranged,
            Vore = vore,
            Score = score
        };
    }

    void ConsiderStatusSpellPlan(ref CombatPlan best, CombatPlan candidate)
    {
        if (candidate == null || candidate.Spell == null || candidate.Score <= 0)
            return;
        if (best == null || candidate.Spell.Tier > best.Spell.Tier ||
            (candidate.Spell.Tier == best.Spell.Tier && candidate.Score > best.Score))
            best = candidate;
    }

    bool HasActiveMagicBuff(Unit unit)
    {
        if (unit == null || unit.StatusEffects == null)
            return false;
        return unit.StatusEffects.Any(effect => effect.Applicator != null &&
            (effect.Type == StatusEffectType.Shielded || effect.Type == StatusEffectType.Deflect || effect.Type == StatusEffectType.Mending ||
             effect.Type == StatusEffectType.Fast || effect.Type == StatusEffectType.Valor ||
             effect.Type == StatusEffectType.Predation || effect.Type == StatusEffectType.Enlarged ||
             effect.Type == StatusEffectType.Empowered || effect.Type == StatusEffectType.DivineShield ||
             effect.Type == StatusEffectType.Focus || effect.Type == StatusEffectType.SpellForce ||
             effect.Type == StatusEffectType.BladeDance || effect.Type == StatusEffectType.Tenacious ||
             effect.Type == StatusEffectType.Berserk || effect.Type == StatusEffectType.Bolstered ||
             effect.Type == StatusEffectType.Sharpness || effect.Type == StatusEffectType.Gorging));
    }

    bool HasActiveMagicDebuff(Unit unit)
    {
        if (unit == null || unit.StatusEffects == null || SpellList.SpellDict == null)
            return false;
        return unit.StatusEffects.Any(effect => effect.Applicator != null &&
            SpellList.SpellDict.Values.OfType<StatusSpell>().Any(spell =>
                !spell.IsRetired && spell.AcceptibleTargets != null &&
                spell.AcceptibleTargets.Contains(AbilityTargets.Enemy) && spell.Type == effect.Type));
    }

    CombatPlan ChooseCloseRangeSpellOrDamage(CombatPlan damage, CombatPlan buff, CombatPlan debuff)
    {
        // Fuzzy choice among useful actions: damage is common, while ally buffs
        // and enemy debuffs remain frequent enough to make tactical turns vary.
        int totalWeight = (damage == null ? 0 : 4) + (buff == null ? 0 : 3) + (debuff == null ? 0 : 3);
        if (totalWeight == 0)
            return null;
        int roll = State.Rand.Next(totalWeight);
        if (damage != null)
        {
            if (roll < 4) return damage;
            roll -= 4;
        }
        if (buff != null)
        {
            if (roll < 3) return buff;
            roll -= 3;
        }
        return debuff;
    }

    float ExpectedSpellDamage(Actor_Unit actor, Actor_Unit target, DamageSpell spell)
    {
        if (spell.Damage == null)
            return 0;
#if UNITY_EDITOR
        if (WarbandBalanceExperiment.Active)
        {
            var affectedUnits = spell.AreaOfEffect <= 0 ? new[] { target } : actors.Where(unit => unit != null && unit.Unit != null && unit.Targetable &&
                !unit.Unit.IsDead && unit.Position.GetNumberOfMovesDistance(target.Position) <= spell.AreaOfEffect).ToArray();
            double total = 0;
            foreach (Actor_Unit affected in affectedUnits)
            {
                double raw = WarbandBalanceExperiment.SpellDamage(spell, actor, spell.Damage(actor, affected));
                float chance = spell.Resistable ? affected.GetMagicChance(actor, spell) : 1f;
                double damage = affected.PreviewSpellDamage(actor, raw, spell.DamageType);
                total += TacticalUtilities.TreatAsHostile(actor, affected) ? damage * chance : -damage;
            }
            return (float)Math.Max(0, total);
        }
#endif
        if (spell.AreaOfEffect <= 0)
        {
            float chance = spell.Resistable ? target.GetMagicChance(actor, spell) : 1f;
            return Math.Max(0, spell.Damage(actor, target)) * chance;
        }

        float expectedTargets = 0;
        foreach (Actor_Unit affected in actors.Where(unit => unit != null && unit.Unit != null && unit.Targetable &&
            !unit.Unit.IsDead && unit.Position.GetNumberOfMovesDistance(target.Position) <= spell.AreaOfEffect))
        {
            float chance = spell.Resistable ? affected.GetMagicChance(actor, spell) : 1f;
            float weight = TacticalUtilities.TreatAsHostile(actor, affected) ? chance : -1f;
            expectedTargets += weight;
        }
        return Math.Max(0, spell.Damage(actor, target) * expectedTargets);
    }

    void ExecuteCombatPlan(Actor_Unit actor, CombatPlan plan)
    {
        if (plan.Spell != null)
        {
            if (plan.Target != null && plan.Target.Targetable && !plan.Target.Unit.IsDead)
            {
                if (plan.Spell.SpellType == SpellTypes.Push && !PushProtectsAlly(actor, plan.Target))
                    actor.Attack(plan.Target, false);
                else
                    plan.Spell.TryCast(actor, plan.Target);
            }
        }
        else if (plan.Vore)
        {
            if (plan.Target != null && plan.Target.Targetable && !plan.Target.Unit.IsDead &&
                (plan.Target.Surrendered || TacticalUtilities.TreatAsHostile(actor, plan.Target) ||
                    (plan.Target.Unit.GetStatusEffect(StatusEffectType.Hypnotized)?.Duration < 3 && plan.Target != actor)) &&
                actor.PredatorComponent.UsePreferredVore(plan.Target))
                targetsEaten++;
        }
        else if (plan.Target != null && plan.Target.Targetable && !plan.Target.Unit.IsDead &&
            !plan.Target.Surrendered && TacticalUtilities.TreatAsHostile(actor, plan.Target))
        {
            if (plan.Ranged) UseRangedAttack(actor, plan.Target);
            else actor.Attack(plan.Target, false);
        }
        didAction = true;
    }

    void UseRangedAttack(Actor_Unit actor, Actor_Unit target)
    {
        var calledShot = (actor.Unit.UseableSpells ?? new List<Spell>()).FirstOrDefault(s => s != null && s.SpellType == SpellTypes.CalledShot);
        if (calledShot != null && calledShot.CanCastFrom(actor, actor.Position) && actor.Unit.Mana >= calledShot.ManaCost && target.GetAttackChance(actor, true, true) <= .85f && calledShot.TryCast(actor, target)) return;
        var skills = actor.Unit.UseableSpells ?? new List<Spell>();
        var suppress = skills.FirstOrDefault(s => s != null && s.SpellType == SpellTypes.Suppress);
        if (suppress != null && OpportunityAttacks.IsPriorityTarget(target) && target.Unit.GetStatusEffect(StatusEffectType.Suppressed) == null && suppress.TryCast(actor, target)) return;
        var pin = skills.FirstOrDefault(s => s != null && s.SpellType == SpellTypes.PinDown);
        if (pin != null && !OpportunityAttacks.IsPriorityTarget(target) && target.CurrentMaxMovement() > 1 && target.Unit.GetStatusEffect(StatusEffectType.PinnedDown) == null && pin.TryCast(actor, target)) return;
        actor.Attack(target, true);
    }

    bool TryTrainerSelfAbility(Actor_Unit actor)
    {
        var skills = actor.Unit.UseableSpells ?? new List<Spell>();
        bool threatened = OpportunityAttacks.Threats(actor, actor.Position).Any();
        var rush = skills.FirstOrDefault(s => s != null && s.SpellType == SpellTypes.Rush);
        if (threatened && rush != null && HasLiveEnemyPrey(actor) && rush.TryCast(actor, actor)) return true;
        var defend = skills.FirstOrDefault(s => s != null && s.SpellType == SpellTypes.Defend);
        return threatened && actor.Unit.HealthPct < .3f && actor.Movement == 1 && defend != null && defend.TryCast(actor, actor);
    }

    bool PushProtectsAlly(Actor_Unit actor, Actor_Unit target)
    {
        if (!HasEquippedMeleeWeapon(target)) return false;
        int direction = actor.DiffToDirection(target.Position.x - actor.Position.x, target.Position.y - actor.Position.y);
        Vec2i destination = target.GetTile(target.Position, direction);
        if (!TacticalUtilities.OpenTile(destination, target)) return false;
        return actors.Any(ally => ally != null && ally != actor && ally != target && ally.Unit != null && ally.Targetable &&
            !ally.Fled && !ally.Surrendered && !ally.Unit.IsDead && !TacticalUtilities.TreatAsHostile(actor, ally) &&
            (OpportunityAttacks.IsPriorityTarget(ally) || HasLiveEnemyPrey(ally)) &&
            ally.Position.GetNumberOfMovesDistance(target.Position) == 1 &&
            ally.Position.GetNumberOfMovesDistance(destination) > 1);
    }

    float MeleeThreatAt(Actor_Unit actor, Vec2i position)
    {
        float largestThreat = 0;
        foreach (Actor_Unit enemy in actors)
        {
            if (enemy == null || enemy == actor || enemy.Unit == null || !OpportunityAttacks.CanAct(enemy) ||
                enemy.BestMelee == null || OpportunityAttacks.IsUnarmedSapient(enemy) ||
                !TacticalUtilities.TreatAsHostile(actor, enemy))
                continue;

            int distance = enemy.Position.GetNumberOfMovesDistance(position);
            int attackRange = enemy.CurrentMaxMovement();
            if (distance > attackRange + 1)
                continue;

            float threat = OpportunityAttacks.ExpectedWeaponDamage(enemy, actor, false, false, distance);
            if (distance > attackRange)
                threat *= .35f;
            largestThreat = Math.Max(largestThreat, threat);
        }
        return largestThreat;
    }

    bool HasEquippedMeleeWeapon(Actor_Unit actor)
    {
        return actor.Unit.Items != null && actor.Unit.Items.OfType<Weapon>().Any(weapon => weapon.Range <= 1);
    }

    bool IsSapient(Actor_Unit actor)
    {
        return SpeciesPolicy.IsCurated(actor.Unit.Race) ?
            SpeciesPolicy.GetKind(actor.Unit.Race) == SpeciesKind.Sapient : !actor.Unit.HasTrait(Traits.Feral);
    }

    protected virtual void WalkToYBand(Actor_Unit actor, int y)
    {
        var tempPath = TacticalPathfinder.GetPathToY(actor.Position, actor.Unit.HasTrait(Traits.Flight), y, actor);
        if (tempPath == null || tempPath.Count == 0)
            foundPath = false;
        else
        {
            foundPath = true;
            path = new AIPlottedPath
            {
                Actor = actor,
                Path = tempPath,
                Action = null
            };
        }
    }

    // Prefer a safe route. Risk is a utility check, never extra AP/terrain cost.
    protected virtual void MoveToAndAction(Actor_Unit actor, Vec2i p, int howClose, int maxDistance, Action action)
    {
        var tempPath = TacticalPathfinder.GetPath(actor.Position, p, howClose, actor, maxDistance, avoidOpportunity: true, avoidHazard: true);
        if (tempPath == null) tempPath = TacticalPathfinder.GetPath(actor.Position, p, howClose, actor, maxDistance, avoidOpportunity: true);
        Actor_Unit target = action == null ? null : actors.FirstOrDefault(u => u.Position.Matches(p) &&
            OpportunityAttacks.CanAct(u) && TacticalUtilities.TreatAsHostile(actor, u));
        int safeCost = tempPath == null ? int.MaxValue : tempPath.Sum(n => OpportunityAttacks.MoveCost(actor, n));
        if (tempPath == null || (target != null && safeCost >= actor.Movement))
        {
            var direct = TacticalPathfinder.GetPath(actor.Position, p, howClose, actor, maxDistance);
            if (direct != null && OpportunityAttacks.RouteAllowed(actor, direct, target)) tempPath = direct;
        }
        foundPath = tempPath != null && tempPath.Count > 0;
        if (foundPath) path = new AIPlottedPath { Actor = actor, Path = tempPath, Action = action, ChargeTarget = target };
    }

    bool HazardEscapeAllowed(Actor_Unit actor, IList<PathNode> route)
    {
        TileEffect hazard;
        if (!State.GameManager.TacticalMode.ActiveEffects.TryGetValue(new Vec2(actor.Position.x, actor.Position.y), out hazard) ||
            hazard.Type != TileEffectType.Fire || hazard.RemainingDuration <= 0 || route == null || route.Count == 0) return false;
        var destination = route[route.Count - 1];
        if (TacticalPathfinder.IsBurning(destination.X, destination.Y) ||
            route.Sum(node => OpportunityAttacks.MoveCost(actor, node)) > actor.Movement) return false;
        int cost;
        float risk = OpportunityAttacks.AIRouteRisk(actor, actor.Position, route, out cost);
        return cost <= actor.Movement && risk < hazard.Strength * actor.Unit.TraitBoosts.FireDamageTaken * Math.Min(2, hazard.RemainingDuration);
    }

    bool TryLeaveHazard(Actor_Unit actor)
    {
        TileEffect hazard;
        if (!State.GameManager.TacticalMode.ActiveEffects.TryGetValue(new Vec2(actor.Position.x, actor.Position.y), out hazard) ||
            hazard.Type != TileEffectType.Fire || hazard.RemainingDuration <= 0) return false;
        float payoff = actors.Where(target => OpportunityAttacks.CanAct(target) && TacticalUtilities.TreatAsHostile(actor, target) &&
            target.Position.GetNumberOfMovesDistance(actor.Position) == 1)
            .Select(target => OpportunityAttacks.ExpectedDamage(actor, target)).DefaultIfEmpty(0).Max();
        float exposure = hazard.Strength * actor.Unit.TraitBoosts.FireDamageTaken * Math.Min(2, hazard.RemainingDuration);
        if (actor.Unit.Health > exposure && payoff >= exposure) return false;
        List<PathNode> best = null;
        float bestRisk = float.MaxValue;
        foreach (var destination in TacticalUtilities.TilesWithinRange(actor.Position, actor.Movement))
        {
            if (TacticalPathfinder.IsBurning(destination.x, destination.y) || !TacticalUtilities.OpenTile(destination, actor)) continue;
            var route = TacticalPathfinder.GetPath(actor.Position, destination, 0, actor, actor.Movement, avoidHazard: true);
            if (route == null) route = TacticalPathfinder.GetPath(actor.Position, destination, 0, actor, actor.Movement);
            if (route == null || route.Count == 0 || !HazardEscapeAllowed(actor, route)) continue;
            int cost;
            float risk = OpportunityAttacks.AIRouteRisk(actor, actor.Position, route, out cost);
            if (risk + cost * .01f >= bestRisk) continue;
            best = route; bestRisk = risk + cost * .01f;
        }
        if (best == null) return false;
        path = new AIPlottedPath { Actor = actor, Path = best, HazardEscape = true, Action = () => { } };
        foundPath = true;
        return true;
    }

    bool TryOpportunityCharge(Actor_Unit actor)
    {
        if (!OpportunityAttacks.AIThreats(actor, actor.Position).Any() || actor.Movement < 2) return false;
        float currentPayoff = actors.Where(t => OpportunityAttacks.CanAct(t) &&
            TacticalUtilities.TreatAsHostile(actor, t) && t.Position.GetNumberOfMovesDistance(actor.Position) == 1)
            .Select(t => OpportunityAttacks.ExpectedDamage(actor, t)).DefaultIfEmpty(0).Max();
        AIPlottedPath best = null;
        float bestValue = currentPayoff;
        foreach (var target in actors.Where(t => OpportunityAttacks.CanAct(t) &&
            TacticalUtilities.TreatAsHostile(actor, t) && (t.InSight || !State.World.IsNight) &&
            OpportunityAttacks.IsPriorityTarget(t) && t.Position.GetNumberOfMovesDistance(actor.Position) > 1 &&
            t.Position.GetNumberOfMovesDistance(actor.Position) <= actor.Movement))
        {
            var route = TacticalPathfinder.GetPath(actor.Position, target.Position, 1, actor, actor.Movement);
            if (!OpportunityAttacks.CanAffordCharge(actor, target, route)) continue;
            int cost;
            float risk = OpportunityAttacks.AIRouteRisk(actor, actor.Position, route, out cost);
            var endpoint = route[route.Count - 1];
            TileEffect hazard;
            if (State.GameManager.TacticalMode.ActiveEffects.TryGetValue(new Vec2(endpoint.X, endpoint.Y), out hazard) &&
                hazard.Type == TileEffectType.Fire && hazard.RemainingDuration > 0)
                risk += hazard.Strength * actor.Unit.TraitBoosts.FireDamageTaken * Math.Min(2, hazard.RemainingDuration);
            float value = 1.75f * OpportunityAttacks.ExpectedDamage(actor, target) - risk;
            if (value <= bestValue) continue;
            bestValue = value;
            var captured = target;
            best = new AIPlottedPath { Actor = actor, Path = route, ChargeTarget = target,
                Action = () => { if (OpportunityAttacks.CanAct(captured) && TacticalUtilities.TreatAsHostile(actor, captured)) actor.Attack(captured, false); } };
        }
        if (best == null) return false;
        path = best;
        foundPath = true;
        return true;
    }

    protected virtual int CheckMoveTo(Actor_Unit actor, Vec2i actorPosition, Vec2i p, int howClose, int maxDistance)
    {
        var tempPath = TacticalPathfinder.GetPath(actorPosition, p, howClose, actor, maxDistance);
        if (tempPath == null || tempPath.Count == 0)
            return -1;
        else
        {
            return tempPath.Count;
        }
    }

    protected virtual void RandomWalkAndEndTurn(Actor_Unit actor)
    {
        RandomWalk(actor);
        actor.ClearMovement();
        didAction = true;
    }

    protected virtual bool RandomWalk(Actor_Unit actor)
    {

        // Aimless movement is not a reason to accept a reaction (or to kite).
        if (OpportunityAttacks.Threats(actor, actor.Position).Any()) return false;
        int r = State.Rand.Next(8);
        int d = 8;
        while (!actor.Move(r, tiles))
        {
            r++;
            d--;
            if (r > 7)
            {
                r = 0;
            }
            if (d < 1)
            {
                return false;
            }
        }
        didAction = true;
        return true;
    }

    protected virtual void RunVorePounce(Actor_Unit actor)
    {
        if (actor.Unit.Predator == false)
            return;
        List<PotentialTarget> targets = GetListOfPotentialVorePouncePrey(actor, actor.Position, actor.Movement);
        if (!targets.Any())
            return;
        Actor_Unit reserveTarget = targets[0].actor;
        while (targets.Any())
        {
            if (targets[0].distance == 1)
            {
                if (actor.PredatorComponent.UsePreferredVore(targets[0].actor))
                    targetsEaten++;
                didAction = true;
                break;
            }
            if (targets[0].distance <= 4 && targets[0].distance > 1)
            {
                if (actor.VorePounce(targets[0].actor, AIAutoPick: true))
                {
                    if (!targets[0].actor.Visible) targetsEaten++;
                    didAction = true;
                    break;
                }
                targets.RemoveAt(0);
                continue;
            }
            MoveToAndAction(actor, targets[0].actor.Position, 4, 2 + actor.Movement, () =>
            {
                actor.VorePounce(targets[0].actor, AIAutoPick: true);
                if (!targets[0].actor.Visible)
                {
                    targetsEaten++;
                }
            });
            if (path != null)
                return;
            targets.RemoveAt(0);
        }
    }

    protected virtual List<PotentialTarget> GetListOfPotentialVorePouncePrey(Actor_Unit actor, Vec2i position, int moves)
    {
        List<PotentialTarget> targets = new List<PotentialTarget>();
        //check if we have at least 1 unit of capacity free
        float cap = actor.PredatorComponent.FreeCap();
        if ((cap >= 1 || actor.PredatorComponent.PreyCount == 0) && !(State.GameManager.TacticalMode.IsOnlyOneSideVisible() && actor.Unit.IsInfiltratingSide(AISide)))
        {
            foreach (Actor_Unit unit in actors)
            {

                if (unit.Targetable && (unit.InSight || !State.World.IsNight) && TacticalUtilities.TreatAsHostile(actor, unit) && actor.PredatorComponent.HasCapacityFor(unit) && TacticalUtilities.FreeSpaceAroundTarget(unit.Position, actor))
                {
                    int distance = unit.Position.GetNumberOfMovesDistance(position);
                    if (distance <= 2 + moves)
                    {
                        float chance = unit.GetDevourChance(actor, true);
                        if (chance > .5f)
                        {
                            targets.Add(new PotentialTarget(unit, chance, distance, 4, chance));
                        }
                    }
                }
            }
            if (HasPouncePriorityEnemy(actor)) targets = targets.Where(t => OpportunityAttacks.IsPriorityTarget(t.actor)).ToList();
            PotentialTarget primeTarget = targets.Where(t => t.distance < 2).OrderByDescending(s => s.chance).FirstOrDefault();
            if (primeTarget != null)
                return new List<PotentialTarget>() { primeTarget };
            return targets.OrderByDescending(t => t.chance).ToList();
        }
        return targets;
    }

    protected virtual int CheckMeleePounce(Actor_Unit actor, Vec2i position, int ap)
    {
        List<PotentialTarget> targets = GetListOfPotentialPounceTargets(actor, position, ap);
        if (!targets.Any())
            return -1;
        Actor_Unit reserveTarget = targets[0].actor;
        while (targets.Any())
        {
            if (targets[0].distance == 1)
            {
                return 1;
            }
            if (targets[0].distance <= 4 && targets[0].distance > 1)
            {
                if (ap >= 2)
                {
                    return 2;
                }
            }
            int distance = CheckMoveTo(actor, position, targets[0].actor.Position, 4, 2 + ap);
            if (distance + 1 < ap && distance >= 0)
                return distance + 2;
            targets.RemoveAt(0);
        }
        return -1;
    }

    protected virtual void RunMeleePounce(Actor_Unit actor)
    {
        List<PotentialTarget> targets = GetListOfPotentialPounceTargets(actor, actor.Position, actor.Movement);
        if (!targets.Any())
            return;
        Actor_Unit reserveTarget = targets[0].actor;
        while (targets.Any())
        {
            if (targets[0].distance == 1)
            {
                actor.Attack(targets[0].actor, false);
                didAction = true;
                break;
            }
            if (targets[0].distance <= 4 && targets[0].distance > 1)
            {
                if (actor.MeleePounce(targets[0].actor))
                {
                    didAction = true;
                    break;
                }
                targets.RemoveAt(0);
                continue;
            }
            var target = targets[0].actor;
            MoveToAndAction(actor, target.Position, 4, 2 + actor.Movement, () => actor.MeleePounce(target));
            if (path != null)
                return;
            targets.RemoveAt(0);
        }
    }

    protected virtual List<PotentialTarget> GetListOfPotentialPounceTargets(Actor_Unit actor, Vec2i position, int moves)
    {
        List<PotentialTarget> targets = new List<PotentialTarget>();
        if (State.GameManager.TacticalMode.IsOnlyOneSideVisible() && actor.Unit.IsInfiltratingSide(AISide))
            return targets;
        foreach (Actor_Unit unit in actors)
        {
            if (unit.Targetable == true && (unit.InSight || !State.World.IsNight) && TacticalUtilities.FreeSpaceAroundTarget(unit.Position, actor) && TacticalUtilities.TreatAsHostile(actor, unit) && unit.Surrendered == false)
            {
                int distance = unit.Position.GetNumberOfMovesDistance(position);
                if (distance <= 2 + moves)
                {
                    float chance = unit.GetAttackChance(actor, true, true);
                    targets.Add(new PotentialTarget(unit, chance, distance, 4));
                }
            }
        }
        if (HasPouncePriorityEnemy(actor)) targets = targets.Where(t => OpportunityAttacks.IsPriorityTarget(t.actor)).ToList();
        return targets.OrderByDescending(t => t.utility).ToList();
    }

    bool HasPouncePriorityEnemy(Actor_Unit actor)
    {
        return actors.Any(enemy => enemy != null && enemy.Unit != null && enemy.Targetable && !enemy.Fled &&
            !enemy.Unit.IsDead && !enemy.Surrendered && enemy.SelfPrey == null &&
            TacticalUtilities.TreatAsHostile(actor, enemy) && OpportunityAttacks.IsPriorityTarget(enemy));
    }

    protected virtual int CheckRanged(Actor_Unit actor, Vec2i position, int ap)
    {
        if (OpportunityAttacks.HasAdjacentEnemy(actor, position)) return -1;
        List<PotentialTarget> targets = GetListOfPotentialRangedTargets(actor, position);
        if (!targets.Any() || actor.BestRanged == null || actor.Unit.GetBestRanged() == null)
            return -1;
        Actor_Unit reserveTarget = targets[0].actor;
        while (targets.Any())
        {
            if (targets[0].distance <= actor.BestRanged.Range && (targets[0].distance > 1 || (targets[0].distance > 0 && actor.BestRanged.Omni)))
            {
                return 1;
            }
            targets.RemoveAt(0);
        }

        if (reserveTarget != null)
        {
            if (actor.Position.GetNumberOfMovesDistance(reserveTarget.Position) == 1)
            {
                return 1;
            }
            else
            {
                int distance = CheckMoveTo(actor, position, reserveTarget.Position, actor.BestRanged.Range, ap);
                if (distance < ap && distance >= 0)
                    return distance + 1;
            }
        }
        return -1;
    }

    protected virtual void RunRanged(Actor_Unit actor)
    {
        if (OpportunityAttacks.HasAdjacentEnemy(actor, actor.Position)) return;
        List<PotentialTarget> targets = GetListOfPotentialRangedTargets(actor, actor.Position);
        if (!targets.Any() || actor.BestRanged == null || actor.Unit.GetBestRanged() == null)
            return;
        Actor_Unit reserveTarget = targets[0].actor;
        while (targets.Any())
        {
            if (targets[0].distance <= actor.BestRanged.Range && (targets[0].actor.InSight || !State.World.IsNight) && (targets[0].distance > 1 || (targets[0].distance > 0 && actor.BestRanged.Omni)))
            {
                UseRangedAttack(actor, targets[0].actor);
                didAction = true;
                break;
            }
            targets.RemoveAt(0);
        }
        if (didAction == false)
        {
            if (reserveTarget != null)
            {
                if (actor.Position.GetNumberOfMovesDistance(reserveTarget.Position) == 1)
                {
                    if ((Config.World.DefualtTacticalSightRange + actor.Unit.TraitBoosts.SightRangeBoost == 1) || RandomWalk(actor) == false)
                        RunMelee(actor); //We're surrounded or won't be able to see the target if we move away
                }
                else
                {
                    if (reserveTarget.InSight || !State.World.IsNight)
                    {
                        MoveToAndAction(actor, reserveTarget.Position, actor.BestRanged.Range, 999, () => UseRangedAttack(actor, reserveTarget));
                    }
                    if (foundPath)
                        return;
                    MoveToAndAction(actor, reserveTarget.Position, 15, 999, null); //Just move towards if you can't find a great route
                }
            }
            else
            {
                RandomWalkAndEndTurn(actor);
            }
        }
    }

    protected virtual List<PotentialTarget> GetListOfPotentialRangedTargets(Actor_Unit actor, Vec2i position) // Adapted all the potential target checks to allow for positions aside from the actor's location
    {
        List<PotentialTarget> targets = new List<PotentialTarget>();
        if (actor.BestRanged == null) return targets; //This shouldn't happen, but just in case
        if (State.GameManager.TacticalMode.IsOnlyOneSideVisible() && actor.Unit.IsInfiltratingSide(AISide)) return targets;
        foreach (Actor_Unit target in actors)
        {
            if (target?.Unit == null) //If this doesn't prevent exceptions I might have to just try/catch this function.  
                continue;
            if (target.Targetable == true && TacticalUtilities.TreatAsHostile(actor, target) && target.Surrendered == false)
            {
                int distance = target.Position.GetNumberOfMovesDistance(position);
                float chance = target.GetAttackChance(actor, true, true);
                int damage = actor.PreviewWeaponDamageAgainstTarget(target, true);
                targets.Add(new PotentialTarget(target, chance, distance, damage,((target.InSight&&State.World.IsNight)? 100:0)));
            }
        }
        return targets.OrderByDescending(t => HoldsAlly(actor, t.actor)).ThenByDescending(t => FinishingValue(t.actor, t.chance * actor.PreviewWeaponDamageAgainstTarget(t.actor, true)) + t.utility).ToList();
    }

    protected virtual int CheckMelee(Actor_Unit actor, Vec2i position, int ap)
    {
        List<PotentialTarget> targets = GetListOfPotentialMeleeTargets(actor, position, ap);
        if (!targets.Any())
            return -1;
        Actor_Unit reserveTarget = targets[0].actor;
        while (targets.Any())
        {
            if (targets[0].distance < 2)
            {
                return 1;
            }
            else
            {
                // Reaching the adjacent attack tile costs one fewer step than
                // reaching the enemy itself. A 2-AP actor can move once and attack.
                if (targets[0].actor.Position.GetNumberOfMovesDistance(position) <= ap)
                {
                    var route = TacticalPathfinder.GetPath(position, targets[0].actor.Position, 1, actor, ap);
                    if (route != null && route.Count > 0)
                    {
                        int cost = route.Sum(node => OpportunityAttacks.MoveCost(actor, node));
                        if (cost < ap) return cost + 1;
                    }
                }
            }
            targets.RemoveAt(0);
        }

        return -1;
    }


    protected virtual void RunMelee(Actor_Unit actor)
    {
        List<PotentialTarget> targets = GetListOfPotentialMeleeTargets(actor, actor.Position, actor.Movement);
        if (!targets.Any())
            return;
        Actor_Unit reserveTarget = targets[0].actor;
        while (targets.Any())
        {
            if (targets[0].distance < 2 && (targets[0].actor.InSight || !State.World.IsNight))
            {
                    if ((State.Rand.Next(2) == 0) && TacticalActionList.TargetedDictionary[SpecialAction.TailStrike].AppearConditional(actor))
                        actor.TailStrike(targets[0].actor);
                    if ((State.Rand.Next(4) == 0) && TacticalActionList.TargetedDictionary[SpecialAction.AllInVore].AppearConditional(actor))
                        actor.AllInVore(targets[0].actor, SpecialAction.None, true);
                    if ((State.Rand.Next(2) == 0) && TacticalActionList.TargetedDictionary[SpecialAction.DireInfection].AppearConditional(actor))
                        actor.DireInfection(targets[0].actor);
                    else
                    {
                actor.Attack(targets[0].actor, false);
                didAction = true;
                return;
                    }
            }
            else
            {
                if (targets[0].actor.Position.GetNumberOfMovesDistance(actor.Position) <= actor.Movement && (targets[0].actor.InSight || !State.World.IsNight)) //discard the clearly impossible
                {
                    if ((State.Rand.Next(2) == 0) && TacticalActionList.TargetedDictionary[SpecialAction.DireInfection].AppearConditional(actor))
                        MoveToAndAction(actor, targets[0].actor.Position, 1, actor.Movement, () => actor.DireInfection(targets[0].actor));
                    if ((State.Rand.Next(2) == 0) && TacticalActionList.TargetedDictionary[SpecialAction.TailStrike].AppearConditional(actor))
                        MiscUtilities.DelayedInvoke(() => MoveToAndAction(actor, targets[0].actor.Position, 1, actor.Movement, () => actor.TailStrike(targets[0].actor)), .06f);
                    if ((State.Rand.Next(4) == 0) && TacticalActionList.TargetedDictionary[SpecialAction.AllInVore].AppearConditional(actor))
                        MoveToAndAction(actor, targets[0].actor.Position, 1, actor.Movement, () => actor.AllInVore(targets[0].actor, SpecialAction.None, true));
                    else
                        MoveToAndAction(actor, targets[0].actor.Position, 1, actor.Movement, () => actor.Attack(targets[0].actor, false));
                    if (foundPath && path.Path.Sum(node => OpportunityAttacks.MoveCost(actor, node)) < actor.Movement)
                        return;
                }
            }
            targets.RemoveAt(0);
        }
        if (didAction == false)
        {
            if (reserveTarget != null)
            {
                //Get as close to the target as you can if you can't reach it
                if (reserveTarget.InSight)
                {
                    MoveToAndAction(actor, reserveTarget.Position, -1, 999, null);
                }
                else
                {
                    if (State.Rand.NextDouble() > 0.6f)
                    {
                        RandomWalkAndEndTurn(actor); //40% chance to hang back
                    }
                    else
                    {
                        int halfdist = (int)Math.Floor(actor.Position.GetDistance(reserveTarget.Position)) / 2;
                        halfdist += State.Rand.Next(-3, 3);
                        MoveToAndAction(actor, reserveTarget.Position, halfdist, 999, null); //Walk near target
                    }                  
                }
                if (foundPath)
                    return;
                RandomWalkAndEndTurn(actor);
            }
            else
            {
                RandomWalkAndEndTurn(actor);
            }
        }
    }

    protected virtual List<PotentialTarget> GetListOfPotentialMeleeTargets(Actor_Unit actor, Vec2i position, int moves)
    {
        List<PotentialTarget> targets = new List<PotentialTarget>();
        if (State.GameManager.TacticalMode.IsOnlyOneSideVisible() && actor.Unit.IsInfiltratingSide(AISide))
            return targets;
        foreach (Actor_Unit unit in actors)
        {
            if (unit.Targetable == true && TacticalUtilities.TreatAsHostile(actor, unit) && unit.Surrendered == false)
            {

                int distance = unit.Position.GetNumberOfMovesDistance(position);
                if (distance < moves)
                {
                    if (distance > 1 && TacticalUtilities.FreeSpaceAroundTarget(unit.Position, actor) == false)
                        continue;
                }
                float chance = unit.GetAttackChance(actor, false, true);
                int damage = actor.PreviewWeaponDamageAgainstTarget(unit, false);
                targets.Add(new PotentialTarget(unit, chance, distance, damage, ((unit.InSight && State.World.IsNight) ? 100 : 0)));


            }
        }

        PotentialTarget primeTarget = targets.Where(t => t.distance < 2).OrderByDescending(t => HoldsAlly(actor, t.actor)).ThenByDescending(t => FinishingValue(t.actor, t.chance * actor.PreviewWeaponDamageAgainstTarget(t.actor, false)) + t.utility).FirstOrDefault();
        if (primeTarget != null)
            return new List<PotentialTarget>() { primeTarget };
        if (actor.Unit.Race == Race.RockSlugs)
            return targets.OrderBy(t => t.distance).ToList();
        return targets.OrderByDescending(t => HoldsAlly(actor, t.actor)).ThenByDescending(t => FinishingValue(t.actor, t.chance * actor.PreviewWeaponDamageAgainstTarget(t.actor, false)) + t.utility).ToList();
    }

    List<Vec2i> SummonTiles(Actor_Unit actor, Spell spell, Vec2i position)
    {
        if (spell == SpellList.Summon && SpeciesPolicy.GetAvailable(SpeciesUse.CreatureSummon).Length == 0)
            return new List<Vec2i>();
        if (spell == SpellList.SummonSpawn && (!SpeciesPolicy.IsAllowed(actor.Unit.HiddenUnit.DetermineSpawnRace(), SpeciesUse.Spawn) ||
            !SpeciesPolicy.IsAllowed(actor.Unit.HiddenUnit.DetermineSpawnRace(), SpeciesUse.CreatureSummon)))
            return new List<Vec2i>();
        if (spell == SpellList.SummonDoppelganger && !SpeciesPolicy.IsAllowed(actor.Unit.Race, SpeciesUse.Copy))
            return new List<Vec2i>();
        var open = TacticalUtilities.TilesWithinRange(position, spell.Range.Max)
            .Where(tile => tile.GetNumberOfMovesDistance(position) >= spell.Range.Min && TacticalUtilities.OpenTile(tile, null)).ToList();
        var safe = open.Where(tile => !TacticalPathfinder.IsBurning(tile.x, tile.y)).ToList();
        var eligible = safe.Count > 0 ? safe : open;
        var nearby = eligible.Where(tile => tile.GetNumberOfMovesDistance(position) <= 2).ToList();
        return nearby.Count > 0 ? nearby : eligible;
    }

    bool TryPrioritySummon(Actor_Unit actor)
    {
        if (actor.Movement <= 0 || actor.Unit.UseableSpells == null || State.GameManager.TacticalMode.IsOnlyOneSideVisible())
            return false;
        foreach (var spell in actor.Unit.UseableSpells.Where(sp => sp != null && !sp.IsRetired && sp.OnExecuteTile != null &&
            (sp == SpellList.Summon || sp == SpellList.SummonDoppelganger || sp == SpellList.SummonSpawn) && sp.AvailableFor(actor) &&
            (sp.IsFree || sp.ManaCost <= actor.Unit.Mana)).OrderByDescending(sp => sp.Tier))
        {
            var locations = SummonTiles(actor, spell, actor.Position);
            if (locations.Count > 0 && spell.TryCast(actor, locations[State.Rand.Next(locations.Count)]))
                return true;
        }
        return false;
    }

    protected virtual int CheckSpells(Actor_Unit actor, Vec2i position, int ap)
    {
        if (actor.Unit.UseableSpells == null || ap <= 0 || State.GameManager.TacticalMode.IsOnlyOneSideVisible() || OpportunityAttacks.HasAdjacentEnemy(actor, position)) return -1;
        foreach (var spell in actor.Unit.UseableSpells.Where(sp => !sp.IsWeaponAbility && !sp.IsSelfAbility && !sp.IsRetired && sp.AvailableFor(actor) && sp.ManaCost <= actor.Unit.Mana))
        {
            if (spell.IsConsumption && !actor.Unit.Predator) continue;
            if (spell == SpellList.Summon || spell == SpellList.SummonDoppelganger || spell == SpellList.SummonSpawn)
            {
                if (SummonTiles(actor, spell, position).Count > 0) return 1;
                continue;
            }
            foreach (var target in GetListOfPotentialSpellTargets(actor, spell, position))
            {
                if (target.distance <= spell.Range.Max) return 1;
                if (target.actor.Position.GetNumberOfMovesDistance(actor.Position) < actor.Movement)
                {
                    int distance = CheckMoveTo(actor, position, target.actor.Position, 1, actor.Movement);
                    if (distance >= 0 && distance < ap) return distance + 1;
                }
            }
        }
        return -1;
    }

    protected virtual void RunSpells(Actor_Unit actor)
    {
        if (actor.Unit.UseableSpells == null || State.GameManager.TacticalMode.IsOnlyOneSideVisible()) return;
        var spells = actor.Unit.UseableSpells.Where(sp => sp != null && !sp.IsWeaponAbility && !sp.IsSelfAbility && sp.AcceptibleTargets != null && !sp.IsRetired && sp.AvailableFor(actor) &&
            (sp.IsFree || sp.ManaCost <= actor.Unit.Mana)).ToList();
        if (spells.Count == 0) return;
        int start = State.Rand.Next(spells.Count);
        for (int index = 0; index < spells.Count; index++)
        {
            var spell = spells[(start + index) % spells.Count];
            if (spell.IsConsumption && !actor.Unit.Predator) continue;
            if (spell == SpellList.Summon || spell == SpellList.SummonDoppelganger || spell == SpellList.SummonSpawn)
            {
                var locations = SummonTiles(actor, spell, actor.Position);
                if (locations.Count > 0 && spell.TryCast(actor, locations[State.Rand.Next(locations.Count)]))
                { didAction = true; return; }
                continue;
            }
            foreach (var target in GetListOfPotentialSpellTargets(actor, spell, actor.Position).Where(target => target.actor != actor))
            {
                if (!target.actor.InSight && State.World.IsNight) continue;
                if (target.distance <= spell.Range.Max)
                {
                    if (spell.TryCast(actor, target.actor)) { didAction = true; return; }
                }
                else if (target.actor.Position.GetNumberOfMovesDistance(actor.Position) <= actor.Movement + spell.Range.Max)
                {
                    var selected = target;
                    MoveToAndAction(actor, selected.actor.Position, spell.Range.Max, actor.Movement, () => spell.TryCast(actor, selected.actor));
                    if (foundPath && path.Path.Count() < actor.Movement) return;
                    foundPath = false; path = null;
                }
            }
        }
    }

    protected virtual List<PotentialTarget> GetListOfPotentialSpellTargets(Actor_Unit actor, Spell spell, Vec2i position)
    {
        List<PotentialTarget> targets = new List<PotentialTarget>();
        if (State.GameManager.TacticalMode.IsOnlyOneSideVisible() && actor.Unit.IsInfiltratingSide(AISide))
            return targets;
        foreach (Actor_Unit unit in actors)
        {
            if (spell is StatusSpell statusSpell && unit.Unit.GetStatusEffect(statusSpell.Type) != null)
                continue; //Don't recast the same spell on the same unit
            if (spell is StatusSpell && TacticalUtilities.TreatAsHostile(actor, unit) && HasActiveMagicDebuff(unit.Unit))
                continue;
            if (spell is StatusSpell && !TacticalUtilities.TreatAsHostile(actor, unit) && HasActiveMagicBuff(unit.Unit))
                continue;
            if (TacticalUtilities.TreatAsHostile(actor, unit) && spell.AcceptibleTargets.Contains(AbilityTargets.Enemy))
            {
                if (spell.AreaOfEffect > 0)
                {
                    int distance = unit.Position.GetNumberOfMovesDistance(actor.Position);
                    float chance = (spell.Resistable ? unit.GetMagicChance(actor, spell) : 1f);
                    int friendlies = 0;
                    int enemies = 0;
                    foreach (var splashTarget in TacticalUtilities.UnitsWithinTiles(unit.Position, spell.AreaOfEffect))
                    {

                        if (spell is StatusSpell status && splashTarget.Unit.GetStatusEffect(status.Type) != null)
                            continue;
                        if (!TacticalUtilities.TreatAsHostile(actor, splashTarget))
                            friendlies++;
                        else if (splashTarget.Surrendered == false)
                            enemies++;
                    }
                    int net = enemies - friendlies;
                    if (net < 1)
                        continue;
                    targets.Add(new PotentialTarget(unit, net, distance, 4, net * 1000 + chance));
                }
                if (unit.Targetable == true && (unit.InSight || !State.World.IsNight) && unit.Surrendered == false)
                {
                    int distance = unit.Position.GetNumberOfMovesDistance(position);
                    float chance = (spell.Resistable ? unit.GetMagicChance(actor, spell) : 1f);
                    targets.Add(new PotentialTarget(unit, chance, distance, 4));
                }
            }
            else if (!TacticalUtilities.TreatAsHostile(actor, unit) && spell.AcceptibleTargets.Contains(AbilityTargets.Ally))
            {
                if (spell == SpellList.Mending && (100 * unit.Unit.HealthPct) > 84)
                    continue;
                if (spell is StatusSpell statSpell)
                {
                    if (unit.Unit.GetStatusEffect(statSpell.Type) != null)
                        continue;
                }
                if (unit.Targetable == true && unit.Surrendered == false)
                {
                    int distance = unit.Position.GetNumberOfMovesDistance(position);
                    float chance = (spell.Resistable ? unit.GetMagicChance(actor, spell) : 1f);
                    targets.Add(new PotentialTarget(unit, chance, distance, unit.Unit.Level));

                }
            }
            else if (!TacticalUtilities.TreatAsHostile(actor, unit) && spell.AcceptibleTargets.Contains(AbilityTargets.Self))
            {
                if (actor.Unit != unit.Unit)
                    continue;
                if (spell == SpellList.AssumeForm && unit?.PredatorComponent.PreyCount <= 0)
                    continue;
                if (spell == SpellList.RevertForm && unit.Unit.Race == unit.Unit.HiddenRace)
                    continue;
                if (unit.Targetable == true && unit.Surrendered == false)
                {
                    int distance = unit.Position.GetNumberOfMovesDistance(position);
                    float chance = (spell.Resistable ? unit.GetMagicChance(actor, spell) : 1f);
                    targets.Add(new PotentialTarget(unit, chance, distance, unit.Unit.Level));
                }
            }
        }
        return targets.OrderByDescending(t => t.utility).ToList();
    }

    protected virtual void RunPotions(Actor_Unit actor)
    {
        if (actor.Unit.EquippedPotions == null || actor.Unit.EquippedPotions.Any(p => p.Value[0] > 0) == false)
            return;
        List<Potion> availablePotions = new List<Potion>();
        foreach (var potionStash in actor.Unit.EquippedPotions)
        {
            if (potionStash.Value[0] > 0)
            {
                availablePotions.Add((Potion)State.World.ItemRepository.GetItem(potionStash.Key));
            }
        }

        if (availablePotions == null || availablePotions.Any() == false)
            return;

        Potion potion = availablePotions[State.Rand.Next(availablePotions.Count())];

        if (State.GameManager.TacticalMode.IsOnlyOneSideVisible())
            return;
        List<PotentialTarget> targets = GetListOfPotentialPotion(actor, potion, actor.Position, potion.NegativeEffect);
        if (!targets.Any())
            return;
        Actor_Unit reserveTarget = targets[0].actor;
        while (targets.Any())
        {
            if (targets[0].distance <= 3 && (targets[0].actor.InSight || !State.World.IsNight))
            {
                if (potion.ActivatePotion(actor, targets[0].actor))
                    didAction = true;
                return;
            }
            else
            {
                if (targets[0].actor.Position.GetNumberOfMovesDistance(actor.Position) <= actor.Movement + 3 && (targets[0].actor.InSight || !State.World.IsNight)) //discard the clearly impossible
                {
                    MoveToAndAction(actor, targets[0].actor.Position, 3, actor.Movement, () => potion.ActivatePotion(actor, targets[0].actor));
                    if (foundPath && path.Path.Count() < actor.Movement)
                        return;
                    else
                    {
                        foundPath = false;
                        path = null;
                    }
                }
            }
            targets.RemoveAt(0);
        }
    }

    protected virtual List<PotentialTarget> GetListOfPotentialPotion(Actor_Unit actor, Potion potion, Vec2i position, bool IsNegative)
    {
        List<PotentialTarget> targets = new List<PotentialTarget>();
        if (State.GameManager.TacticalMode.IsOnlyOneSideVisible() && actor.Unit.IsInfiltratingSide(AISide))
            return targets;
        foreach (Actor_Unit unit in actors)
        {
            if (TacticalUtilities.TreatAsHostile(actor, unit) && IsNegative)
            {
                if (unit.Targetable == true && (unit.InSight || !State.World.IsNight) && unit.Surrendered == false)
                {
                    int distance = unit.Position.GetNumberOfMovesDistance(position);
                    float chance = unit.GetAttackChance(unit, true);
                    targets.Add(new PotentialTarget(unit, chance, distance, 4));
                }
            }
            else if (!TacticalUtilities.TreatAsHostile(actor, unit) && !IsNegative)
            {
                if (unit.Targetable == true && unit.Surrendered == false)
                {
                    int distance = unit.Position.GetNumberOfMovesDistance(position);
                    float chance = (float)State.Rand.NextDouble();
                    targets.Add(new PotentialTarget(unit, chance, distance, unit.Unit.Level));
                }
            }
            else if (!TacticalUtilities.TreatAsHostile(actor, unit) && !IsNegative)
            {
                if (unit.Targetable == true && unit.Surrendered == false)
                {
                    int distance = unit.Position.GetNumberOfMovesDistance(position);
                    float chance = (float)State.Rand.NextDouble();
                    if (chance <= 0.5f)
                    {
                        chance += 0.3f;
                    }
                    targets.Add(new PotentialTarget(unit, chance, distance, unit.Unit.Level));
                }
            }
        }
        return targets.OrderByDescending(t => t.utility).ToList();
    }


    protected virtual bool IsRanged(Actor_Unit actor)
    {
        return actor.BestRanged != null;
    }

    public virtual void HandleLeftoverForeigns(Actor_Unit actor) 
    {
        actor.Unit.hiddenFixedSide = false;
       if (actor.Unit.HasTrait(Traits.Infiltrator) && actor.Unit.Type != UnitType.Summon) // You were there to cause the enemy a headache, get right back to it!
        {
            if (State.GameManager.TacticalMode.currentTurn < 500) // Someone just got STUCK trying to flee forever. Wow.
            {
                if (!retreating) { 
                    retreating = true;                      // Will hopefully cause inattentive opponents to have these sneaking right back into their cities
                    State.GameManager.TacticalMode.Log.RegisterMiscellaneous($"<color=orange>{(actors[0].Unit.Side == AISide ? "Attackers" : "Defenders")} are now fleeing</color>");
                }
                return;
            }
        }
        if (actor.allowedToDefect || (State.GameManager.TacticalMode.currentTurn > 500 && !actor.DefectedThisTurn))
        {
            State.GameManager.TacticalMode.SwitchAlignment(actor);
            actor.DefectedThisTurn = true;
        }
    }

    public void RunFeed(Actor_Unit actor, string feedType, bool forCombatHealing = false)
    {
        // Fail if no possible targets
        List<PotentialTarget> targets = GetListOfPotentialFeedTargets(actor);
        if (!targets.Any())
            return;
        if (targets[0].chance <= 1.0f && forCombatHealing)
            return;

        // If possible targets present
        while (targets.Any())
        {
            // If target is in range
            if (targets[0].distance < 2)
            {
                if (feedType == "breast")
                    actor.PredatorComponent.Feed(targets[0].actor);
                if (feedType == "cock")
                    actor.PredatorComponent.FeedCum(targets[0].actor);
                didAction = true;
                break;
            }
            else
            {
                if (feedType == "breast")
                    MoveToAndAction(actor, targets[0].actor.Position, 1, actor.Movement - 1, () => actor.PredatorComponent.Feed(targets[0].actor));
                if (feedType == "cock")
                    MoveToAndAction(actor, targets[0].actor.Position, 1, actor.Movement - 1, () => actor.PredatorComponent.FeedCum(targets[0].actor));
                if (foundPath && path.Path.Count() < actor.Movement)
                    break;
                else
                {
                    foundPath = false;
                    path = null;
                }
            }
            targets.RemoveAt(0);
        }
    }

    List<PotentialTarget> GetListOfPotentialFeedTargets(Actor_Unit actor)
    {
        List<PotentialTarget> targets = new List<PotentialTarget>();
        foreach (Actor_Unit unit in actors)
        {
            if (unit.Targetable && unit.Unit.Side == AISide && unit.Surrendered == false)
            {
                int distance = unit.Position.GetNumberOfMovesDistance(actor.Position);
                if (distance < actor.Movement)
                {
                    if ((distance > 1 && TacticalUtilities.FreeSpaceAroundTarget(unit.Position, actor) == false) || (unit.Unit.HealthPct == 1.0f && !Config.OverhealEXP) || unit == actor)
                        continue;
                    if (Config.OverhealEXP && unit.Unit.HealthPct == 1.0f)
                        targets.Add(new PotentialTarget(unit, 1.0f + unit.Unit.Experience, distance, 4));
                    else
                        targets.Add(new PotentialTarget(unit, unit.Unit.HealthPct, distance, 4));
                }
            }
        }
        PotentialTarget primeTarget = targets.Where(t => t.distance == 1).OrderBy(s => s.chance).FirstOrDefault();
        if (primeTarget != null)
            return new List<PotentialTarget>() { primeTarget };
        return targets.OrderBy(t => t.chance).ToList();
    }

    public void RunSuckle(Actor_Unit actor)
    {
        // Fail if no possible targets
        List<PotentialTarget> targets = GetListOfPotentialSuckleTargets(actor);
        if (!targets.Any())
            return;
        // If unit can vore and possible targets present
        while (targets.Any())
        {
            // If target is in range
            if (targets[0].distance < 2)
            {
                actor.PredatorComponent.Suckle(targets[0].actor);
                didAction = true;
                break;
            }
            else
            {
                MoveToAndAction(actor, targets[0].actor.Position, 1, 999, () => actor.PredatorComponent.Suckle(targets[0].actor));
                if (foundPath && path.Path.Count() < actor.Movement)
                    break;
                else
                {
                    foundPath = false;
                    path = null;
                }
            }
            targets.RemoveAt(0);
        }
    }

    List<PotentialTarget> GetListOfPotentialSuckleTargets(Actor_Unit actor)
    {
        List<PotentialTarget> targets = new List<PotentialTarget>();
        foreach (Actor_Unit unit in actors)
        {
            if (unit.Unit.Predator)
            {
                if (unit.Targetable && unit.Unit.Side == AISide && (unit.PredatorComponent.CanFeed() || unit.PredatorComponent.CanFeedCum()))
                {
                    int distance = unit.Position.GetNumberOfMovesDistance(actor.Position);
                    if (distance < actor.Movement)
                    {
                        if ((distance > 1 && TacticalUtilities.FreeSpaceAroundTarget(unit.Position, actor) == false) || (unit.Unit.HealthPct == 1.0f && !Config.OverhealEXP) || unit == actor)
                            continue;
                        int[] suckling = actor.PredatorComponent.GetSuckle(unit);
                        if (actor.Unit.HealthPct < 1.0f && suckling[0] == 0)
                            targets.Add(new PotentialTarget(unit, suckling[0], distance, 4));
                        if (Config.OverhealEXP && suckling[1] != 0)
                            targets.Add(new PotentialTarget(unit, suckling[1], distance, 4));
                    }
                }
            }
        }
        PotentialTarget primeTarget = targets.Where(t => t.distance == 1).OrderByDescending(s => s.chance).FirstOrDefault();
        if (primeTarget != null)
            return new List<PotentialTarget>() { primeTarget };
        return targets.OrderByDescending(t => t.chance).ToList();
    }

}
