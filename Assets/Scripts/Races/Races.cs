// Modified for the VoreWar mercenary-company conversion.
// 2026-11-13: Instantiate species graphics only when they are requested.
// 2026-11-01: Disconnect rejected graphics instances and their typed rendering hooks (spec 03B4).
// See CHANGES.md for the fork change record and License.txt for GPL-3.0 terms.
static class Races
{
    private static readonly System.Lazy<Bunnies> lazyBunnies = new System.Lazy<Bunnies>(() => new Bunnies());
    static internal Bunnies Bunnies { get { return lazyBunnies.Value; } }
    private static readonly System.Lazy<Lizards> lazyLizards = new System.Lazy<Lizards>(() => new Lizards());
    static internal Lizards Lizards { get { return lazyLizards.Value; } }
    private static readonly System.Lazy<Kangaroos> lazyKangaroos = new System.Lazy<Kangaroos>(() => new Kangaroos());
    static internal Kangaroos Kangaroos { get { return lazyKangaroos.Value; } }
    private static readonly System.Lazy<Equines> lazyEquines = new System.Lazy<Equines>(() => new Equines());
    static internal Equines Equines { get { return lazyEquines.Value; } }
    private static readonly System.Lazy<Sergal> lazySergal = new System.Lazy<Sergal>(() => new Sergal());
    static internal Sergal Sergal { get { return lazySergal.Value; } }
    private static readonly System.Lazy<Bees> lazyBees = new System.Lazy<Bees>(() => new Bees());
    static internal Bees Bees { get { return lazyBees.Value; } }
    private static readonly System.Lazy<Demibats> lazyDemibats = new System.Lazy<Demibats>(() => new Demibats());
    static internal Demibats Demibats { get { return lazyDemibats.Value; } }
    private static readonly System.Lazy<Panthers> lazyPanthers = new System.Lazy<Panthers>(() => new Panthers());
    static internal Panthers Panthers { get { return lazyPanthers.Value; } }
    private static readonly System.Lazy<Avians> lazyAvians = new System.Lazy<Avians>(() => new Avians());
    static internal Avians Avians { get { return lazyAvians.Value; } }
    private static readonly System.Lazy<Demiants> lazyDemiants = new System.Lazy<Demiants>(() => new Demiants());
    static internal Demiants Demiants { get { return lazyDemiants.Value; } }
    private static readonly System.Lazy<AntQueen> lazyAntQueen = new System.Lazy<AntQueen>(() => new AntQueen());
    static internal AntQueen AntQueen { get { return lazyAntQueen.Value; } }
    private static readonly System.Lazy<Demifrogs> lazyDemifrogs = new System.Lazy<Demifrogs>(() => new Demifrogs());
    static internal Demifrogs Demifrogs { get { return lazyDemifrogs.Value; } }
    private static readonly System.Lazy<Demisharks> lazyDemisharks = new System.Lazy<Demisharks>(() => new Demisharks());
    static internal Demisharks Demisharks { get { return lazyDemisharks.Value; } }
    private static readonly System.Lazy<Deer> lazyDeer = new System.Lazy<Deer>(() => new Deer());
    static internal Deer Deer { get { return lazyDeer.Value; } }
    private static readonly System.Lazy<Mice> lazyMice = new System.Lazy<Mice>(() => new Mice());
    static internal Mice Mice { get { return lazyMice.Value; } }
    private static readonly System.Lazy<MatronsMinions> lazyMatronsMinions = new System.Lazy<MatronsMinions>(() => new MatronsMinions());
    static internal MatronsMinions MatronsMinions { get { return lazyMatronsMinions.Value; } }
    private static readonly System.Lazy<Gnolls> lazyGnolls = new System.Lazy<Gnolls>(() => new Gnolls());
    static internal Gnolls Gnolls { get { return lazyGnolls.Value; } }
    private static readonly System.Lazy<Lupine> lazyLupine = new System.Lazy<Lupine>(() => new Lupine());
    static internal Lupine Lupine { get { return lazyLupine.Value; } }
    private static readonly System.Lazy<Jackals> lazyJackals = new System.Lazy<Jackals>(() => new Jackals());
    static internal Jackals Jackals { get { return lazyJackals.Value; } }
    private static readonly System.Lazy<DemiDragons> lazyDemiDragons = new System.Lazy<DemiDragons>(() => new DemiDragons());
    static internal DemiDragons DemiDragons { get { return lazyDemiDragons.Value; } }
    private static readonly System.Lazy<Alligators> lazyAlligators = new System.Lazy<Alligators>(() => new Alligators());
    static internal Alligators Alligators { get { return lazyAlligators.Value; } }
    private static readonly System.Lazy<Hippos> lazyHippos = new System.Lazy<Hippos>(() => new Hippos());
    static internal Hippos Hippos { get { return lazyHippos.Value; } }
    private static readonly System.Lazy<Komodos> lazyKomodos = new System.Lazy<Komodos>(() => new Komodos());
    static internal Komodos Komodos { get { return lazyKomodos.Value; } }
    private static readonly System.Lazy<Vargul> lazyVargul = new System.Lazy<Vargul>(() => new Vargul());
    static internal Vargul Vargul { get { return lazyVargul.Value; } }
    private static readonly System.Lazy<Badgers> lazyBadgers = new System.Lazy<Badgers>(() => new Badgers());
    static internal Badgers Badgers { get { return lazyBadgers.Value; } }
    private static readonly System.Lazy<Serpents> lazySerpents = new System.Lazy<Serpents>(() => new Serpents());
    static internal Serpents Serpents { get { return lazySerpents.Value; } }
    private static readonly System.Lazy<Wyvern> lazyWyvern = new System.Lazy<Wyvern>(() => new Wyvern());
    static internal Wyvern Wyvern { get { return lazyWyvern.Value; } }
    private static readonly System.Lazy<WyvernMatron> lazyWyvernMatron = new System.Lazy<WyvernMatron>(() => new WyvernMatron());
    static internal WyvernMatron WyvernMatron { get { return lazyWyvernMatron.Value; } }
    private static readonly System.Lazy<FeralWolf> lazyFeralWolf = new System.Lazy<FeralWolf>(() => new FeralWolf());
    static internal FeralWolf FeralWolf { get { return lazyFeralWolf.Value; } }
    private static readonly System.Lazy<Harvester> lazyHarvester = new System.Lazy<Harvester>(() => new Harvester());
    static internal Harvester Harvester { get { return lazyHarvester.Value; } }
    private static readonly System.Lazy<Bat> lazyBat = new System.Lazy<Bat>(() => new Bat());
    static internal Bat Bat { get { return lazyBat.Value; } }
    private static readonly System.Lazy<Kobolds> lazyKobolds = new System.Lazy<Kobolds>(() => new Kobolds());
    static internal Kobolds Kobolds { get { return lazyKobolds.Value; } }
    private static readonly System.Lazy<Dragon> lazyDragon = new System.Lazy<Dragon>(() => new Dragon());
    static internal Dragon Dragon { get { return lazyDragon.Value; } }
    private static readonly System.Lazy<Dragonfly> lazyDragonfly = new System.Lazy<Dragonfly>(() => new Dragonfly());
    static internal Dragonfly Dragonfly { get { return lazyDragonfly.Value; } }
    private static readonly System.Lazy<Plant> lazyPlant = new System.Lazy<Plant>(() => new Plant());
    static internal Plant Plant { get { return lazyPlant.Value; } }
    private static readonly System.Lazy<Ant> lazyAnt = new System.Lazy<Ant>(() => new Ant());
    static internal Ant Ant { get { return lazyAnt.Value; } }
    private static readonly System.Lazy<Gryphon> lazyGryphon = new System.Lazy<Gryphon>(() => new Gryphon());
    static internal Gryphon Gryphon { get { return lazyGryphon.Value; } }
    private static readonly System.Lazy<SpitterSlug> lazySpitterSlug = new System.Lazy<SpitterSlug>(() => new SpitterSlug());
    static internal SpitterSlug SpitterSlug { get { return lazySpitterSlug.Value; } }
    private static readonly System.Lazy<SpringSlug> lazySpringSlug = new System.Lazy<SpringSlug>(() => new SpringSlug());
    static internal SpringSlug SpringSlug { get { return lazySpringSlug.Value; } }
    private static readonly System.Lazy<RockSlug> lazyRockSlug = new System.Lazy<RockSlug>(() => new RockSlug());
    static internal RockSlug RockSlug { get { return lazyRockSlug.Value; } }
    private static readonly System.Lazy<CoralSlug> lazyCoralSlug = new System.Lazy<CoralSlug>(() => new CoralSlug());
    static internal CoralSlug CoralSlug { get { return lazyCoralSlug.Value; } }
    private static readonly System.Lazy<Salamander> lazySalamander = new System.Lazy<Salamander>(() => new Salamander());
    static internal Salamander Salamander { get { return lazySalamander.Value; } }
    private static readonly System.Lazy<Mantis> lazyMantis = new System.Lazy<Mantis>(() => new Mantis());
    static internal Mantis Mantis { get { return lazyMantis.Value; } }
    private static readonly System.Lazy<EasternDragon> lazyEasternDragon = new System.Lazy<EasternDragon>(() => new EasternDragon());
    static internal EasternDragon EasternDragon { get { return lazyEasternDragon.Value; } }
    private static readonly System.Lazy<Catfish> lazyCatfish = new System.Lazy<Catfish>(() => new Catfish());
    static internal Catfish Catfish { get { return lazyCatfish.Value; } }
    private static readonly System.Lazy<WarriorAnt> lazyWarriorAnt = new System.Lazy<WarriorAnt>(() => new WarriorAnt());
    static internal WarriorAnt WarriorAnt { get { return lazyWarriorAnt.Value; } }
    private static readonly System.Lazy<Gazelle> lazyGazelle = new System.Lazy<Gazelle>(() => new Gazelle());
    static internal Gazelle Gazelle { get { return lazyGazelle.Value; } }
    private static readonly System.Lazy<FeralLizards> lazyFeralLizards = new System.Lazy<FeralLizards>(() => new FeralLizards());
    static internal FeralLizards FeralLizards { get { return lazyFeralLizards.Value; } }
    private static readonly System.Lazy<Monitors> lazyMonitors = new System.Lazy<Monitors>(() => new Monitors());
    static internal Monitors Monitors { get { return lazyMonitors.Value; } }
    private static readonly System.Lazy<Terrorbird> lazyTerrorbird = new System.Lazy<Terrorbird>(() => new Terrorbird());
    static internal Terrorbird Terrorbird { get { return lazyTerrorbird.Value; } }
    private static readonly System.Lazy<Dratopyr> lazyDratopyr = new System.Lazy<Dratopyr>(() => new Dratopyr());
    static internal Dratopyr Dratopyr { get { return lazyDratopyr.Value; } }
    private static readonly System.Lazy<FeralLions> lazyFeralLions = new System.Lazy<FeralLions>(() => new FeralLions());
    static internal FeralLions FeralLions { get { return lazyFeralLions.Value; } }
    private static readonly System.Lazy<FeralSlime> lazyFeralSlime = new System.Lazy<FeralSlime>(() => new FeralSlime());
    static internal FeralSlime FeralSlime { get { return lazyFeralSlime.Value; } }
    private static readonly System.Lazy<FeralUmbreon> lazyFeralUmbreon = new System.Lazy<FeralUmbreon>(() => new FeralUmbreon());
    static internal FeralUmbreon FeralUmbreon { get { return lazyFeralUmbreon.Value; } }
    private static readonly System.Lazy<Otachi> lazyOtachi = new System.Lazy<Otachi>(() => new Otachi());
    static internal Otachi Otachi { get { return lazyOtachi.Value; } }
    private static readonly System.Lazy<Raiju> lazyRaiju = new System.Lazy<Raiju>(() => new Raiju());
    static internal Raiju Raiju { get { return lazyRaiju.Value; } }
    private static readonly System.Lazy<Smudger> lazySmudger = new System.Lazy<Smudger>(() => new Smudger());
    static internal Smudger Smudger { get { return lazySmudger.Value; } }
    private static readonly System.Lazy<SpaceCroach> lazySpaceCroach = new System.Lazy<SpaceCroach>(() => new SpaceCroach());
    static internal SpaceCroach SpaceCroach { get { return lazySpaceCroach.Value; } }
    private static readonly System.Lazy<Trex> lazyTrex = new System.Lazy<Trex>(() => new Trex());
    static internal Trex Trex { get { return lazyTrex.Value; } }
    private static readonly System.Lazy<Utahraptor> lazyUtahraptor = new System.Lazy<Utahraptor>(() => new Utahraptor());
    static internal Utahraptor Utahraptor { get { return lazyUtahraptor.Value; } }
    private static readonly System.Lazy<Goodra> lazyGoodra = new System.Lazy<Goodra>(() => new Goodra());
    static internal Goodra Goodra { get { return lazyGoodra.Value; } }
    private static readonly System.Lazy<FeralHorses> lazyFeralHorses = new System.Lazy<FeralHorses>(() => new FeralHorses());
    static internal FeralHorses FeralHorses { get { return lazyFeralHorses.Value; } }
    private static readonly System.Lazy<FeralFox> lazyFeralFox = new System.Lazy<FeralFox>(() => new FeralFox());
    static internal FeralFox FeralFox { get { return lazyFeralFox.Value; } }
    private static readonly System.Lazy<Terminid> lazyTerminid = new System.Lazy<Terminid>(() => new Terminid());
    static internal Terminid Terminid { get { return lazyTerminid.Value; } }
    private static readonly System.Lazy<BlankSlate> lazyBlankSlate = new System.Lazy<BlankSlate>(() => new BlankSlate());
    static internal BlankSlate BlankSlate { get { return lazyBlankSlate.Value; } }
    private static readonly System.Lazy<BlackWidow> lazyBlackWidow = new System.Lazy<BlackWidow>(() => new BlackWidow());
    static internal BlackWidow BlackWidow { get { return lazyBlackWidow.Value; } }


    static internal DefaultRaceData GetRace(Unit unit)
    {
        if (unit.Race == Race.Ants && unit.Type == UnitType.Leader)
        {
            return AntQueen;
        }
        return GetRace(unit.Race);
    }

    /// <summary>
    /// Direct species graphics lookup; unit-specific leader variants use the Unit overload
    /// </summary>    
    static internal DefaultRaceData GetRace(Race race)
    {
        // Retired IDs must never render through an unrelated substitute species.
        if (SpeciesPolicy.IsRetired(race))
            throw new System.InvalidOperationException("Species graphics have been retired: " + race);
        //race = State.RaceSettings.GetDisplayedGraphic(race);
        switch (race)
        {
            case Race.Bunnies:
                return Bunnies;
            case Race.Lizards:
                return Lizards;
            case Race.Kangaroos:
                return Kangaroos;
            case Race.Equines:
                return Equines;
            case Race.Sergal:
                return Sergal;
            case Race.Bees:
                return Bees;
            case Race.Bats:
                return Demibats;
            case Race.Alligators:
                return Alligators;
            case Race.Hippos:
                return Hippos;
            case Race.Komodos:
                return Komodos;
            case Race.Serpents:
                return Serpents;
            case Race.Wyvern:
                return Wyvern;
            case Race.WyvernMatron:
                return WyvernMatron;
            case Race.FeralWolves:
                return FeralWolf;
            case Race.Harvesters:
                return Harvester;
            case Race.FeralBats:
                return Bat;
            case Race.Kobolds:
                return Kobolds;
            case Race.Dragon:
                return Dragon;
            case Race.Dragonfly:
                return Dragonfly;
            case Race.TwistedVines:
                return Plant;
            case Race.FeralAnts:
                return Ant;
            case Race.Gryphons:
                return Gryphon;
            case Race.SpitterSlugs:
                return SpitterSlug;
            case Race.SpringSlugs:
                return SpringSlug;
            case Race.RockSlugs:
                return RockSlug;
            case Race.CoralSlugs:
                return CoralSlug;
            case Race.Panthers:
                return Panthers;
            case Race.Salamanders:
                return Salamander;
            case Race.EasternDragon:
                return EasternDragon;
            case Race.Mantis:
                return Mantis;
            case Race.Avians:
                return Avians;
            case Race.Catfish:
                return Catfish;
            case Race.Ants:
                return Demiants;
            case Race.WarriorAnts:
                return WarriorAnt;
            case Race.Frogs:
                return Demifrogs;
            case Race.Gazelle:
                return Gazelle;
            case Race.Sharks:
                return Demisharks;
            case Race.FeralLizards:
                return FeralLizards;
            case Race.Monitors:
                return Monitors;
            case Race.Deer:
                return Deer;
            case Race.Terrorbird:
                return Terrorbird;
            case Race.Vargul:
                return Vargul;
            case Race.Dratopyr:
                return Dratopyr;
            case Race.FeralLions:
                return FeralLions;
            case Race.Goodra:
                return Goodra;
            case Race.Mice:
                return Mice;
            case Race.FeralHorses:
                return FeralHorses;
            case Race.MatronsMinions:
                return MatronsMinions;
            case Race.FeralFox:
                return FeralFox;
            case Race.Terminid:
                return Terminid;
            case Race.Gnolls:
                return Gnolls;
            case Race.FeralSlime:
                return FeralSlime;
            case Race.Lupine:
                return Lupine;
            case Race.FeralUmbreon:
                return FeralUmbreon;
            case Race.Jackals:
                return Jackals;
            case Race.Otachi:
                return Otachi;
            case Race.Raiju:
                return Raiju;
            case Race.Smudger:
                return Smudger;
            case Race.SpaceCroach:
               return SpaceCroach;
            case Race.Draconians:
                return DemiDragons;
            case Race.Trex:
                return Trex;
            case Race.Utahraptor:
                return Utahraptor;
            case Race.Badgers:
                return Badgers;
            case Race.BlackWidow:
                return BlackWidow;
        }
        UnityEngine.Debug.LogWarning("Couldn't find race, substituting the Blank Slate");
        return BlankSlate;
    }

}

