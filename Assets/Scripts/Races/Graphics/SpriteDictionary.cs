// Modified for the VoreWar mercenary-company conversion.
// 2026-11-13: Resolve species sprite sheets on demand through the shared artwork cache.
// 2026-11-03: Remove unused retired sprite catalog/loader entries (spec 21).
// See CHANGES.md and License.txt for GPL-3.0 terms.
using UnityEngine;

public class SpriteDictionary : MonoBehaviour
{
    public static Sprite[] SharedMaskParts { get { return AssetBundleLoader.ResolveSprites("SharedMaskParts"); } }
    public Sprite[] Bodies;
    public Sprite[] Hair;
    public Sprite[] Bellies;
    public Sprite[] SmoothBellies;
    public Sprite[] Weapons;

    public Sprite[] BodyAccents;
    
    public Sprite[] Eyes;
    public Sprite[] Legs;
    public Sprite[] Dicks;
    public Sprite[] ErectDicks;
    public Sprite[] Balls;
    public Sprite[] FurryDicks;
    public Sprite[] Breasts;
    public Sprite[] SquishedBreasts;
    public Sprite[] FeaturelessBreasts;
    public Sprite[] Mouths;

    public Sprite[] Eyebrows;

    public Sprite[] FurryHandsAndFeet;
    public Sprite[] FurryTorsos;

    [Header("Clothing")]

    public Sprite[] Loincloths;
    public Sprite[] BikiniBottom;
    public Sprite[] Shorts;
    public Sprite[] Belts;
    public Sprite[] Straps;
    public Sprite[] BikiniTop;
    public Sprite[] Leotards;
    public Sprite[] Rags;
    public Sprite[] BlackTop;
    public static Sprite[] FemaleVillager { get { return AssetBundleLoader.ResolveSprites("FemaleVillager"); } }
    public static Sprite[] MaleVillager { get { return AssetBundleLoader.ResolveSprites("MaleVillager"); } }
    public static Sprite[] MalePlate { get { return AssetBundleLoader.ResolveSprites("MalePlate"); } }
    public static Sprite[] HumanRags { get { return AssetBundleLoader.ResolveSprites("HumanRags"); } }
    public static Sprite[] FemalePlate { get { return AssetBundleLoader.ResolveSprites("FemalePlate"); } }


    public static Sprite[] LizardPeasant { get { return AssetBundleLoader.ResolveSprites("LizardPeasant"); } }
    public static Sprite[] LizardBlackTop { get { return AssetBundleLoader.ResolveSprites("LizardBlackTop"); } }
    public static Sprite[] LizardBikiniTop { get { return AssetBundleLoader.ResolveSprites("LizardBikiniTop"); } }
    public static Sprite[] LizardCrossTop { get { return AssetBundleLoader.ResolveSprites("LizardCrossTop"); } }
    public static Sprite[] LizardLeader { get { return AssetBundleLoader.ResolveSprites("LizardLeader"); } }
    
    public static Sprite[] LizardBone { get { return AssetBundleLoader.ResolveSprites("LizardBone"); } }
    public static Sprite[] LizardLeather { get { return AssetBundleLoader.ResolveSprites("LizardLeather"); } }
    public static Sprite[] LizardCloth { get { return AssetBundleLoader.ResolveSprites("LizardCloth"); } }
    public static Sprite[] LizardsBootyArmor { get { return AssetBundleLoader.ResolveSprites("LizardsBootyArmor"); } }

    public static Sprite[] EquineClothes { get { return AssetBundleLoader.ResolveSprites("EquineClothes"); } }

    public static Sprite[] CowClothing { get { return AssetBundleLoader.ResolveSprites("CowClothing"); } }
    public static Sprite[] CowHoliday { get { return AssetBundleLoader.ResolveSprites("CowHoliday"); } }

    public static Sprite[] RainCoats { get { return AssetBundleLoader.ResolveSprites("RainCoats"); } }

    public static Sprite[] TigerSpecial { get { return AssetBundleLoader.ResolveSprites("TigerSpecial"); } }
    public static Sprite[] CatLeader { get { return AssetBundleLoader.ResolveSprites("CatLeader"); } }

    public static Sprite[] Togas { get { return AssetBundleLoader.ResolveSprites("Togas"); } }
    public static Sprite[] SuccubusDress { get { return AssetBundleLoader.ResolveSprites("SuccubusDress"); } }
    public static Sprite[] SuccubusLeotard { get { return AssetBundleLoader.ResolveSprites("SuccubusLeotard"); } }

    public static Sprite[] SergalClothing { get { return AssetBundleLoader.ResolveSprites("SergalClothing"); } }

    public static Sprite[] PantherBottoms { get { return AssetBundleLoader.ResolveSprites("PantherBottoms"); } }
    public static Sprite[] PantherFOvertops { get { return AssetBundleLoader.ResolveSprites("PantherFOvertops"); } }
    public static Sprite[] PantherFTops { get { return AssetBundleLoader.ResolveSprites("PantherFTops"); } }
    public static Sprite[] PantherGloves { get { return AssetBundleLoader.ResolveSprites("PantherGloves"); } }
    public static Sprite[] PantherHats { get { return AssetBundleLoader.ResolveSprites("PantherHats"); } }
    public static Sprite[] PantherLegs { get { return AssetBundleLoader.ResolveSprites("PantherLegs"); } }
    public static Sprite[] PantherMOvertops { get { return AssetBundleLoader.ResolveSprites("PantherMOvertops"); } }
    public static Sprite[] PantherMTops { get { return AssetBundleLoader.ResolveSprites("PantherMTops"); } }
    public static Sprite[] PantherOnePiece { get { return AssetBundleLoader.ResolveSprites("PantherOnePiece"); } }
    public static Sprite[] PantherOverBottoms { get { return AssetBundleLoader.ResolveSprites("PantherOverBottoms"); } }
    
    public static Sprite[] HumenFundertops { get { return AssetBundleLoader.ResolveSprites("HumenFundertops"); } }
    public static Sprite[] HumenMundertops { get { return AssetBundleLoader.ResolveSprites("HumenMundertops"); } }
    public static Sprite[] HumenFOnePieces { get { return AssetBundleLoader.ResolveSprites("HumenFOnePieces"); } }
    public static Sprite[] HumenUnderbottoms { get { return AssetBundleLoader.ResolveSprites("HumenUnderbottoms"); } }

    public static Sprite SantaHat;

    public static Sprite HatBat;

    public static Sprite[] DeerLeaderClothes { get { return AssetBundleLoader.ResolveSprites("DeerLeaderClothes"); } }

    // Species sprite sheets.
    public static Sprite[] Lizards { get { return AssetBundleLoader.ResolveSprites("Lizards"); } }
    public static Sprite[] LizardsBooty { get { return AssetBundleLoader.ResolveSprites("LizardsBooty"); } }
    public static Sprite[] Slimes { get { return AssetBundleLoader.ResolveSprites("Slimes"); } }
    public static Sprite[] SlimeQueen;
    public static Sprite[] Kangaroos { get { return AssetBundleLoader.ResolveSprites("Kangaroos"); } }
    public static Sprite[] Equines { get { return AssetBundleLoader.ResolveSprites("Equines"); } }
    public static Sprite[] Sergal { get { return AssetBundleLoader.ResolveSprites("Sergal"); } }
    public static Sprite[] Bees1 { get { return AssetBundleLoader.ResolveSprites("Bees1"); } }
    public static Sprite[] Bees2 { get { return AssetBundleLoader.ResolveSprites("Bees2"); } }
    public static Sprite[] Bees3 { get { return AssetBundleLoader.ResolveSprites("Bees3"); } }
    public static Sprite[] Demibats1 { get { return AssetBundleLoader.ResolveSprites("Demibats1"); } }
    public static Sprite[] Demibats2 { get { return AssetBundleLoader.ResolveSprites("Demibats2"); } }
    public static Sprite[] Demibats3 { get { return AssetBundleLoader.ResolveSprites("Demibats3"); } }
    public static Sprite[] Demibats4 { get { return AssetBundleLoader.ResolveSprites("Demibats4"); } }
    public static Sprite[] Avians1 { get { return AssetBundleLoader.ResolveSprites("Avians1"); } }
    public static Sprite[] Avians2 { get { return AssetBundleLoader.ResolveSprites("Avians2"); } }
    public static Sprite[] Avians3 { get { return AssetBundleLoader.ResolveSprites("Avians3"); } }
    public static Sprite[] Avians4 { get { return AssetBundleLoader.ResolveSprites("Avians4"); } }
    public static Sprite[] Demiants1 { get { return AssetBundleLoader.ResolveSprites("Demiants1"); } }
    public static Sprite[] Demiants2 { get { return AssetBundleLoader.ResolveSprites("Demiants2"); } }
    public static Sprite[] Demiants3 { get { return AssetBundleLoader.ResolveSprites("Demiants3"); } }
    public static Sprite[] AntQueen1 { get { return AssetBundleLoader.ResolveSprites("AntQueen1"); } }
    public static Sprite[] AntQueen2 { get { return AssetBundleLoader.ResolveSprites("AntQueen2"); } }
    public static Sprite[] Demifrogs1 { get { return AssetBundleLoader.ResolveSprites("Demifrogs1"); } }
    public static Sprite[] Demifrogs2 { get { return AssetBundleLoader.ResolveSprites("Demifrogs2"); } }
    public static Sprite[] Demifrogs3 { get { return AssetBundleLoader.ResolveSprites("Demifrogs3"); } }
    public static Sprite[] Demifrogs3alt { get { return AssetBundleLoader.ResolveSprites("Demifrogs3alt"); } }
    public static Sprite[] Demifrogs4 { get { return AssetBundleLoader.ResolveSprites("Demifrogs4"); } }
    public static Sprite[] Demifrogs5 { get { return AssetBundleLoader.ResolveSprites("Demifrogs5"); } }
    public static Sprite[] Sharks1 { get { return AssetBundleLoader.ResolveSprites("Sharks1"); } }
    public static Sprite[] Sharks2 { get { return AssetBundleLoader.ResolveSprites("Sharks2"); } }
    public static Sprite[] Sharks3 { get { return AssetBundleLoader.ResolveSprites("Sharks3"); } }
    public static Sprite[] Sharks4 { get { return AssetBundleLoader.ResolveSprites("Sharks4"); } }
    public static Sprite[] Sharks5 { get { return AssetBundleLoader.ResolveSprites("Sharks5"); } }
    public static Sprite[] Sharks6 { get { return AssetBundleLoader.ResolveSprites("Sharks6"); } }
    public static Sprite[] Sharks7 { get { return AssetBundleLoader.ResolveSprites("Sharks7"); } }
    public static Sprite[] Deer1 { get { return AssetBundleLoader.ResolveSprites("Deer1"); } }
    public static Sprite[] Deer2 { get { return AssetBundleLoader.ResolveSprites("Deer2"); } }
    public static Sprite[] Deer3 { get { return AssetBundleLoader.ResolveSprites("Deer3"); } }
    public static Sprite[] Deer4 { get { return AssetBundleLoader.ResolveSprites("Deer4"); } }
    public static Sprite[] Alligators { get { return AssetBundleLoader.ResolveSprites("Alligators"); } }
    public static Sprite[] Hippos { get { return AssetBundleLoader.ResolveSprites("Hippos"); } }
    public static Sprite[] Hippos2 { get { return AssetBundleLoader.ResolveSprites("Hippos2"); } }
    public static Sprite[] Hippos3 { get { return AssetBundleLoader.ResolveSprites("Hippos3"); } }
    public static Sprite[] Komodos1 { get { return AssetBundleLoader.ResolveSprites("Komodos1"); } }
    public static Sprite[] Komodos2 { get { return AssetBundleLoader.ResolveSprites("Komodos2"); } }
    public static Sprite[] Komodos3 { get { return AssetBundleLoader.ResolveSprites("Komodos3"); } }
    public static Sprite[] Komodos4 { get { return AssetBundleLoader.ResolveSprites("Komodos4"); } }
    public static Sprite[] Cockatrice2 { get { return AssetBundleLoader.ResolveSprites("Cockatrice2"); } }
    public static Sprite[] Cockatrice3 { get { return AssetBundleLoader.ResolveSprites("Cockatrice3"); } }
    public static Sprite[] Vargul1 { get { return AssetBundleLoader.ResolveSprites("Vargul1"); } }
    public static Sprite[] Vargul2 { get { return AssetBundleLoader.ResolveSprites("Vargul2"); } }
    public static Sprite[] Vargul3 { get { return AssetBundleLoader.ResolveSprites("Vargul3"); } }
    public static Sprite[] Vargul4 { get { return AssetBundleLoader.ResolveSprites("Vargul4"); } }
    public static Sprite[] Vargul5 { get { return AssetBundleLoader.ResolveSprites("Vargul5"); } }
    public static Sprite[] BadgersBodies { get { return AssetBundleLoader.ResolveSprites("BadgersBodies"); } }
    public static Sprite[] BadgersClothes { get { return AssetBundleLoader.ResolveSprites("BadgersClothes"); } }
    public static Sprite[] BadgersVoreBlack { get { return AssetBundleLoader.ResolveSprites("BadgersVoreBlack"); } }
    public static Sprite[] BadgersVoreWhite { get { return AssetBundleLoader.ResolveSprites("BadgersVoreWhite"); } }

    public static Sprite[] PantherBase { get { return AssetBundleLoader.ResolveSprites("PantherBase"); } }
    public static Sprite[] PantherVoreParts { get { return AssetBundleLoader.ResolveSprites("PantherVoreParts"); } }

    public static Sprite[] Horse { get { return AssetBundleLoader.ResolveSprites("Horse"); } }
    public static Sprite[] HorseClothing { get { return AssetBundleLoader.ResolveSprites("HorseClothing"); } }
    public static Sprite[] HorseExtras1 { get { return AssetBundleLoader.ResolveSprites("HorseExtras1"); } }
    
    public static Sprite[] HumansBodySprites1 { get { return AssetBundleLoader.ResolveSprites("HumansBodySprites1"); } }
    public static Sprite[] HumansBodySprites2 { get { return AssetBundleLoader.ResolveSprites("HumansBodySprites2"); } }
    public static Sprite[] HumansBodySprites3 { get { return AssetBundleLoader.ResolveSprites("HumansBodySprites3"); } }
    public static Sprite[] HumansBodySprites4 { get { return AssetBundleLoader.ResolveSprites("HumansBodySprites4"); } }
    public static Sprite[] HumansBodySprites5 { get { return AssetBundleLoader.ResolveSprites("HumansBodySprites5"); } }
    public static Sprite[] HumansVoreSprites { get { return AssetBundleLoader.ResolveSprites("HumansVoreSprites"); } }
    public static Sprite[] AabayxLeader { get { return AssetBundleLoader.ResolveSprites("AabayxLeader"); } }

    public static Sprite[] Mice1 { get { return AssetBundleLoader.ResolveSprites("Mice1"); } }
    public static Sprite[] Mice2 { get { return AssetBundleLoader.ResolveSprites("Mice2"); } }
    public static Sprite[] MiceFBottoms { get { return AssetBundleLoader.ResolveSprites("MiceFBottoms"); } }
    public static Sprite[] MiceFTops { get { return AssetBundleLoader.ResolveSprites("MiceFTops"); } }
    public static Sprite[] MiceMBottoms { get { return AssetBundleLoader.ResolveSprites("MiceMBottoms"); } }
    public static Sprite[] MiceMTops { get { return AssetBundleLoader.ResolveSprites("MiceMTops"); } }
    public static Sprite[] MiceVore1 { get { return AssetBundleLoader.ResolveSprites("MiceVore1"); } }
    public static Sprite[] MiceVore2 { get { return AssetBundleLoader.ResolveSprites("MiceVore2"); } }
    public static Sprite[] MiceVore3 { get { return AssetBundleLoader.ResolveSprites("MiceVore3"); } }

    public static Sprite[] GnollClothes { get { return AssetBundleLoader.ResolveSprites("GnollClothes"); } }
    public static Sprite[] GnollsBodyParts { get { return AssetBundleLoader.ResolveSprites("GnollsBodyParts"); } }
    public static Sprite[] GnollsVoreParts { get { return AssetBundleLoader.ResolveSprites("GnollsVoreParts"); } }

    public static Sprite[] TaurTorso { get { return AssetBundleLoader.ResolveSprites("TaurTorso"); } }

    public static Sprite[] Lupine1 { get { return AssetBundleLoader.ResolveSprites("Lupine1"); } }
    public static Sprite[] Lupine2 { get { return AssetBundleLoader.ResolveSprites("Lupine2"); } }
    public static Sprite[] LupineClothes { get { return AssetBundleLoader.ResolveSprites("LupineClothes"); } }
    public static Sprite[] LupineClothes2 { get { return AssetBundleLoader.ResolveSprites("LupineClothes2"); } }
    public static Sprite[] LupineVoreSprites { get { return AssetBundleLoader.ResolveSprites("LupineVoreSprites"); } }

    public static Sprite[] JackalMain { get { return AssetBundleLoader.ResolveSprites("JackalMain"); } }
    public static Sprite[] JackalClothes { get { return AssetBundleLoader.ResolveSprites("JackalClothes"); } }
    public static Sprite[] JackalJewel { get { return AssetBundleLoader.ResolveSprites("JackalJewel"); } }

    public static Sprite[] DemidragonBodies { get { return AssetBundleLoader.ResolveSprites("DemidragonBodies"); } }
    public static Sprite[] DemidragonBodies2 { get { return AssetBundleLoader.ResolveSprites("DemidragonBodies2"); } }
    public static Sprite[] DemidragonBreasts { get { return AssetBundleLoader.ResolveSprites("DemidragonBreasts"); } }
    public static Sprite[] DemidragonClothes { get { return AssetBundleLoader.ResolveSprites("DemidragonClothes"); } }
    public static Sprite[] DemidragonClothes2 { get { return AssetBundleLoader.ResolveSprites("DemidragonClothes2"); } }
    public static Sprite[] DemidragonClothes3 { get { return AssetBundleLoader.ResolveSprites("DemidragonClothes3"); } }
    public static Sprite[] DemidragonCustomisation1 { get { return AssetBundleLoader.ResolveSprites("DemidragonCustomisation1"); } }
    public static Sprite[] DemidragonCustomisation2 { get { return AssetBundleLoader.ResolveSprites("DemidragonCustomisation2"); } }
    public static Sprite[] DemidragonCustomisation3 { get { return AssetBundleLoader.ResolveSprites("DemidragonCustomisation3"); } }
    public static Sprite[] DemidragonPatterns { get { return AssetBundleLoader.ResolveSprites("DemidragonPatterns"); } }
    public static Sprite[] DemidragonPatterns2 { get { return AssetBundleLoader.ResolveSprites("DemidragonPatterns2"); } }
    public static Sprite[] DemidragonBelliesBalls { get { return AssetBundleLoader.ResolveSprites("DemidragonBelliesBalls"); } }
    public static Sprite[] Serpents { get { return AssetBundleLoader.ResolveSprites("Serpents"); } }
    public static Sprite[] Wyvern { get { return AssetBundleLoader.ResolveSprites("Wyvern"); } }
    public static Sprite[] WyvernMatron { get { return AssetBundleLoader.ResolveSprites("WyvernMatron"); } }
    public static Sprite[] FeralWolf { get { return AssetBundleLoader.ResolveSprites("FeralWolf"); } }
    public static Sprite[] Harvester { get { return AssetBundleLoader.ResolveSprites("Harvester"); } }
    public static Sprite[] Bat { get { return AssetBundleLoader.ResolveSprites("Bat"); } }
    public static Sprite[] Kobolds { get { return AssetBundleLoader.ResolveSprites("Kobolds"); } }
    public static Sprite[] Dragon { get { return AssetBundleLoader.ResolveSprites("Dragon"); } }
    public static Sprite[] Dragonfly { get { return AssetBundleLoader.ResolveSprites("Dragonfly"); } }
    public static Sprite[] Plant { get { return AssetBundleLoader.ResolveSprites("Plant"); } }
    public static Sprite[] Ant { get { return AssetBundleLoader.ResolveSprites("Ant"); } }
    public static Sprite[] Gryphon { get { return AssetBundleLoader.ResolveSprites("Gryphon"); } }
    public static Sprite[] Griffin { get { return AssetBundleLoader.ResolveSprites("Griffin"); } }
    public static Sprite[] SpitterSlug { get { return AssetBundleLoader.ResolveSprites("SpitterSlug"); } }
    public static Sprite[] SpringSlug { get { return AssetBundleLoader.ResolveSprites("SpringSlug"); } }
    public static Sprite[] RockSlug { get { return AssetBundleLoader.ResolveSprites("RockSlug"); } }
    public static Sprite[] CoralSlug { get { return AssetBundleLoader.ResolveSprites("CoralSlug"); } }
    public static Sprite[] Salamanders { get { return AssetBundleLoader.ResolveSprites("Salamanders"); } }
    public static Sprite[] Mantis { get { return AssetBundleLoader.ResolveSprites("Mantis"); } }
    public static Sprite[] EasternDragon { get { return AssetBundleLoader.ResolveSprites("EasternDragon"); } }
    public static Sprite[] Catfish { get { return AssetBundleLoader.ResolveSprites("Catfish"); } }
    public static Sprite[] WarriorAnt { get { return AssetBundleLoader.ResolveSprites("WarriorAnt"); } }
    public static Sprite[] Gazelle1 { get { return AssetBundleLoader.ResolveSprites("Gazelle1"); } }
    public static Sprite[] Gazelle2 { get { return AssetBundleLoader.ResolveSprites("Gazelle2"); } }
    public static Sprite[] FeralLizards { get { return AssetBundleLoader.ResolveSprites("FeralLizards"); } }
    public static Sprite[] Monitors { get { return AssetBundleLoader.ResolveSprites("Monitors"); } }
    public static Sprite[] Terrorbird { get { return AssetBundleLoader.ResolveSprites("Terrorbird"); } }
    public static Sprite[] Dratopyr { get { return AssetBundleLoader.ResolveSprites("Dratopyr"); } }
    public static Sprite[] FeralLions { get { return AssetBundleLoader.ResolveSprites("FeralLions"); } }
    public static Sprite[] Goodra { get { return AssetBundleLoader.ResolveSprites("Goodra"); } }
    public static Sprite[] FeralHorses { get { return AssetBundleLoader.ResolveSprites("FeralHorses"); } }
    public static Sprite[] FeralFox { get { return AssetBundleLoader.ResolveSprites("FeralFox"); } }
    public static Sprite[] Terminid { get { return AssetBundleLoader.ResolveSprites("Terminid"); } }
    public static Sprite[] Otachi { get { return AssetBundleLoader.ResolveSprites("Otachi"); } }
    public static Sprite[] FeralSlime { get { return AssetBundleLoader.ResolveSprites("FeralSlime"); } }
    public static Sprite[] FeralUmbreon { get { return AssetBundleLoader.ResolveSprites("FeralUmbreon"); } }
    public static Sprite[] Smudger { get { return AssetBundleLoader.ResolveSprites("Smudger"); } }
    public static Sprite[] SpaceCroach { get { return AssetBundleLoader.ResolveSprites("SpaceCroach"); } }
    public static Sprite[] Raiju { get { return AssetBundleLoader.ResolveSprites("Raiju"); } }
    public static Sprite[] Raiju240 { get { return AssetBundleLoader.ResolveSprites("Raiju240"); } }
    public static Sprite[] Utahraptor200 { get { return AssetBundleLoader.ResolveSprites("Utahraptor200"); } }
    public static Sprite[] Utahraptor240A { get { return AssetBundleLoader.ResolveSprites("Utahraptor240A"); } }
    public static Sprite[] Utahraptor240B { get { return AssetBundleLoader.ResolveSprites("Utahraptor240B"); } }
    public static Sprite[] Trex { get { return AssetBundleLoader.ResolveSprites("Trex"); } }
    public static Sprite[] BlackWidow { get { return AssetBundleLoader.ResolveSprites("BlackWidow"); } }
    public static Sprite[] AngelProjectile;


    [Header("Other")]
    public Sprite[] Scat;
    public Sprite[] ScatV2LBack;
    public Sprite[] ScatV2LFront;
    public Sprite[] ScatV2MBack;
    public Sprite[] ScatV2MFront;
    public Sprite[] ScatV2SBack;
    public Sprite[] ScatV2SFront;
    public Sprite[] ScatViralV2LBack;
    public Sprite[] ScatViralV2LFront;
    public Sprite[] ScatViralV2MBack;
    public Sprite[] ScatViralV2MFront;
    public Sprite[] ScatViralV2SBack;
    public Sprite[] ScatViralV2SFront;
    public Sprite[] BirdScat;
    public Sprite[] Bones;
    public Sprite[] CleanDisposalL;
    public Sprite[] CleanDisposalM;
    public Sprite[] CleanDisposalS;
    public Sprite[] SpellIcons;

}
