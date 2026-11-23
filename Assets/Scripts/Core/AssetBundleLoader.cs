// Modified for the VoreWar mercenary-company conversion.
// 2026-11-13: Register sprite sheets for on-demand loading and cache shared artwork.
// 2026-11-13: Add opt-in timing for bundle opening and individual sprite sheets.
// 2026-11-03: Remove unused retired sprite catalog/loader entries (spec 21).
// See CHANGES.md and License.txt for GPL-3.0 terms.
// Modified for the VoreWar mercenary-company conversion.
// 2026-11-01: Clear 156 retired-only sprite bindings without loading their bundle assets (spec 03B5).
// 2026-11-01: Clear 14 newly orphaned rejected graphics/effect bindings at cleanup closure.
// See CHANGES.md for the fork change record and License.txt for GPL-3.0 terms.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public class AssetBundleLoader
{
    private sealed class SpriteLoadSample
    {
        internal string Bundle, Asset;
        internal long Ticks;
        internal int Count;
    }
    private static bool startupProfileReported;
    private static readonly List<SpriteLoadSample> spriteSamples = new List<SpriteLoadSample>();
    private static readonly Dictionary<string, System.Func<Sprite[]>> spriteLoaders = new Dictionary<string, System.Func<Sprite[]>>();
    private static readonly Dictionary<string, Sprite[]> loadedSprites = new Dictionary<string, Sprite[]>();

    internal static Sprite[] ResolveSprites(string name)
    {
        Sprite[] sprites;
        if (loadedSprites.TryGetValue(name, out sprites)) return sprites;
        System.Func<Sprite[]> load;
        if (!spriteLoaders.TryGetValue(name, out load))
            throw new System.InvalidOperationException("Sprite sheet was requested before registration: " + name);
        sprites = load();
        if (StartupProfile.Enabled && startupProfileReported)
            Debug.Log("[Startup sprite late] " + name);
        loadedSprites[name] = sprites;
        return sprites;
    }

    private static void RegisterSprites(string name, System.Func<Sprite[]> load)
    {
        spriteLoaders[name] = load;
    }

    private static AssetBundle OpenBundle(string path, string name)
    {
        if (!StartupProfile.Enabled) return AssetBundle.LoadFromFile(path);
        long start = System.Diagnostics.Stopwatch.GetTimestamp();
        AssetBundle bundle = AssetBundle.LoadFromFile(path);
        double ms = (System.Diagnostics.Stopwatch.GetTimestamp() - start) * 1000.0 / System.Diagnostics.Stopwatch.Frequency;
        Debug.Log("[Startup sprite profile] Bundle " + name + ": " + ms.ToString("F1") + " ms");
        return bundle;
    }

    private static Sprite[] LoadSprites(AssetBundle bundle, string name, string asset)
    {
        if (!StartupProfile.Enabled) return bundle.LoadAssetWithSubAssets<Sprite>(asset);
        long start = System.Diagnostics.Stopwatch.GetTimestamp();
        Sprite[] result = bundle.LoadAssetWithSubAssets<Sprite>(asset);
        spriteSamples.Add(new SpriteLoadSample { Bundle = name, Asset = asset,
            Ticks = System.Diagnostics.Stopwatch.GetTimestamp() - start, Count = result.Length });
        return result;
    }

    static public void LoadAssetBundles()
    {
        if (StartupProfile.Enabled) spriteSamples.Clear();
        startupProfileReported = false;
        spriteLoaders.Clear();
        loadedSprites.Clear();
        //Load the bundle into memory
        AssetBundle empireBundle = OpenBundle(Path.Combine($"{Application.streamingAssetsPath}{Path.DirectorySeparatorChar}AssetBundles", "empire"), "empire");
        AssetBundle monsterBundle = OpenBundle(Path.Combine($"{Application.streamingAssetsPath}{Path.DirectorySeparatorChar}AssetBundles", "monster"), "monster");
        AssetBundle mercBundle = OpenBundle(Path.Combine($"{Application.streamingAssetsPath}{Path.DirectorySeparatorChar}AssetBundles", "merc"), "merc");

        RegisterSprites("SharedMaskParts", () => LoadSprites(mercBundle, "merc", "SharedMaskParts"));

        // Load shared/retained sheets by asset name. Retired-only static fields are
        // cleared explicitly so a repeated load cannot preserve stale bindings.
        // Their declarations remain for disconnected legacy source; see spec 03B5.
        RegisterSprites("FemaleVillager", () => LoadSprites(empireBundle, "empire", "female_villager"));
        RegisterSprites("MaleVillager", () => LoadSprites(empireBundle, "empire", "manpeasant"));
        RegisterSprites("MalePlate", () => LoadSprites(empireBundle, "empire", "manplatearmor"));
        RegisterSprites("FemalePlate", () => LoadSprites(empireBundle, "empire", "femaleplatearmor"));
        RegisterSprites("HumanRags", () => LoadSprites(empireBundle, "empire", "HumanRags"));
        RegisterSprites("LizardPeasant", () => LoadSprites(empireBundle, "empire", "LizardPeasant"));
        RegisterSprites("LizardBlackTop", () => LoadSprites(empireBundle, "empire", "LizardBlackTop"));
        RegisterSprites("LizardBikiniTop", () => LoadSprites(empireBundle, "empire", "LizardBikiniTop"));
        RegisterSprites("LizardCrossTop", () => LoadSprites(empireBundle, "empire", "LizardCrossTop"));
        RegisterSprites("LizardLeader", () => LoadSprites(empireBundle, "empire", "LizardLeader"));
        RegisterSprites("LizardBone", () => LoadSprites(empireBundle, "empire", "LizardBone"));
        RegisterSprites("LizardLeather", () => LoadSprites(empireBundle, "empire", "LizardLeather"));
        RegisterSprites("LizardCloth", () => LoadSprites(empireBundle, "empire", "LizardCloth"));
        RegisterSprites("LizardsBootyArmor", () => LoadSprites(empireBundle, "empire", "LizardsBootyArmor"));
        RegisterSprites("EquineClothes", () => LoadSprites(empireBundle, "empire", "horse_clothes"));
        RegisterSprites("CowClothing", () => LoadSprites(empireBundle, "empire", "cowclothes"));
        RegisterSprites("CowHoliday", () => LoadSprites(empireBundle, "empire", "cowhristmas"));
        RegisterSprites("RainCoats", () => LoadSprites(empireBundle, "empire", "raincoats"));
        RegisterSprites("TigerSpecial", () => LoadSprites(mercBundle, "merc", "tigeroutfit"));
        RegisterSprites("CatLeader", () => LoadSprites(empireBundle, "empire", "catLeader"));
        RegisterSprites("Togas", () => LoadSprites(empireBundle, "empire", "toga"));
        RegisterSprites("SuccubusDress", () => LoadSprites(mercBundle, "merc", "succubus_dress"));
        RegisterSprites("SuccubusLeotard", () => LoadSprites(mercBundle, "merc", "succubusLeotard"));
        RegisterSprites("SergalClothing", () => LoadSprites(empireBundle, "empire", "SergalClothes"));
        RegisterSprites("PantherBottoms", () => LoadSprites(empireBundle, "empire", "Panther bottoms"));
        RegisterSprites("PantherFOvertops", () => LoadSprites(empireBundle, "empire", "panther F overtops"));
        RegisterSprites("PantherFTops", () => LoadSprites(empireBundle, "empire", "Panther F tops"));
        RegisterSprites("PantherGloves", () => LoadSprites(empireBundle, "empire", "panther gloves"));
        RegisterSprites("PantherHats", () => LoadSprites(empireBundle, "empire", "panther hats"));
        RegisterSprites("PantherLegs", () => LoadSprites(empireBundle, "empire", "panther legs"));
        RegisterSprites("PantherMOvertops", () => LoadSprites(empireBundle, "empire", "panther M overtops"));
        RegisterSprites("PantherMTops", () => LoadSprites(empireBundle, "empire", "Panther M tops"));
        RegisterSprites("PantherOnePiece", () => LoadSprites(empireBundle, "empire", "panther one piece"));
        RegisterSprites("PantherOverBottoms", () => LoadSprites(empireBundle, "empire", "panther overbottoms"));
        RegisterSprites("HumenFundertops", () => LoadSprites(empireBundle, "empire", "hu_men_F_undertops"));
        RegisterSprites("HumenMundertops", () => LoadSprites(empireBundle, "empire", "hu_men_M_undertops"));
        RegisterSprites("HumenFOnePieces", () => LoadSprites(empireBundle, "empire", "hu_men_one_pieces"));
        RegisterSprites("HumenUnderbottoms", () => LoadSprites(empireBundle, "empire", "hu_men_underbottoms"));
        RegisterSprites("DeerLeaderClothes", () => LoadSprites(empireBundle, "empire", "DeerLeaderClothes"));
        RegisterSprites("Lizards", () => LoadSprites(empireBundle, "empire", "Lizards"));
        RegisterSprites("LizardsBooty", () => LoadSprites(empireBundle, "empire", "LizardsBooty"));
        RegisterSprites("Slimes", () => LoadSprites(empireBundle, "empire", "Slimes"));
        SpriteDictionary.SlimeQueen = null;
        RegisterSprites("Kangaroos", () => LoadSprites(empireBundle, "empire", "Kangaroos"));
        RegisterSprites("Equines", () => LoadSprites(empireBundle, "empire", "horses_base"));
        RegisterSprites("Sergal", () => LoadSprites(empireBundle, "empire", "Sergal"));
        RegisterSprites("Bees1", () => LoadSprites(empireBundle, "empire", "Bees1"));
        RegisterSprites("Bees2", () => LoadSprites(empireBundle, "empire", "Bees2"));
        RegisterSprites("Bees3", () => LoadSprites(empireBundle, "empire", "Bees3"));
        RegisterSprites("Demibats1", () => LoadSprites(empireBundle, "empire", "Demibats1"));
        RegisterSprites("Demibats2", () => LoadSprites(empireBundle, "empire", "Demibats2"));
        RegisterSprites("Demibats3", () => LoadSprites(empireBundle, "empire", "Demibats3"));
        RegisterSprites("Demibats4", () => LoadSprites(empireBundle, "empire", "Demibats4"));
        RegisterSprites("Avians1", () => LoadSprites(empireBundle, "empire", "Avians1"));
        RegisterSprites("Avians2", () => LoadSprites(empireBundle, "empire", "Avians2"));
        RegisterSprites("Avians3", () => LoadSprites(empireBundle, "empire", "Avians3"));
        RegisterSprites("Avians4", () => LoadSprites(empireBundle, "empire", "Avians4"));
        RegisterSprites("Demiants1", () => LoadSprites(empireBundle, "empire", "Demiants1"));
        RegisterSprites("Demiants2", () => LoadSprites(empireBundle, "empire", "Demiants2"));
        RegisterSprites("Demiants3", () => LoadSprites(empireBundle, "empire", "Demiants3"));
        RegisterSprites("AntQueen1", () => LoadSprites(empireBundle, "empire", "AntQueen1"));
        RegisterSprites("AntQueen2", () => LoadSprites(empireBundle, "empire", "AntQueen2"));
        RegisterSprites("Demifrogs1", () => LoadSprites(empireBundle, "empire", "Demifrogs1"));
        RegisterSprites("Demifrogs2", () => LoadSprites(empireBundle, "empire", "Demifrogs2"));
        RegisterSprites("Demifrogs3", () => LoadSprites(empireBundle, "empire", "Demifrogs3"));
        RegisterSprites("Demifrogs3alt", () => LoadSprites(empireBundle, "empire", "Demifrogs3alt"));
        RegisterSprites("Demifrogs4", () => LoadSprites(empireBundle, "empire", "Demifrogs4"));
        RegisterSprites("Demifrogs5", () => LoadSprites(empireBundle, "empire", "Demifrogs5"));
        RegisterSprites("Sharks1", () => LoadSprites(empireBundle, "empire", "Sharks1"));
        RegisterSprites("Sharks2", () => LoadSprites(empireBundle, "empire", "Sharks2"));
        RegisterSprites("Sharks3", () => LoadSprites(empireBundle, "empire", "Sharks3"));
        RegisterSprites("Sharks4", () => LoadSprites(empireBundle, "empire", "Sharks4"));
        RegisterSprites("Sharks5", () => LoadSprites(empireBundle, "empire", "Sharks5"));
        RegisterSprites("Sharks6", () => LoadSprites(empireBundle, "empire", "Sharks6"));
        RegisterSprites("Sharks7", () => LoadSprites(empireBundle, "empire", "Sharks7"));
        RegisterSprites("Deer1", () => LoadSprites(empireBundle, "empire", "Deer1"));
        RegisterSprites("Deer2", () => LoadSprites(empireBundle, "empire", "Deer2"));
        RegisterSprites("Deer3", () => LoadSprites(empireBundle, "empire", "Deer3"));
        RegisterSprites("Deer4", () => LoadSprites(empireBundle, "empire", "Deer4"));
        RegisterSprites("Alligators", () => LoadSprites(mercBundle, "merc", "AlligatorSprites"));
        RegisterSprites("Hippos", () => LoadSprites(mercBundle, "merc", "Hippos"));
        RegisterSprites("Hippos2", () => LoadSprites(mercBundle, "merc", "Hippos2"));
        RegisterSprites("Hippos3", () => LoadSprites(mercBundle, "merc", "Hippos3"));
        RegisterSprites("Komodos1", () => LoadSprites(monsterBundle, "monster", "Komodos1"));
        RegisterSprites("Komodos2", () => LoadSprites(monsterBundle, "monster", "Komodos2"));
        RegisterSprites("Komodos3", () => LoadSprites(monsterBundle, "monster", "Komodos3"));
        RegisterSprites("Komodos4", () => LoadSprites(monsterBundle, "monster", "Komodos4"));
        RegisterSprites("Cockatrice2", () => LoadSprites(mercBundle, "merc", "Cockatrice2"));
        RegisterSprites("Cockatrice3", () => LoadSprites(mercBundle, "merc", "Cockatrice3"));
        RegisterSprites("Vargul1", () => LoadSprites(mercBundle, "merc", "Vargul1"));
        RegisterSprites("Vargul2", () => LoadSprites(mercBundle, "merc", "Vargul2"));
        RegisterSprites("Vargul3", () => LoadSprites(mercBundle, "merc", "Vargul3"));
        RegisterSprites("Vargul4", () => LoadSprites(mercBundle, "merc", "Vargul4"));
        RegisterSprites("Vargul5", () => LoadSprites(mercBundle, "merc", "Vargul5"));
        RegisterSprites("BadgersBodies", () => LoadSprites(mercBundle, "merc", "BadgersBodies"));
        RegisterSprites("BadgersClothes", () => LoadSprites(mercBundle, "merc", "BadgersClothes"));
        RegisterSprites("BadgersVoreBlack", () => LoadSprites(mercBundle, "merc", "BadgersVoreBlack"));
        RegisterSprites("BadgersVoreWhite", () => LoadSprites(mercBundle, "merc", "BadgersVoreWhite"));
        RegisterSprites("PantherBase", () => LoadSprites(empireBundle, "empire", "panther base"));
        RegisterSprites("PantherVoreParts", () => LoadSprites(empireBundle, "empire", "panther vore parts"));
        RegisterSprites("Horse", () => LoadSprites(empireBundle, "empire", "horses_base"));
        RegisterSprites("HorseClothing", () => LoadSprites(empireBundle, "empire", "horse_clothes"));
        RegisterSprites("HorseExtras1", () => LoadSprites(empireBundle, "empire", "horseaddsheet1"));
        RegisterSprites("HumansBodySprites1", () => LoadSprites(empireBundle, "empire", "HumansBodySprites1"));
        RegisterSprites("HumansBodySprites2", () => LoadSprites(empireBundle, "empire", "HumansBodySprites2"));
        RegisterSprites("HumansBodySprites3", () => LoadSprites(empireBundle, "empire", "HumansBodySprites3"));
        RegisterSprites("HumansBodySprites4", () => LoadSprites(empireBundle, "empire", "HumansBodySprites4"));
        RegisterSprites("HumansBodySprites5", () => LoadSprites(empireBundle, "empire", "HumansBodySprites5"));
        RegisterSprites("HumansVoreSprites", () => LoadSprites(empireBundle, "empire", "HumansVoreSprites"));
        RegisterSprites("AabayxLeader", () => LoadSprites(empireBundle, "empire", "AabayxHighPriest"));
        RegisterSprites("Mice1", () => LoadSprites(empireBundle, "empire", "Mice1").Concat(LoadSprites(empireBundle, "empire", "MiceRags")).ToArray());
        RegisterSprites("Mice2", () => LoadSprites(empireBundle, "empire", "Mice2"));
        RegisterSprites("MiceFBottoms", () => LoadSprites(empireBundle, "empire", "MiceFBottoms"));
        RegisterSprites("MiceFTops", () => LoadSprites(empireBundle, "empire", "MiceFTops"));
        RegisterSprites("MiceMBottoms", () => LoadSprites(empireBundle, "empire", "MiceMBottoms"));
        RegisterSprites("MiceMTops", () => LoadSprites(empireBundle, "empire", "MiceMTops"));
        RegisterSprites("MiceVore1", () => LoadSprites(empireBundle, "empire", "MiceVore1").Concat(LoadSprites(empireBundle, "empire", "MiceVore1Dark")).ToArray());
        RegisterSprites("MiceVore2", () => LoadSprites(empireBundle, "empire", "MiceVore2"));
        RegisterSprites("MiceVore3", () => LoadSprites(empireBundle, "empire", "MiceVore3"));
        RegisterSprites("GnollClothes", () => LoadSprites(empireBundle, "empire", "GnollClothes"));
        RegisterSprites("GnollsBodyParts", () => LoadSprites(empireBundle, "empire", "GnollsBodyParts"));
        RegisterSprites("GnollsVoreParts", () => LoadSprites(empireBundle, "empire", "GnollsVoreParts"));
        RegisterSprites("TaurTorso", () => LoadSprites(mercBundle, "merc", "TaurTorso"));
        RegisterSprites("Lupine1", () => LoadSprites(empireBundle, "empire", "Lupine1"));
        RegisterSprites("Lupine2", () => LoadSprites(empireBundle, "empire", "Lupine2"));
        RegisterSprites("LupineClothes", () => LoadSprites(empireBundle, "empire", "LupineClothes"));
        RegisterSprites("LupineClothes2", () => LoadSprites(empireBundle, "empire", "LupineClothes2"));
        RegisterSprites("LupineVoreSprites", () => LoadSprites(empireBundle, "empire", "LupineVoreParts"));
        RegisterSprites("JackalMain", () => LoadSprites(empireBundle, "empire", "JackalsMain"));
        RegisterSprites("JackalClothes", () => LoadSprites(empireBundle, "empire", "JackalsClothes"));
        RegisterSprites("JackalJewel", () => LoadSprites(empireBundle, "empire", "JackalsJewel"));
        RegisterSprites("DemidragonBodies", () => LoadSprites(empireBundle, "empire", "DemidragonBodies"));
        RegisterSprites("DemidragonBodies2", () => LoadSprites(empireBundle, "empire", "DemidragonBodies2"));
        RegisterSprites("DemidragonBreasts", () => LoadSprites(empireBundle, "empire", "DemidragonBreasts"));
        RegisterSprites("DemidragonClothes", () => LoadSprites(empireBundle, "empire", "DemidragonClothes"));
        RegisterSprites("DemidragonClothes2", () => LoadSprites(empireBundle, "empire", "DemidragonClothes2"));
        RegisterSprites("DemidragonClothes3", () => LoadSprites(empireBundle, "empire", "DemidragonClothes3"));
        RegisterSprites("DemidragonCustomisation1", () => LoadSprites(empireBundle, "empire", "DemidragonCustomisation1"));
        RegisterSprites("DemidragonCustomisation2", () => LoadSprites(empireBundle, "empire", "DemidragonCustomisation2"));
        RegisterSprites("DemidragonCustomisation3", () => LoadSprites(empireBundle, "empire", "DemidragonCustomisation3"));
        RegisterSprites("DemidragonPatterns", () => LoadSprites(empireBundle, "empire", "DemidragonPatterns"));
        RegisterSprites("DemidragonPatterns2", () => LoadSprites(empireBundle, "empire", "DemidragonPatterns2"));
        RegisterSprites("DemidragonBelliesBalls", () => LoadSprites(empireBundle, "empire", "DemidragonBelliesBalls"));
        RegisterSprites("Serpents", () => LoadSprites(monsterBundle, "monster", "Serpents"));
        RegisterSprites("Wyvern", () => LoadSprites(monsterBundle, "monster", "Wyvern"));
        RegisterSprites("WyvernMatron", () => LoadSprites(monsterBundle, "monster", "WyvernMatron"));
        RegisterSprites("FeralWolf", () => LoadSprites(monsterBundle, "monster", "feralWolves"));
        RegisterSprites("Harvester", () => LoadSprites(monsterBundle, "monster", "Harvester"));
        RegisterSprites("Bat", () => LoadSprites(monsterBundle, "monster", "Bat"));
        RegisterSprites("Kobolds", () => LoadSprites(monsterBundle, "monster", "kobold").Concat(LoadSprites(monsterBundle, "monster", "kobold_Sel")).ToArray());
        RegisterSprites("Dragon", () => LoadSprites(monsterBundle, "monster", "Dragon"));
        RegisterSprites("Dragonfly", () => LoadSprites(monsterBundle, "monster", "Dragonfly"));
        RegisterSprites("Plant", () => LoadSprites(monsterBundle, "monster", "PlantRace"));
        RegisterSprites("Ant", () => LoadSprites(monsterBundle, "monster", "Ant"));
        RegisterSprites("Gryphon", () => LoadSprites(monsterBundle, "monster", "Gryphon"));
        RegisterSprites("Griffin", () => LoadSprites(monsterBundle, "monster", "Griffin"));
        RegisterSprites("SpitterSlug", () => LoadSprites(monsterBundle, "monster", "SpitterSlug"));
        RegisterSprites("SpringSlug", () => LoadSprites(monsterBundle, "monster", "SpringSlug"));
        RegisterSprites("RockSlug", () => LoadSprites(monsterBundle, "monster", "RockSlug"));
        RegisterSprites("CoralSlug", () => LoadSprites(monsterBundle, "monster", "CoralSlug"));
        RegisterSprites("Salamanders", () => LoadSprites(monsterBundle, "monster", "Salamanders"));
        RegisterSprites("Mantis", () => LoadSprites(monsterBundle, "monster", "Mantis"));
        RegisterSprites("EasternDragon", () => LoadSprites(monsterBundle, "monster", "LungDragon"));
        RegisterSprites("Catfish", () => LoadSprites(monsterBundle, "monster", "Catfish"));
        RegisterSprites("WarriorAnt", () => LoadSprites(monsterBundle, "monster", "WarriorAnt"));
        RegisterSprites("Gazelle1", () => LoadSprites(monsterBundle, "monster", "Gazelle1"));
        RegisterSprites("Gazelle2", () => LoadSprites(monsterBundle, "monster", "Gazelle2"));
        RegisterSprites("FeralLizards", () => LoadSprites(monsterBundle, "monster", "FeralLizards"));
        RegisterSprites("Monitors", () => LoadSprites(monsterBundle, "monster", "Monitors"));
        RegisterSprites("Terrorbird", () => LoadSprites(monsterBundle, "monster", "Terrorbird"));
        RegisterSprites("Dratopyr", () => LoadSprites(monsterBundle, "monster", "Dratopyr"));
        RegisterSprites("FeralLions", () => LoadSprites(monsterBundle, "monster", "FeralLions"));
        RegisterSprites("Goodra", () => LoadSprites(monsterBundle, "monster", "Goodra"));
        RegisterSprites("FeralHorses", () => LoadSprites(monsterBundle, "monster", "FeralHorses"));
        RegisterSprites("FeralFox", () => LoadSprites(monsterBundle, "monster", "FeralFox"));
        RegisterSprites("Terminid", () => LoadSprites(monsterBundle, "monster", "Terminid"));
        RegisterSprites("Otachi", () => LoadSprites(monsterBundle, "monster", "Otachi"));
        RegisterSprites("FeralSlime", () => LoadSprites(monsterBundle, "monster", "FeralSlime"));
        RegisterSprites("FeralUmbreon", () => LoadSprites(monsterBundle, "monster", "FeralUmbreon"));
        RegisterSprites("Smudger", () => LoadSprites(monsterBundle, "monster", "Smudger"));
        RegisterSprites("SpaceCroach", () => LoadSprites(monsterBundle, "monster", "SpaceCroach"));
        RegisterSprites("Raiju", () => LoadSprites(monsterBundle, "monster", "Raiju"));
        RegisterSprites("Raiju240", () => LoadSprites(monsterBundle, "monster", "Raiju240"));
        RegisterSprites("Utahraptor200", () => LoadSprites(monsterBundle, "monster", "Utahraptor200"));
        RegisterSprites("Utahraptor240A", () => LoadSprites(monsterBundle, "monster", "Utahraptor240A"));
        RegisterSprites("Utahraptor240B", () => LoadSprites(monsterBundle, "monster", "Utahraptor240B"));
        RegisterSprites("Trex", () => LoadSprites(monsterBundle, "monster", "Trex"));
        RegisterSprites("BlackWidow", () => LoadSprites(monsterBundle, "monster", "BlackWidow"));
        SpriteDictionary.AngelProjectile = null;


    }
    internal static void ReportSpriteProfile()
    {
        startupProfileReported = true;
        if (StartupProfile.Enabled)
        {
            foreach (var group in spriteSamples.GroupBy(sample => sample.Bundle))
                Debug.Log("[Startup sprite profile] " + group.Key + " sheets: " +
                    (group.Sum(sample => sample.Ticks) * 1000.0 / System.Diagnostics.Stopwatch.Frequency).ToString("F1") +
                    " ms across " + group.Count() + " sheets");
            foreach (var sample in spriteSamples.OrderByDescending(item => item.Ticks).Take(20))
                Debug.Log("[Startup sprite profile] " + sample.Bundle + "/" + sample.Asset + ": " +
                    (sample.Ticks * 1000.0 / System.Diagnostics.Stopwatch.Frequency).ToString("F1") + " ms (" + sample.Count + " sprites)");
        }
    }
}
