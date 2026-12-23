// Added by this fork for the VoreWar mercenary-company conversion.
// 2026-12-07: Compare wolf-versus-mantis duels and small-company mantis encounters.
// 2026-12-06: Recheck recent campaign changes, leader focus switching and early enemy caps.
// 2026-12-03: Add focused checks for recovery, encounters, training and mercy offers.
// 2026-12-01: Accept extended campaign experience thresholds in wage checks.
// 2026-12-01: Verify revised vore-rule research fixtures against their simulated starts.
// 2026-12-01: Replay identical deployment and terrain with independent combat random seeds.
// 2026-11-30: Verify calibrated summon, group-magic and animal research battles.
// 2026-11-30: Select animal encounters without sponsored ultimate spells for manual testing.
// 2026-11-30: Measure power-matched summons, their variability and creation time.
// 2026-11-30: Compare leveled melee animals and isolate summon/group-buff contributions.
// 2026-11-30: Select a generated higher-budget formation for human research battles.
// 2026-11-30: Check synthetic battle-recording serialization and isolated replay.
// 2026-11-30: Audit trainer purchase ownership and weapon-ability combat behavior.
// 2026-11-30: Exercise carrier reactions, save persistence and pursuit risk in a synthetic battle.
// 2026-11-30: Compare weapon abilities in paired enemy loadout studies.
// 2026-11-29: Compare curated animal roles in leveled mixed formations.
// 2026-11-29: Compare summon behavior in varied synthetic squad sizes.
// 2026-11-29: Verify absorption does not restore predator health.
// 2026-11-29: Verify summoned unit levels and safely track freed prey in battle measurements.
// 2026-11-29: Verify new group buffs and ranged-only protection in synthetic combat.
// 2026-11-29: Replay prior battles with appropriate high-level utility spellbooks.
// 2026-11-29: Equip advanced mage books in high-level challenge fixtures.
// 2026-11-29: Compare substantially stronger enemy forces for human challenge research.
// 2026-11-29: Compare mirrored companies and varied tactical matchups.
// 2026-11-28: Measure experimental high-VOR enemy captures and carrier movement.
// 2026-11-28: Check all regular enemy levels and measure digestion timing.
// 2026-11-28: Record individual experience in synthetic battle snapshots.
// 2026-11-28: Replay research fixtures with current health and varied battle seeds.
// 2026-11-28: Measure attack and spell previews against replayed research fixtures.
// 2026-11-28: Check isolated research battle fixtures and animal generation.
// 2026-11-28: Compare generated force budgets independently from enemy levels.
// 2026-11-27: Calibrate unshielded losses with restored synthetic company fixtures.
// 2026-11-27: Compare current contract battles with a synthetic company protection allowance.
// 2026-11-23: Compare natural late offers and the provisional difficulty ramp.
// 2026-11-23: Audit concentration against naturally offered and generated contracts.
// 2026-11-23: Compare concentration across varied synthetic squad sizes and levels.
// 2026-11-23: Check shared summon limits and synthetic battle-save restoration.
// 2026-11-22: Compare advanced mage loadouts and per-unit power alongside progression audits.
// 2026-11-22: Verify earned-level wages, armored Vindication and progression; replay synthetic stalls.
// 2026-11-21: Run synthetic full-size squads on requested campaign terrain.
// 2026-11-21: Trace long-running synthetic battles and label the experimental tuning package.
// 2026-11-20: Compare eight-member squad compositions and wider stat and armor samples.
// 2026-11-20: Measure comparable specialization and offensive-stat effectiveness in native combat.
// 2026-11-20: Check mage recruit equipment, spell pricing and save preservation.
// 2026-11-20: Check battlefield sizing and current spell and saved-weapon range rules.
// 2026-11-20: Handle road encounters that automatically advance past the battle summary.
// 2026-11-20: Check fractional hit carry through a synthetic battle snapshot and save round trip.
// 2026-11-20: Measure either side's incapacitation and deployment with configurable synthetic map sizes.
// 2026-11-20: Await staged audio and keep reflected generation and requested seed ranges current.
// 2026-11-09: Wait for asynchronous synthetic saves in current native auto-resolve measurements.
// 2026-11-09: Pass the optional enemy flag explicitly in synthetic reflected character creation.
// 2026-11-06: Compare synthetic spellbook and bow loadouts in native battles (spec 40C).
// 2026-11-05: Run connected native campaign economy histories and boundary checks (spec 38 phase B).
// 2026-11-05: Diagnose cleanup backtracking and replay exact companies after Flight retirement.
// 2026-11-05: Add exact mitigation tables and paired armor-only calibration batches (spec 38 phase A).
// 2026-11-05: Verify the requested 10/20/30 HP recovery rates (spec 36).
// 2026-11-05: Trace cleanup stalls and measure revised injury/HP recovery.
// 2026-11-04: Seeded native battle/economy measurements using preserved synthetic campaigns (spec 34 slice 6).
// 2026-11-04: Compare the actual auto-resolve path and save writes for the reported slowdown.
// See CHANGES.md and License.txt for GPL-3.0 terms; inherited notices remain applicable.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using OdinSerializer;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Editor-only measurements use isolated synthetic fixtures and retain their files.
[InitializeOnLoad]
public static partial class CompanyBalanceAudit
{
    const string Key = "CompanyBalanceAudit";
    const BindingFlags Flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;
    static IEnumerator work;
    static Report report;
    static GameManager gm;
    static CompanyCampaignView view;
    static object oldWorld, oldConfig;
    static Rand oldRandom;
    static UnityEngine.Random.State oldUnityRandom;
    static string reportName="report.json";
    static bool nativeTurbo;
    static bool calibration;
    static readonly Dictionary<string,object> oldPreferences = new Dictionary<string,object>();
    static readonly Dictionary<object, float> oldArmorEvasion = new Dictionary<object, float>();
    [Serializable] public sealed class UnitRow
    { public string id,race,stats,gear,weapons; public int side,level,hp,maxHp,injuries; public bool digested,fled; public double healthyPower,experience; }
    [Serializable] public sealed class Recovery
    { public string mode; public int days,wagesPaid,debt,departures,newOldInjuries,treatment; public bool ready; }
    [Serializable] public sealed class Battle
    {
        public string scenario,folder,error,outcome;
        public int seed,rating,companyCount,enemyCount,rounds,steps,downedCompany,downedEnemies,digestedCompany,digestedEnemies,
            fledCompany,fledEnemies,permanentLosses,newInjuries,goldReward,revivalCost,gearValue,fixtureFunding,setupSpent;
        public int weaponHits,weaponMisses,spells,swallows,escapes,opportunities,enemyDamageToCompany,mostDamageToOneMember,lastActionRound,roundsAfterLastAction;
        public int livingCompanyCaptures, carrierMovesAway, carrierMovesCloser, carrierMovesOther;
        public int carrierThreatenedRetreats;
        public int pursuitRiskyPlans;
        public int enemyPushCasts, enemyPushMoves, enemyCalledCasts;
        public int firstAllDownedOrSwallowedRound,firstNoActiveEnemyRound,firstCompanyDownedOrSwallowedRound,firstSideDownedOrSwallowedRound,initialClosestDistance,companyFormationWidth,enemyFormationWidth,mapSize;
        public double companyPower,enemyPower,seconds;
        public int autoResolveSaveFiles;
        public long autoResolveSaveBytes;
        public int[] finalRandomState;
        public bool normalTurnSaved,normalSaveValid,resultSaved,resultSaveValid;
        public double resultSaveSeconds;
        public bool completed,paid,ended,leaderDigested;
        public List<UnitRow> initial = new List<UnitRow>(), final = new List<UnitRow>(), settled = new List<UnitRow>();
        public List<Recovery> recovery = new List<Recovery>();
    }
    [Serializable] public sealed class Economy
    { public string scenario,debtPolicy; public int seed,days,rewardEveryDays,rewardRating,goldEarned,wagesPaid,finalGold,debt,departures,notices; }
    [Serializable] public sealed class RecoverySample
    { public string rules,grade,mode; public bool treated; public int hpDays,injuryDays,readyDays; }
    [Serializable] public sealed class Report
    {
        public bool complete;
        public string directory,error;
        public List<Battle> battles = new List<Battle>();
        public List<Economy> economy = new List<Economy>();
        public List<string> assumptions = new List<string>();
        public List<RecoverySample> recoverySamples = new List<RecoverySample>();
        public string calibrationMath;
        public string calibrationVariant;
        public string enemyReference;
        public float[] lightArmorTotals = new float[3];
        public int calibrationChecks;
    }
    sealed class Scenario
    {
        public string name; public int level=1,leaderLevel=1,rating=1,gear,slugs;
        public int[] roles=new[]{0,1,2}; public float hp=1; public bool injury,road,light;
        public bool armorOnly;
        public int armorSlot = -1;
        public int enemyDamageBonus;
        public float enemyAccuracyBonus;
        public string spellReview;
        public string researchSnapshot, researchMassBook, weaponStudy, summonStudy;
        public bool oneBowUpgrade;
        public bool wolfDuel;
        public int[] fixedEnemyRaces; public int fixedEnemyRating;
        public double auditBudget, auditRelativeBudget; public int auditEnemyRating;
        public string naturalOffer; public int naturalDay, naturalReputation, naturalWins, forcedAuditRating;
    }
    static CompanyBalanceAudit() { EditorApplication.update += Update; }
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/base.unity");
        SessionState.SetBool(Key,true);EditorApplication.isPlaying=true;
    }
    static void Update()
    {
        int exit=SessionState.GetInt(Key+".exit",0);
        if(exit!=0 && !EditorApplication.isPlayingOrWillChangePlaymode)
        {SessionState.EraseInt(Key+".exit");EditorApplication.Exit(exit-1);return;}
        if(!SessionState.GetBool(Key,false) || !EditorApplication.isPlaying)return;
        try {if(work==null)work=RunAll();if(!work.MoveNext())Finish(null);}
        catch(Exception ex){Finish(ex);}
    }
    static Type T(string name) {return typeof(GameManager).Assembly.GetType(name,true);}
    static object G(object obj,string name)
    {var type=obj as Type??obj.GetType();var f=type.GetField(name,Flags);return f!=null?f.GetValue(obj is Type?null:obj):type.GetProperty(name,Flags).GetValue(obj is Type?null:obj,null);}
    static void S(object obj,string name,object value)
    {var type=obj as Type??obj.GetType();var f=type.GetField(name,Flags);if(f!=null)f.SetValue(obj is Type?null:obj,value);else type.GetProperty(name,Flags).SetValue(obj is Type?null:obj,value,null);}
    static object C(object obj,string name,params object[] args)
    {var type=obj as Type??obj.GetType();return type.GetMethods(Flags).First(m=>m.Name==name && m.GetParameters().Length==args.Length).Invoke(obj is Type?null:obj,args);}
    static IList L(object obj,string name) {return (IList)G(obj,name);}
    static string StartingConditions(TacticalMode mode)
    {
        var tiles = (TacticalTileType[,])G(mode, "tiles");
        var blocked = (bool[,])G(mode, "BlockedTile");
        var fingerprint = new System.Text.StringBuilder();
        fingerprint.Append(tiles.GetLength(0)).Append('x').Append(tiles.GetLength(1)).Append('\n');
        for (int x = 0; x < tiles.GetLength(0); x++) for (int y = 0; y < tiles.GetLength(1); y++)
            fingerprint.Append((int)tiles[x,y]).Append(':').Append(blocked[x,y] ? 1 : 0).Append(',');
        foreach (var actor in L(mode, "units").Cast<Actor_Unit>())
            fingerprint.Append('\n').Append(actor.Unit.Side).Append(':').Append(actor.Unit.Race).Append(':').Append(actor.Unit.Level)
                .Append(':').Append(actor.Unit.Name).Append(':').Append(actor.Position.x).Append(':').Append(actor.Position.y)
                .Append(':').Append(actor.Unit.Health).Append(':').Append(actor.Unit.Mana);
        return fingerprint.ToString();
    }
    static string Id(object obj) {return (string)G(obj,"Id");}
    static Unit U(object obj) {return (Unit)G(obj,"Unit");}
    static byte[] Encode(object state) {return (byte[])C(T("CompanyCampaignSave"),"Encode",state);}
    static object Clone(object state) {return C(T("CompanyCampaignSave"),"Decode",Encode(state));}
    static void Preference(string name,object value)
    {oldPreferences[name]=G(T("Config"),name);S(T("Config"),name,value);}
    static void WriteReport() {File.WriteAllText(Path.Combine(report.directory,reportName),JsonUtility.ToJson(report,true));}
    static void Finish(Exception ex)
    {
        SessionState.SetBool(Key,false);
        try
        {
            if(report!=null){report.complete=ex==null;report.error=ex==null?null:ex.ToString();WriteReport();}
            if (economicReport != null && report != null) WriteEconomy();
            if(ex!=null)UnityEngine.Debug.LogError("Balance driver failed: "+ex);
            foreach(var pair in oldPreferences)S(T("Config"),pair.Key,pair.Value);
            foreach (var pair in oldArmorEvasion) S(pair.Key, "Evasion", pair.Value);
            if(oldConfig!=null)S(T("Config"),"World",oldConfig);
            if(oldWorld!=null)S(typeof(State),"World",oldWorld);
            if(oldRandom!=null)State.Rand=oldRandom;
            UnityEngine.Random.state=oldUnityRandom;
        }
        finally {SessionState.SetInt(Key+".exit",ex==null?1:2);EditorApplication.isPlaying=false;}
    }
    static IEnumerator RunAll()
    {
        for(int i=0;i<12;i++)yield return null;
        gm=UnityEngine.Object.FindObjectOfType<GameManager>();
        int audioWait = 0;
        while (!(bool)G(gm.SoundManager, "audioReady"))
        {
            if (++audioWait > 10000) throw new InvalidOperationException("Battle audio did not finish initializing for the synthetic audit.");
            yield return null;
        }
        gm.enabled=false;
        view=(CompanyCampaignView)G(gm.Start_Mode,"CompanySaveView");view.enabled=false;
        if (Environment.GetCommandLineArgs().Contains("-balanceRangeCheck"))
        {
            if ((int)C(T("TacticalMode"), "AutomaticBattlefieldSize", 6) != 18 ||
                (int)C(T("TacticalMode"), "AutomaticBattlefieldSize", 16) != 22)
                throw new Exception("Automatic battlefield sizing is incorrect.");
            var bow = C(T("CompanyEquipment"), "Create", "weapon.bow");
            C(bow, "SetCompanyRange", 6);
            C(T("CompanyEquipment"), "BindCompanyItem", bow);
            if ((int)G(bow, "Range") != 4) throw new Exception("Saved bow range was not updated.");
            var slug = C(T("CompanyEquipment"), "Create", "natural.slug");
            if ((int)G(slug, "Range") != 4) throw new Exception("Spitter Slug range is incorrect.");
            var spells = (IDictionary)G(T("SpellList"), "SpellDict");
            foreach (DictionaryEntry entry in spells)
                if ((int)G(G(entry.Value, "Range"), "Max") > 5)
                    throw new Exception("A spell exceeds the maximum range: " + entry.Key);
        }
        string analyze=StringArgument("-balanceAnalyze");
        if(analyze!=null)
        {
            string path=Path.GetFullPath(analyze),logs=Path.GetFullPath("Logs")+Path.DirectorySeparatorChar;
            if(!path.StartsWith(logs,StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("Analysis inputs must be preserved synthetic reports under Logs.");
            var loaded=JsonUtility.FromJson<Report>(File.ReadAllText(path));
            if(loaded==null || !Path.GetFullPath(loaded.directory).StartsWith(logs,StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("Analysis output must stay under project Logs.");
            report=loaded;reportName="enriched-report.json";
        }
        else report=new Report{directory=Path.GetFullPath("Logs/balance34f-"+Guid.NewGuid().ToString("N"))};
        Directory.CreateDirectory(report.directory);
        File.WriteAllText("Logs/balance34f-latest.txt",report.directory);
        S(T("CompanyCampaignSave"),"DiagnosticDirectory",report.directory);
        oldWorld=State.World;oldConfig=G(T("Config"),"World");oldRandom=State.Rand;oldUnityRandom=UnityEngine.Random.state;
        var copied=SerializationUtility.DeserializeValue<WorldConfig>(SerializationUtility.SerializeValue((WorldConfig)oldConfig,DataFormat.Binary),DataFormat.Binary);
        int mapSize = IntArgument("-balanceMapSize", 16);
        if (mapSize < 8 || mapSize > 60) throw new ArgumentOutOfRangeException("Synthetic map size must be between 8 and 60.");
        S(T("Config"),"World",copied);S(copied,"AutoScaleTactical",Environment.GetCommandLineArgs().Contains("-balanceNaturalContracts"));S(copied,"TacticalSizeX",mapSize);S(copied,"TacticalSizeY",mapSize);
        Preference("WatchAIBattles",true);Preference("SkipAIOnlyStats",false);Preference("AutoUseAI",false);
        if (Environment.GetCommandLineArgs().Contains("-balanceCampaignFollowup"))
        {
            VerifyCampaignFollowup(); report.complete = true; WriteReport(); yield break;
        }
        if (Environment.GetCommandLineArgs().Contains("-balanceTrainerCheck"))
        {
            VerifyTrainer(); report.complete = true; WriteReport(); yield break;
        }
        if (Environment.GetCommandLineArgs().Contains("-balanceDigestionPacing"))
        {
            var asset = Resources.Load<TextAsset>("ResearchBattles/round3-3");
            if (asset == null) throw new Exception("Missing digestion fixture.");
            var campaign = C(T("CompanyCampaignSave"), "Decode", asset.bytes);
            var battleView = G(gm.Start_Mode, "CompanySaveView"); C(battleView, "StartResearchBattle", campaign);
            var actors = L(gm.TacticalMode, "units").Cast<Actor_Unit>().ToArray();
            var predator = actors.First(a => a.Unit.Side == 0 && a.Unit.Predator);
            var target = actors.First(a => a.Unit.Side == 1 && !a.Unit.HasTrait(Traits.SoftBody));
            target.Unit.SetStatBase(Stat.Strength, 15);
            int strength = target.Unit.GetStat(Stat.Strength);
            predator.Unit.SetStatBase(Stat.Voracity, strength);
            if (predator.Unit.GetStat(Stat.Voracity) != strength) throw new Exception("Digestion fixture could not match stats.");
            S(G(G(predator.Unit, "TraitBoosts"), "Outgoing"), "DigestionRate", 1f);
            S(G(G(target.Unit, "TraitBoosts"), "Incoming"), "DigestionRate", 1f);
            C(predator.PredatorComponent, "ForceConsume", target, Enum.Parse(T("PreyLocation"), "stomach"));
            var prey = G(target, "SelfPrey");
            int immunity = (int)G(G(target.Unit, "TraitBoosts"), "DigestionImmunityTurns");
            var output = new List<string>();
            foreach (int level in new[] {1, 5, 10})
            {
                target.Unit.SetLevel(level); predator.Unit.SetLevel(level);
                var damage = new List<int>();
                for (int turn = 0; turn < 6; turn++)
                {
                    S(prey, "TurnsDigested", immunity + turn);
                    damage.Add((int)C(predator.PredatorComponent, "CalculateDigestionDamage", prey));
                }
                output.Add("level=" + level + " HP=" + target.Unit.MaxHealth + " damage=" + string.Join(",", damage.Select(d => d.ToString()).ToArray()));
                foreach (int percent in new[] {10,20,30,40,50})
                {
                    int required = (int)Math.Ceiling(target.Unit.MaxHealth * percent / 100.0), total = 0, turns = 0;
                    while (turns < damage.Count && total < required) total += damage[turns++];
                    output.Add(percent + "%=" + turns + " damaging turns");
                    if (total < required || turns != percent / 10 + 1) throw new Exception("Unexpected digestion duration at level " + level + ", " + percent + "%: " + turns);
                }
            }
            File.WriteAllLines(Path.Combine(report.directory, "digestion-pacing.txt"), output.ToArray());
            C(G(gm, "CompanyBattle"), "AbandonForLoad"); gm.Start_Mode.ReturnToStart();
            report.complete = true; WriteReport(); yield break;
        }
        if (Environment.GetCommandLineArgs().Contains("-balanceEarnedWageCheck"))
        {
            VerifyEarnedWages();
            WriteReport();
            yield break;
        }
        if (Environment.GetCommandLineArgs().Contains("-balanceMageRecruitCheck"))
        {
            VerifyMageRecruit();
            if (Environment.GetCommandLineArgs().Contains("-balanceMageRecruitOnly")) { WriteReport(); yield break; }
        }
        if (Environment.GetCommandLineArgs().Contains("-balanceGeneratorStress"))
        {
            var output = new System.Text.StringBuilder("budget,seed,power,count,milliseconds,error\n");
            foreach (int budget in new[]{1000, 1250})
                foreach (int seed in Enumerable.Range(7901, 4))
                {
                    var state = C(T("CompanyCampaign"), "Generate", seed, false);
                    var timer = System.Diagnostics.Stopwatch.StartNew();
                    try
                    {
                        S(T("CompanyContracts"), "ForceBudgetAuditOverride", (double?)budget);
                        S(T("CompanyContracts"), "EnemyRatingAuditOverride", (int?)10);
                        object[] args = {state, 12, false, null};
                        var generated = ((IEnumerable)C(T("CompanyContracts"), "Generate", args)).Cast<object>().ToArray();
                        timer.Stop();
                        double power = (double)C(T("CompanyPower"), "Force", (object)generated.Select(U).ToArray());
                        output.AppendLine(budget + "," + seed + "," + power.ToString("F2", CultureInfo.InvariantCulture) + "," + generated.Length + "," + timer.ElapsedMilliseconds + ",");
                    }
                    catch (Exception ex) { timer.Stop(); output.AppendLine(budget + "," + seed + ",,," + timer.ElapsedMilliseconds + "," + ex.GetBaseException().Message.Replace(',', ';')); }
                    finally { S(T("CompanyContracts"), "ForceBudgetAuditOverride", null); S(T("CompanyContracts"), "EnemyRatingAuditOverride", null); }
                }
            File.WriteAllText(Path.Combine(report.directory, "generation-stress.csv"), output.ToString());
            report.complete = true; WriteReport(); yield break;
        }
        if (Environment.GetCommandLineArgs().Contains("-balanceGeneratorBench"))
        {
            var output = new System.Text.StringBuilder("rating,seed,boss,budget,power,count,maxRegularDifference,milliseconds,error\n");
            foreach (int rating in new[] { 1, 2, 4, 8, 12, 20 })
                foreach (int seed in Enumerable.Range(8301, 8))
                    foreach (bool boss in rating == 1 ? new[]{false} : new[]{false,true})
                    {
                        var state = C(T("CompanyCampaign"), "Generate", seed, false);
                        var timer = System.Diagnostics.Stopwatch.StartNew();
                        try
                        {
                            object[] args = {state, rating, boss, null};
                            var generated = ((IEnumerable)C(T("CompanyContracts"), "Generate", args)).Cast<object>().ToArray();
                            timer.Stop();
                            double power = (double)C(T("CompanyPower"), "Force", (object)generated.Select(U).ToArray());
                            var regular = generated.Where(c => Id(c) != (string)args[3]).Select(c => U(c).Level).ToArray();
                            int delta = regular.Length < 2 ? 0 : regular.Max() - regular.Min();
                            if (delta > 3) throw new InvalidOperationException("Regular enemy levels exceed the allowed three-level range.");
                            output.AppendLine(rating + "," + seed + "," + boss + "," + C(T("CompanyContracts"), "Budget", rating) + "," + power.ToString("F2", CultureInfo.InvariantCulture) + "," + generated.Length + "," + delta + "," + timer.ElapsedMilliseconds + ",");
                        }
                        catch (Exception ex) { timer.Stop(); output.AppendLine(rating + "," + seed + "," + boss + ",,,,," + timer.ElapsedMilliseconds + "," + ex.GetBaseException().Message.Replace(',', ';')); }
                    }
            File.WriteAllText(Path.Combine(report.directory, "generation-benchmark.csv"), output.ToString());
            report.complete = true; WriteReport(); yield break;
        }
        if (Environment.GetCommandLineArgs().Contains("-balancePacingProfile"))
        {
            var lines = new List<string> { "setup,attackerSide,attackerRace,attackerLevel,attack,weaponId,weaponDamage,attackStat,targetRace,targetLevel,targetHP,targetArmor,accuracy,rawDamage,normalDamage,criticalDamage,grazeDamage" };
            for (int index = 1; index <= 3; index++)
            {
                var asset = Resources.Load<TextAsset>("ResearchBattles/setup" + index);
                if (asset == null) throw new Exception("Missing pacing fixture " + index);
                var campaign = C(T("CompanyCampaignSave"), "Decode", asset.bytes);
                var view = G(gm.Start_Mode, "CompanySaveView"); C(view, "StartResearchBattle", campaign);
                var session = G(gm, "CompanyBattle");
                var actors = L(gm.TacticalMode, "units").Cast<Actor_Unit>().ToArray();
                foreach (var attacker in actors)
                    foreach (var target in actors.Where(a => a.Unit.Side != attacker.Unit.Side))
                        foreach (bool ranged in new[]{false,true})
                        {
                            if (ranged && attacker.BestRanged == null) continue;
                            float chance = (float)C(target, "GetAttackChance", attacker, ranged, false, 0f, -1);
                            int normal = (int)C(attacker, "PreviewWeaponDamageAgainstTarget", target, ranged, 1f, false);
                            int critical = (int)C(attacker, "PreviewWeaponDamageAgainstTarget", target, ranged, (float)G(T("Config"), "CritDamageMod"), false);
                            int graze = (int)C(attacker, "PreviewWeaponDamageAgainstTarget", target, ranged, (float)G(T("Config"), "GrazeDamageMod"), false);
                            int armor = (int)C(T("CompanyEquipment"), "ArmorClass", target.Unit);
                            var weapon = ranged ? attacker.BestRanged : attacker.BestMelee;
                            double raw = (double)C(attacker, "WeaponDamagePrecise", target, ranged, 1f, false, false);
                            int attackStat = attacker.Unit.GetStat(ranged ? Stat.Agility : Stat.Strength);
                            lines.Add(index + "," + attacker.Unit.Side + "," + attacker.Unit.Race + "," + attacker.Unit.Level + "," + (ranged ? "ranged" : "melee") + "," + (weapon == null ? "" : (string)G(weapon, "CompanyDefinitionId")) + "," + (weapon == null ? 0 : weapon.Damage) + "," + attackStat + "," + target.Unit.Race + "," + target.Unit.Level + "," + target.Unit.MaxHealth + "," + armor + "," + chance.ToString("F3", CultureInfo.InvariantCulture) + "," + raw.ToString("F3", CultureInfo.InvariantCulture) + "," + normal + "," + critical + "," + graze);
                        }
                C(session, "AbandonForLoad"); gm.Start_Mode.ReturnToStart(); yield return null;
            }
            File.WriteAllLines(Path.Combine(report.directory, "pacing-weapon-previews.csv"), lines.ToArray());
            report.complete = true; WriteReport(); yield break;
        }
        if (Environment.GetCommandLineArgs().Contains("-balanceRecordingCheck"))
        {
            var asset = Resources.Load<TextAsset>("ResearchBattles/round10-1");
            var campaign = C(T("CompanyCampaignSave"), "Decode", asset.bytes);
            C(view, "StartResearchBattle", campaign);
            var session = G(gm, "CompanyBattle");
            var actors = L(gm.TacticalMode, "units").Cast<Actor_Unit>().ToArray();
            actors[0].Unit.Health = Math.Max(1, actors[0].Unit.Health - 3);
            C(session, "Capture");
            var original = C(T("CompanySnapshot"), "Take", campaign);
            var settings = new Dictionary<string, object>();
            var worldConfig = G(T("Config"), "World");
            foreach (var field in typeof(WorldConfig).GetFields(Flags))
                if (!field.IsStatic && (field.FieldType.IsPrimitive || field.FieldType.IsEnum || field.FieldType == typeof(string)))
                    settings[field.Name] = field.GetValue(worldConfig);
            var record = Activator.CreateInstance(T("CompanyBattleRecording"), true);
            S(record, "Campaign", original); S(record, "WorldSettings", settings);
            S(record, "ContentToggles", new Dictionary<string, bool>((Dictionary<string, bool>)G(worldConfig, "Toggles")));
            var request = Activator.CreateInstance(T("CompanySaveWorker").GetNestedType("Request", Flags), true);
            S(request, "State", original); S(request, "Recording", record); S(request, "RecordingDirectory", report.directory);
            C(T("CompanySaveWorker"), "WriteRecording", request);
            string path = Directory.GetFiles(report.directory, "*.vwbattle").Single();
            var loaded = C(T("ResearchBattleMenu"), "ReadRecording", path);
            var saved = G(loaded, "Campaign");
            C(T("CompanyBattleSnapshot"), "RequirePreserved", original, saved);
            var configured = C(T("ResearchBattleMenu"), "RecordingConfig", loaded, worldConfig);
            foreach (var pair in settings)
                if (!Equals(typeof(WorldConfig).GetField(pair.Key, Flags).GetValue(configured), pair.Value))
                    throw new Exception("Recorded world setting changed: " + pair.Key);
            C(session, "AbandonForLoad"); gm.Start_Mode.ReturnToStart();
            var configBefore = worldConfig; S(T("Config"), "World", configured);
            C(view, "StartRecordedBattle", saved);
            var replay = G(gm, "CompanyBattle");
            if (replay == null || !(bool)G(replay, "IsResearch")) throw new Exception("Recording was not isolated.");
            C(replay, "Capture");
            C(T("CompanyBattleSnapshot"), "RequirePreserved", original, saved);
            C(replay, "Autosave", false);
            C(replay, "Complete", L(gm.TacticalMode, "units").Cast<Actor_Unit>().ToArray(), false);
            C(view, "Update");
            S(T("Config"), "World", configBefore);
            if (G(gm, "CompanyBattle") != null || gm.CurrentScene != gm.Start_Mode) throw new Exception("Recorded battle did not return to menu.");
            File.WriteAllText(Path.Combine(report.directory, "recording-check.txt"), "Recorded, restored and replayed a damaged synthetic company; settings and tactical state preserved; isolated return succeeded.");
            report.complete = true; WriteReport(); yield break;
        }
        if (Environment.GetCommandLineArgs().Contains("-balanceResearchCheck"))
        {
            var lines = new List<string>();
            for (int index = 1; index <= 3; index++)
            {
                var asset = Resources.Load<TextAsset>("ResearchBattles/round15-" + index);
                if (asset == null) throw new Exception("Research setup asset missing: " + index);
                var campaign = C(T("CompanyCampaignSave"), "Decode", asset.bytes);
                var view = G(gm.Start_Mode, "CompanySaveView");
                C(view, "StartResearchBattle", campaign);
                var session = G(gm, "CompanyBattle");
                if (session == null || !(bool)G(session, "IsResearch")) throw new Exception("Research session did not start: " + index);
                var actors = L(gm.TacticalMode, "units").Cast<Actor_Unit>().ToArray();
                int company = actors.Count(a => a.Unit.Side == 0), enemies = actors.Count(a => a.Unit.Side == 1);
                if (company != 3 || enemies != 1)
                    throw new Exception("Unexpected research battle roster: " + index + " " + company + " vs " + enemies);
                int targetLevel = index == 1 ? 1 : index == 2 ? 3 : 5;
                if (!actors.Any(a => a.Unit.Side == 1 && a.Unit.Race == Race.Mantis && a.Unit.Level == targetLevel)) throw new Exception("Expected Mantis level " + targetLevel);
                string reference = index == 1 ? "Logs/balance34f-5cf7b91b452d436ba6035f16d8ef0ace/5203-company-l1-mantis-l1/initial-company.bin" :
                    index == 2 ? "Logs/balance34f-5cf7b91b452d436ba6035f16d8ef0ace/5208-company-l3-mantis-l3/initial-company.bin" :
                    "Logs/balance34f-5cf7b91b452d436ba6035f16d8ef0ace/5201-company-l3-mantis-l5/initial-company.bin";
                if (!asset.bytes.SequenceEqual(File.ReadAllBytes(reference)))
                    throw new Exception("Research snapshot differs from the original simulation: " + index);
                C(session, "Autosave", false);
                C(session, "Complete", actors, false);
                C(view, "Update");
                if (G(gm, "CompanyBattle") != null || gm.CurrentScene != gm.Start_Mode)
                    throw new Exception("Research session did not return safely to the menu.");
                lines.Add("Setup " + index + ": " + company + " vs " + enemies + "; isolated session started and returned to menu.");
                yield return null;
            }
            File.WriteAllLines(Path.Combine(report.directory, "research-check.txt"), lines.ToArray());
            report.complete = true; WriteReport(); yield break;
        }
        if (Environment.GetCommandLineArgs().Contains("-balanceAnimalGrowthCheck"))
        {
            var lines = new List<string> { "species,level,str,agi,int,vor" };
            foreach (Race race in new[]{Race.SpitterSlugs,Race.SpringSlugs,Race.FeralWolves,Race.CoralSlugs,Race.Mantis,Race.RockSlugs})
            {
                var state = C(T("CompanyCampaign"), "Generate", 8131, false);
                var unit = U(C(T("CompanyContracts"), "Enemy", state, race, 1));
                var stats = new[]{Stat.Strength,Stat.Agility,Stat.Intelligence,Stat.Voracity};
                for (int level = 1; level <= 10; level++)
                {
                    if (unit.Level != level) throw new Exception("Animal level mismatch: " + race);
                    var current = stats.Select(s => unit.GetStatBase(s)).ToArray();
                    if (level == 1 || level == 6 || level == 10)
                        lines.Add(race + "," + level + "," + string.Join(",", current.Select(x => x.ToString()).ToArray()));
                    if (level == 10) break;
                    C(T("WarbandStats"), "LevelAnimal", unit);
                    var next = stats.Select(s => unit.GetStatBase(s)).ToArray();
                    int primary = race == Race.SpitterSlugs ? 1 : 0;
                    if (Enumerable.Range(0, 4).Any(i => next[i] < current[i] + 1) ||
                        next[primary] < current[primary] + 2 || next[3] < current[3] + 2)
                        throw new Exception("Missing expected animal stat growth: " + race + " level " + level);
                }
            }
            File.WriteAllLines(Path.Combine(report.directory, "animal-growth.csv"), lines.ToArray());
            report.complete = true; WriteReport(); yield break;
        }
        if (Environment.GetCommandLineArgs().Contains("-balanceSummonCalibration"))
        {
            Activator.CreateInstance(typeof(World), Flags, null, new[] { G(T("CompanyEquipment"), "Repository") }, null);
            var lines = new List<string> { "level,kind,int,target,species,summon_level,power,elapsed_ms" };
            var all = ((IEnumerable)C(T("SpeciesPolicy"), "GetAvailable", Enum.Parse(T("SpeciesUse"), "CreatureSummon"))).Cast<Race>().ToArray();
            if (all.Length < 1) throw new Exception("No animals available to summon.");
            if ((int)C(G(typeof(State), "RaceSettings"), "GetBaseAP", Race.RockSlugs) != 1)
                throw new Exception("Official Rock Slug AP is not 1.");
            foreach (string id in new[] { "spell.summon", "spell.massvalor", "spell.massshield" })
                if ((int)G(C(T("CompanyEquipment"), "Find", id), "Cost") != 1000)
                    throw new Exception("Ultimate spellbook price is incorrect: " + id);
            foreach (string name in new[] { "Summon", "MassValor", "MassShield" })
                if ((int)G(G(T("SpellList"), name), "ManaCost") != 48)
                    throw new Exception("Ultimate spell mana cost is incorrect: " + name);
            foreach (int level in new[] { 5, 10 })
                foreach (string kind in new[] { "mage", "weak-mage", "warrior" })
                    for (int seed = 33001; seed < 33011; seed++)
                    {
                        State.Rand = new Rand(seed);
                        var campaign = C(T("CompanyCampaign"), "Generate", seed, false);
                        var person = C(T("CompanyEconomy"), "Create", campaign, kind == "warrior" ? Race.Gnolls : Race.Lizards,
                            kind == "warrior" ? 0 : 2, false, level, false, null);
                        var caster = U(person);
                        int intelligence = kind == "weak-mage" ? 10 : 10 + 4 * (level - 1);
                        caster.SetStatBase(Stat.Intelligence, intelligence);
                        double target = (double)C(T("WarbandStats"), "SummonPowerTarget", caster);
                        var watch = Stopwatch.StartNew();
                        var animal = (Unit)C(T("SpellList"), "CreatePowerMatchedAnimal", caster, all);
                        watch.Stop();
                        double power = (double)C(T("CompanyPower"), "Healthy", animal);
                        if (animal == null || animal.Level < 1 || animal.Level > level + 5 || animal.Health != animal.MaxHealth)
                            throw new Exception("Power-matched summon is invalid.");
                        if (animal.Race == Race.RockSlugs && (int)C(G(animal, "SpeciesSettings"), "GetBaseAP", Race.RockSlugs) != 1)
                            throw new Exception("Newly generated Rock Slug does not have 1 AP.");
                        lines.Add(level + "," + kind + "," + intelligence + "," + target.ToString("F2", CultureInfo.InvariantCulture) + "," + animal.Race + "," + animal.Level + "," + power.ToString("F2", CultureInfo.InvariantCulture) + "," + watch.Elapsed.TotalMilliseconds.ToString("F2", CultureInfo.InvariantCulture));
                    }
            var exampleState = C(T("CompanyCampaign"), "Generate", 33999, false);
            var exampleCaster = U(C(T("CompanyEconomy"), "Create", exampleState, Race.Lizards, 2, false, 6, false, null));
            exampleCaster.SetStatBase(Stat.Intelligence, 30);
            foreach (Race race in all)
            {
                var animal = (Unit)C(T("SpellList"), "CreatePowerMatchedAnimal", exampleCaster, new[] { race });
                if (animal.Race != race || (race == Race.RockSlugs && (int)C(G(animal, "SpeciesSettings"), "GetBaseAP", race) != 1))
                    throw new Exception("Forced-species summon is incorrect: " + race);
                lines.Add("6,forced-mage,30," + ((double)C(T("WarbandStats"), "SummonPowerTarget", exampleCaster)).ToString("F2", CultureInfo.InvariantCulture) + "," + race + "," + animal.Level + "," + ((double)C(T("CompanyPower"), "Healthy", animal)).ToString("F2", CultureInfo.InvariantCulture) + ",0");
            }
            File.WriteAllLines(Path.Combine(report.directory, "summon-calibration.csv"), lines.ToArray());
            report.complete = true; WriteReport(); yield break;
        }
        if (Environment.GetCommandLineArgs().Contains("-balanceAnimalProfile"))
        {
            var profile = new System.Text.StringBuilder("species,count,min,mean,max,level4mean\n");
            foreach (Race race in new[]{Race.SpitterSlugs,Race.SpringSlugs,Race.FeralWolves,Race.CoralSlugs,Race.Mantis,Race.RockSlugs,Race.Avians,Race.Gnolls,Race.Lizards})
            {
                var scores = new List<double>();
                var leveled = new List<double>();
                for (int seed = 8101; seed < 8121; seed++)
                {
                    var state = C(T("CompanyCampaign"), "Generate", seed, false);
                    var enemy = C(T("CompanyContracts"), "Enemy", state, race, 1);
                    scores.Add((double)C(T("CompanyContracts"), "Power", U(enemy)));
                    if (C(T("SpeciesPolicy"), "GetKind", race).ToString() == "Animal")
                    {
                        var advanced = C(T("CompanyContracts"), "AnimalEnemyAtLevel", state, race, 4);
                        if (U(advanced).Level != 4) throw new Exception("Animal level generation did not reach level 4: " + race);
                        leveled.Add((double)C(T("CompanyContracts"), "Power", U(advanced)));
                    }
                }
                profile.AppendLine(race + "," + scores.Count + "," + scores.Min().ToString("F2", CultureInfo.InvariantCulture) + "," + scores.Average().ToString("F2", CultureInfo.InvariantCulture) + "," + scores.Max().ToString("F2", CultureInfo.InvariantCulture) + "," + (leveled.Count == 0 ? "" : leveled.Average().ToString("F2", CultureInfo.InvariantCulture)));
            }
            File.WriteAllText(Path.Combine(report.directory, "animal-power.csv"), profile.ToString());
            report.complete = true; WriteReport(); yield break;
        }
        nativeTurbo=Environment.GetCommandLineArgs().Contains("-balanceTurbo");
        calibration=Environment.GetCommandLineArgs().Contains("-balanceCalibration");
        if (Environment.GetCommandLineArgs().Contains("-balanceEconomy"))
        {
            var economy = EconomyCampaigns();
            while (economy.MoveNext()) yield return economy.Current;
            yield break;
        }
        if(Environment.GetCommandLineArgs().Contains("-balanceRecovery"))
        { RecoveryFixtures();WriteReport();yield break; }
        if(analyze!=null)
        {
            if (Environment.GetCommandLineArgs().Contains("-balanceSpellReport"))
            {
                foreach (var row in report.battles.Where(b => b.completed)) WriteSpellBreakdown(row);
                report.assumptions.Add("Spell breakdown counts logged spell hits, misses and other recorded spell events, not casts or unlogged ground effects.");
                WriteReport(); yield break;
            }
            foreach(var row in report.battles.Where(b=>b.completed))Enrich(row);
            report.assumptions.Add("Derived log timing is the final hit/miss/spell/swallow/escape round; subsequent rounds can include movement, support actions, digestion or a stall. Settled snapshots come from the canonical post-result save, not detached pre-settlement actors.");
            WriteReport();yield break;
        }
        report.assumptions.AddRange(new[]{"Native AI controls both sides; standard synthetic cases use seeded " + mapSize + "x" + mapSize + " grass maps. Natural-contract cases use automatic battlefield sizing and generated target terrain. No inference about optimal human play.",
            "Paired contract fixtures share enemy and battle seeds. Roles/species are coupled: Gnoll melee, Avian ranged, Lizard magic.",
            "Premium fixtures receive explicit synthetic capital; their setup cost is reported, not treated as earned campaign money.",
            "Fresh contract fixtures use current production nominal rewards; frozen replay states preserve their original quotes. Road fixtures use production travel-event generation; fixed swarms are labelled stress cases.",
            nativeTurbo ? "Actual synchronous TurboMode is measured, including any production save writes. Normal turn saving is checked before simulation; recovery/economy branches are omitted." : "Stepped turbo runs use production autosave suppression. Native victory/settlement runs explicitly each step with the real company session installed.",
            "Camp/town/treatment recovery are cloned counterfactuals; relocation is free in this benchmark, not a gameplay rule. Travel/deadline assumptions are reported separately.",
            "Recovery repays affordable full individual debts in roster order; economy reports compare this explicit policy with ignoring debt. Notice dismissal does not alter game debt rules. All files are synthetic and retained."});
        if (StringArgument("-balanceMageBook") != null)
            report.assumptions.Add("Synthetic advanced mage loadout: each level 5/10 mage is equipped with " + StringArgument("-balanceMageBook") + " in slot 2 without requiring the current town rotation; costs are not subtracted.");
        if (Environment.GetCommandLineArgs().Contains("-balanceMatchPower"))
            report.assumptions.Add("Contract rating aims for the company's estimated power but is capped at 20, the reputation offer ceiling; this is a synthetic comparison, not an actual offered contract.");
        if (Environment.GetCommandLineArgs().Contains("-balanceEightVsEight"))
            report.assumptions.Add("Synthetic 8v8 stress: generated enemies are padded to eight with level-matched Gnolls; not representative of normal generated force budgets. Terrain index=" + IntArgument("-balanceTerrain", 0));
        if (Environment.GetCommandLineArgs().Contains("-balanceCandidate"))
            report.assumptions.Add("Editor-only experimental tuning package enabled: accuracy, damage, mana, and target-aware AI spell estimates. Player builds are unchanged.");
        if (Environment.GetCommandLineArgs().Contains("-balanceNeutralShift"))
            report.assumptions.Add("Synthetic neutral-shift tags remove the default +1 accuracy shift only; this is not a production balance change. Other tag-shift modifiers are not represented in this experiment.");
        var scenarios=new[]{
            new Scenario{name="starter-mixed-r1"},new Scenario{name="starter-melee-r1",roles=new[]{0,0,0}},
            new Scenario{name="starter-ranged-r1",roles=new[]{1,1,1}},new Scenario{name="starter-magic-r1",roles=new[]{2,2,2}},
            new Scenario{name="starter-mixed-r2",rating=2},
            new Scenario{name="veteran-heavy1-r4",level=5,leaderLevel=5,rating=4,gear=1},
            new Scenario{name="veteran-heavy2-r4",level=5,leaderLevel=5,rating=4,gear=2},
            new Scenario{name="veteran-heavy3-r4",level=5,leaderLevel=5,rating=4,gear=3},
            new Scenario{name="veteran-light2-r4",level=5,leaderLevel=5,rating=4,gear=2,light=true},
            new Scenario{name="healthy-mixed-r2",level=3,leaderLevel=3,rating=2},
            new Scenario{name="wounded-mixed-r2",level=3,leaderLevel=3,rating=2,hp=.45f,injury=true},
            new Scenario{name="road-starter",road=true},new Scenario{name="road-balanced",road=true,level=3,leaderLevel=3},
            new Scenario{name="road-strong-leader",road=true,leaderLevel=8},
            new Scenario{name="road-wounded",road=true,level=3,leaderLevel=3,hp=.60f},
            new Scenario{name="stress-five-slugs",road=true,slugs=5},new Scenario{name="stress-seven-slugs",road=true,slugs=7}};
        if (Environment.GetCommandLineArgs().Contains("-balanceSquadReview"))
        {
            var squadCases = new List<Scenario>();
            foreach (int level in new[] { 1, 5, 10 })
            {
                int rating = level == 1 ? 4 : level == 5 ? 7 : 10;
                squadCases.Add(new Scenario { name = "squad-mixed-l" + level, roles = new[] { 0, 0, 0, 0, 1, 1, 2, 2 }, level = level, leaderLevel = level, rating = rating });
                squadCases.Add(new Scenario { name = "squad-ranged-l" + level, roles = new[] { 0, 0, 1, 1, 1, 1, 2, 2 }, level = level, leaderLevel = level, rating = rating });
                squadCases.Add(new Scenario { name = "squad-melee-l" + level, roles = new[] { 0, 0, 0, 0, 0, 0, 1, 2 }, level = level, leaderLevel = level, rating = rating });
            }
            if (Environment.GetCommandLineArgs().Contains("-balanceSquadGear"))
                foreach (var item in squadCases) item.gear = item.level >= 10 ? 2 : item.level >= 5 ? 1 : 0;
            scenarios = squadCases.ToArray();
            report.assumptions.Add("Eight-member squads receive synthetic funding and face fixed-rating forces; first member is the versatile leader. Roles are species-coupled and loadouts follow production recruit generation.");
        }
        if (Environment.GetCommandLineArgs().Contains("-balanceConcentrationReview"))
        {
            scenarios = new[] {
                new Scenario { name="concentration-close-4v6", roles=new[]{0,0,1,2}, level=3, leaderLevel=3, fixedEnemyRaces=new[]{0,0,1,1,2,3}, fixedEnemyRating=2 },
                new Scenario { name="concentration-close-6v4", roles=new[]{0,0,1,1,2,2}, fixedEnemyRaces=new[]{0,0,1,2}, fixedEnemyRating=3 },
                new Scenario { name="concentration-close-ranged", roles=new[]{0,1,1,1,1,2}, level=3, leaderLevel=3, fixedEnemyRaces=new[]{0,0,1,1,2,3}, fixedEnemyRating=3 },
                new Scenario { name="concentration-close-melee", roles=new[]{0,0,0,0,1,2}, level=3, leaderLevel=3, fixedEnemyRaces=new[]{0,0,1,1,2,3}, fixedEnemyRating=3 },
                new Scenario { name="concentration-3v3-l1", roles=new[]{0,1,2}, fixedEnemyRaces=new[]{0,1,2}, fixedEnemyRating=1 },
                new Scenario { name="concentration-3v6-l1", roles=new[]{0,1,2}, fixedEnemyRaces=new[]{0,0,1,1,2,3}, fixedEnemyRating=1 },
                new Scenario { name="concentration-6v3-l1", roles=new[]{0,0,1,1,2,2}, fixedEnemyRaces=new[]{0,1,2}, fixedEnemyRating=1 },
                new Scenario { name="concentration-6v6-l1", roles=new[]{0,0,1,1,2,2}, fixedEnemyRaces=new[]{0,0,1,1,2,3}, fixedEnemyRating=1 },
                new Scenario { name="concentration-8v4-l1", roles=new[]{0,0,0,1,1,1,2,2}, fixedEnemyRaces=new[]{0,1,2,3}, fixedEnemyRating=1 },
                new Scenario { name="concentration-4v8-l1", roles=new[]{0,0,1,2}, fixedEnemyRaces=new[]{0,0,0,1,1,2,2,3}, fixedEnemyRating=1 },
                new Scenario { name="concentration-6v3-elite-enemy", roles=new[]{0,0,1,1,2,2}, fixedEnemyRaces=new[]{0,1,2}, fixedEnemyRating=7 },
                new Scenario { name="concentration-3elite-v6", roles=new[]{0,1,2}, level=5, leaderLevel=5, gear=1, fixedEnemyRaces=new[]{0,0,1,1,2,3}, fixedEnemyRating=1 },
                new Scenario { name="concentration-6v6-l5", roles=new[]{0,0,1,1,2,2}, level=5, leaderLevel=5, gear=1, fixedEnemyRaces=new[]{0,0,1,1,2,3}, fixedEnemyRating=5 },
                new Scenario { name="concentration-4elite-v8", roles=new[]{0,0,1,2}, level=5, leaderLevel=5, gear=1, fixedEnemyRaces=new[]{0,0,0,1,1,2,2,3}, fixedEnemyRating=1 }
            };
            report.assumptions.Add("Concentration validation uses deliberately constructed enemy rosters, not generated contract offers. Enemy sapients range from rating minus two through rating; slugs are level one. Companies contain a versatile leader and species-coupled roles. Tier-one company equipment is sponsored in level-five cases.");
        }
        if (Environment.GetCommandLineArgs().Contains("-balanceNaturalContracts"))
        {
            scenarios = new[] {
                new Scenario { name="natural-challenge-early", roles=new[]{0,1,2}, naturalOffer="hard", naturalDay=15, naturalReputation=4, naturalWins=3 },
                new Scenario { name="natural-challenge-mid", roles=new[]{0,0,1,2}, level=3, leaderLevel=3, naturalOffer="hard", naturalDay=35, naturalReputation=15, naturalWins=10 },
                new Scenario { name="natural-challenge-boss", roles=new[]{0,0,1,2}, level=3, leaderLevel=3, naturalOffer="boss", naturalDay=35, naturalReputation=15, naturalWins=10 },
                new Scenario { name="natural-challenge-late", roles=new[]{0,0,1,1,2,2}, level=5, leaderLevel=5, gear=1, naturalOffer="hard", naturalDay=70, naturalReputation=30, naturalWins=25 },
                new Scenario { name="natural-milestone-day75", roles=new[]{0,0,0,1,1,1,2,2}, level=10, leaderLevel=10, gear=2, naturalOffer="hard", naturalDay=75, naturalReputation=30, naturalWins=25 },
                new Scenario { name="natural-milestone-day125", roles=new[]{0,0,0,1,1,1,2,2}, level=10, leaderLevel=10, gear=2, naturalOffer="hard", naturalDay=125, naturalReputation=30, naturalWins=25 },
                new Scenario { name="natural-ramp-day100-easy", roles=new[]{0,0,0,1,1,1,2,2}, level=10, leaderLevel=10, gear=2, naturalOffer="easy", naturalDay=100, naturalReputation=30, naturalWins=25 },
                new Scenario { name="natural-ramp-day100-hard", roles=new[]{0,0,0,1,1,1,2,2}, level=10, leaderLevel=10, gear=2, naturalOffer="hard", naturalDay=100, naturalReputation=30, naturalWins=25 },
                new Scenario { name="natural-ramp-day150-easy", roles=new[]{0,0,0,1,1,1,2,2}, level=10, leaderLevel=10, gear=2, naturalOffer="easy", naturalDay=150, naturalReputation=30, naturalWins=25 },
                new Scenario { name="natural-ramp-day150-hard", roles=new[]{0,0,0,1,1,1,2,2}, level=10, leaderLevel=10, gear=2, naturalOffer="hard", naturalDay=150, naturalReputation=30, naturalWins=25 },
                new Scenario { name="natural-four-candidate-r2", roles=new[]{0,0,1,2}, level=3, leaderLevel=3, naturalOffer="hard", naturalDay=15, naturalReputation=4, naturalWins=3, forcedAuditRating=2 },
                new Scenario { name="natural-four-candidate-r3", roles=new[]{0,0,1,2}, level=3, leaderLevel=3, naturalOffer="hard", naturalDay=15, naturalReputation=4, naturalWins=3, forcedAuditRating=3 },
                new Scenario { name="natural-four-candidate-r4", roles=new[]{0,0,1,2}, level=3, leaderLevel=3, naturalOffer="hard", naturalDay=15, naturalReputation=4, naturalWins=3, forcedAuditRating=4 },
                new Scenario { name="natural-focused-opening-r2", roles=new[]{1,1,0}, level=2, leaderLevel=2, naturalOffer="opening-hard" },
                new Scenario { name="natural-focused-four-early", roles=new[]{0,0,1,2}, level=3, leaderLevel=3, naturalOffer="hard", naturalDay=15, naturalReputation=4, naturalWins=3 },
                new Scenario { name="natural-opening", roles=new[]{1,1,0}, naturalOffer="opening" },
                new Scenario { name="natural-opening-r2", roles=new[]{1,1,0}, naturalOffer="opening-hard" },
                new Scenario { name="natural-early-easy", roles=new[]{0,0,1,1,2}, level=3, leaderLevel=3, naturalOffer="easy", naturalDay=15, naturalReputation=4, naturalWins=3 },
                new Scenario { name="natural-early-hard", roles=new[]{0,0,1,1,2}, level=3, leaderLevel=3, naturalOffer="hard", naturalDay=15, naturalReputation=4, naturalWins=3 },
                new Scenario { name="natural-mid-easy", roles=new[]{0,0,0,1,1,2}, level=5, leaderLevel=5, gear=1, naturalOffer="easy", naturalDay=35, naturalReputation=15, naturalWins=10 },
                new Scenario { name="natural-mid-hard", roles=new[]{0,0,0,1,1,2}, level=5, leaderLevel=5, gear=1, naturalOffer="hard", naturalDay=35, naturalReputation=15, naturalWins=10 },
                new Scenario { name="natural-mid-boss", roles=new[]{0,0,0,1,1,2}, level=5, leaderLevel=5, gear=1, naturalOffer="boss", naturalDay=35, naturalReputation=15, naturalWins=10 },
                new Scenario { name="natural-late-easy", roles=new[]{0,0,0,1,1,1,2,2}, level=10, leaderLevel=10, gear=2, naturalOffer="easy", naturalDay=70, naturalReputation=30, naturalWins=25 },
                new Scenario { name="natural-late-hard", roles=new[]{0,0,0,1,1,1,2,2}, level=10, leaderLevel=10, gear=2, naturalOffer="hard", naturalDay=70, naturalReputation=30, naturalWins=25 }
            };
            report.assumptions.Add("Synthetic campaign milestones and sponsored equipment; town offers and forces are produced by the normal offer, acceptance and battle preparation code. Hard/easy select the highest/lowest available non-boss offer. Boss selects the naturally offered boss contract. Terrain is the target tile's generated terrain; battle maps use automatic sizing. This is not a simulated campaign history.");
        }
        if (Environment.GetCommandLineArgs().Contains("-balanceLossCalibration"))
        {
            if (!Environment.GetCommandLineArgs().Contains("-balanceNaturalContracts"))
                throw new ArgumentException("Loss calibration requires -balanceNaturalContracts.");
            var cases = new List<Scenario> {
                new Scenario { name="loss-opening-r1", roles=new[]{1,1,0}, naturalOffer="opening" }
            };
            foreach (int rating in new[] { 2, 4, 6, 8, 10, 12 })
                cases.Add(new Scenario { name="loss-early-r" + rating, roles=new[]{0,0,1,2}, level=3, leaderLevel=3,
                    naturalOffer="hard", naturalDay=15, naturalReputation=4, naturalWins=3, forcedAuditRating=rating });
            foreach (int rating in new[] { 4, 6, 8, 10, 12, 14 })
                cases.Add(new Scenario { name="loss-mid-r" + rating, roles=new[]{0,0,0,1,1,2}, level=5, leaderLevel=5, gear=1,
                    naturalOffer="hard", naturalDay=35, naturalReputation=15, naturalWins=10, forcedAuditRating=rating });
            foreach (int rating in new[] { 12, 16, 20, 24, 28, 32 })
                cases.Add(new Scenario { name="loss-late-r" + rating, roles=new[]{0,0,0,1,1,1,2,2}, level=10, leaderLevel=10, gear=2,
                    naturalOffer="hard", naturalDay=100, naturalReputation=30, naturalWins=25, forcedAuditRating=rating });
            scenarios = cases.ToArray();
            report.assumptions.Add("Unshielded restoration calibration: each rating uses a freshly regenerated seeded company and resets its HP, injuries, equipment and losses; snapshots are independent battles rather than a continuous campaign. Ratings are forced for experimental comparison and may not be available from actual offers. Sponsored later equipment and artificial campaign milestones do not represent player purchasing or progress.");
        }
        if (Environment.GetCommandLineArgs().Contains("-balanceLossRefine"))
        {
            if (!Environment.GetCommandLineArgs().Contains("-balanceNaturalContracts"))
                throw new ArgumentException("Loss refinement requires -balanceNaturalContracts.");
            var cases = new List<Scenario>();
            foreach (int stage in new[] { 2, 3, 4 })
            {
                int level = stage + 1;
                int firstRating = stage == 2 ? 5 : stage == 3 ? 7 : 9;
                for (int rating = firstRating; rating <= firstRating + 2; rating++)
                    cases.Add(new Scenario { name="refine-target" + stage + "-enemy" + rating,
                        roles=new[]{0,0,1,2}, level=level, leaderLevel=level, naturalOffer="hard",
                        naturalDay=15, naturalReputation=4, naturalWins=3, forcedAuditRating=rating, oneBowUpgrade=true });
            }
            scenarios = cases.ToArray();
            report.assumptions.Add("Refinement uses restored, healthy synthetic four-member companies at assumed levels 3/4/5 for displayed ratings 2/3/4, with one purchased tier-I bow and otherwise starter equipment. Enemy ratings are forced calibration parameters, not actual displayed offers; costs, losses and rewards do not carry into later fights. Samples are unshielded and are not campaign histories.");
        }
        if (Environment.GetCommandLineArgs().Contains("-balanceLossComposition"))
        {
            var cases = new List<Scenario>();
            foreach (int stage in new[] { 2, 3, 4 })
            {
                int level = stage + 1;
                foreach (int sapients in new[] { 4, 5, 6 })
                    foreach (int animals in new[] { 1, 2 })
                    {
                        if (sapients + animals > 8) continue;
                        var races = Enumerable.Range(0, sapients).Select(i => i % 3).Concat(Enumerable.Repeat(3, animals)).ToArray();
                        cases.Add(new Scenario { name="mix-target" + stage + "-s" + sapients + "a" + animals,
                            roles=new[]{0,0,1,2}, level=level, leaderLevel=level, rating=stage,
                            fixedEnemyRaces=races, fixedEnemyRating=level, oneBowUpgrade=true });
                    }
            }
            scenarios = cases.ToArray();
            report.assumptions.Add("Composition sensitivity only: restored healthy four-member level-3/4/5 companies with one upgraded bow versus manually assembled 4–6 sapients and 1–2 animals. Sapient levels are generated within two levels below the company level; these are not normal generated contracts and can exceed their rating budget. No shield or loss carryover.");
        }
        if (Environment.GetCommandLineArgs().Contains("-balanceRelativeSweep"))
        {
            var cases = new List<Scenario>();
            foreach (int stage in new[] { 2, 3, 10 })
                foreach (int percent in new[] { 60, 75, 90 })
                    cases.Add(new Scenario { name="relative-level" + stage + "-p" + percent,
                        roles=stage == 2 ? new[]{1,1,0} : stage == 3 ? new[]{0,0,1,2} : new[]{0,0,0,1,1,1,2,2},
                        level=stage, leaderLevel=stage, rating=stage == 10 ? 12 : 2, gear=stage == 10 ? 2 : 0,
                        auditRelativeBudget=percent / 100.0, auditEnemyRating=stage, oneBowUpgrade=stage != 10 });
            scenarios = cases.ToArray();
            report.assumptions.Add("Relative-power sensitivity only: healthy three-level-2, four-level-3, and sponsored eight-level-10 companies against normally generated enemy rosters at 60/75/90 percent of company power. Levels, gear, fixed budgets, and composition are diagnostic, not real campaign projections. No shield or carryover.");
        }
        if (Environment.GetCommandLineArgs().Contains("-balanceMantisStudy"))
        {
            var cases = new List<Scenario>();
            foreach (int level in new[] { 1, 3, 5, 10 })
                cases.Add(new Scenario { name = "wolf-v-mantis-l" + level, roles = new[] { 0 }, level = level, leaderLevel = level,
                    rating = level, wolfDuel = true, fixedEnemyRaces = new[] { 8 }, fixedEnemyRating = level });
            foreach (int level in new[] { 1, 3, 5 })
                foreach (int count in new[] { 2, 3 })
                    cases.Add(new Scenario { name = count + "-wolves-v-mantis-l" + level, roles = Enumerable.Repeat(0, count).ToArray(), level = level, leaderLevel = level,
                        rating = level, wolfDuel = true, fixedEnemyRaces = new[] { 8 }, fixedEnemyRating = level });
            foreach (int teamLevel in new[] { 1, 3 })
                foreach (int enemyLevel in new[] { 1, 3, 5 })
                    cases.Add(new Scenario { name = "company-l" + teamLevel + "-mantis-l" + enemyLevel,
                        roles = new[] { 2, 0, 1 }, level = teamLevel, leaderLevel = teamLevel, rating = enemyLevel,
                        fixedEnemyRaces = new[] { 8 }, fixedEnemyRating = enemyLevel });
            scenarios = cases.ToArray();
            if (Environment.GetCommandLineArgs().Contains("-balanceWolfPacks")) scenarios = scenarios.Where(s => s.wolfDuel && s.roles.Length > 1).ToArray();
            report.assumptions.Add("Independent native AI trials: equal-level wolf versus Mantis, and healthy three-member mage/warrior/archer companies versus one Mantis at controlled levels. The AI does not predict human tactics. Fixtures ignore campaign level restrictions for measurement.");
        }
        if (Environment.GetCommandLineArgs().Contains("-balanceAnimalDuels") || Environment.GetCommandLineArgs().Contains("-balanceAnimalDuelsAdvanced"))
        {
            var duels = new List<Scenario>();
            bool advanced = Environment.GetCommandLineArgs().Contains("-balanceAnimalDuelsAdvanced");
            foreach (int level in advanced ? new[] { 5, 10 } : new[] { 1, 5, 10 })
                foreach (int animal in new[] { 4, 5, 6, 7, 8 })
                    foreach (int equipment in advanced ? new[] { level == 5 ? 2 : 3 } : new[] { 0, 1 })
                        duels.Add(new Scenario { name="duel-l"+level+"-animal"+animal+"-gear"+equipment,
                            roles=new[]{0}, level=level, leaderLevel=level, rating=level, gear=equipment,
                            fixedEnemyRaces=new[]{animal}, fixedEnemyRating=level });
            scenarios = duels.ToArray();
            report.assumptions.Add("One ordinary Gnoll warrior, not a leader, versus one animal of the same level. Gear 0 is starting equipment; gear 1–3 is a matching full warrior loadout. Native AI on both sides; no summon, company bonus, or campaign progression.");
        }
        if (Environment.GetCommandLineArgs().Contains("-balancePlaytestGenerated"))
        {
            scenarios = new[] { new Scenario { name="playtest-generated", roles=new[]{0,0,0,1,1,2},
                level=8, leaderLevel=8, rating=10, gear=2, auditRelativeBudget=IntArgument("-balancePlaytestBudget", 115) / 100.0, auditEnemyRating=10 } };
            report.assumptions.Add("Generated force with a controlled relative budget against a healthy six-member company; not a naturally offered contract or a prediction of human success.");
        }
        if (Environment.GetCommandLineArgs().Contains("-balanceHardStudy"))
        {
            scenarios = new[] { 135, 155, 175 }.Select(percent => new Scenario {
                name="hard-level10-p" + percent, roles=new[]{0,0,0,1,1,1,2,2},
                level=10, leaderLevel=10, rating=12, gear=2,
                auditRelativeBudget=percent / 100.0, auditEnemyRating=percent == 135 ? 12 : percent == 155 ? 15 : 20
            }).ToArray();
            report.assumptions.Add("Independent healthy level-10 companies versus experimental enemy budgets; these are not normal contract offers or forecasts of human performance.");
        }
        if (Environment.GetCommandLineArgs().Contains("-balanceSummonImpact"))
        {
            var cases = new List<Scenario>();
            foreach (string layout in new[] { "slug", "mixed" })
                foreach (string magic in new[] { "baseline", "summon", "valor", "both" })
                    cases.Add(new Scenario { name="summon-impact-"+layout+"-"+magic, summonStudy=magic,
                        researchSnapshot=layout == "slug" ? "Logs/balance34f-d88ee78d09e84cb19ce13def0c00e983/12301-animal-slug-mix/initial-company.bin" :
                            "Logs/balance34f-e505e7959d9f4b3a8dc91e1f9629bf07/12503-animal-mantis-wolf/initial-company.bin" });
            scenarios = cases.ToArray();
            report.assumptions.Add("Matched fixed rosters: company mage receives baseline Bolt and Shield, or trades books for Summon, Mass Valor, or both. The opposing formation is identical at the start. Same seed is not identical random events once actions diverge.");
        }
        if (Environment.GetCommandLineArgs().Contains("-balanceWeaponAbilityStudy"))
        {
            var cases = new List<Scenario>();
            foreach (string layout in new[]{"slug", "mixed"})
                foreach (string ability in new[]{"none", "push", "called", "both"})
                    cases.Add(new Scenario { name="ability-" + layout + "-" + ability, weaponStudy=ability,
                        researchSnapshot=layout == "slug" ? "Logs/balance34f-d88ee78d09e84cb19ce13def0c00e983/12301-animal-slug-mix/initial-company.bin" :
                            "Logs/balance34f-e505e7959d9f4b3a8dc91e1f9629bf07/12503-animal-mantis-wolf/initial-company.bin" });
            scenarios = cases.ToArray();
            report.assumptions.Add("Paired fixed starting rosters: enemy sapients with eligible weapons receive the selected abilities in free spell slots. Same battle seed initially, but random sequences diverge during combat. No human-performance claim or campaign economy simulation.");
        }
        if (Environment.GetCommandLineArgs().Contains("-balanceAnimalRolesStudy"))
        {
            scenarios = new[] {
                new Scenario { name="animal-slug-mix", roles=new[]{0,0,1,2}, level=6, leaderLevel=6, rating=7, gear=1, fixedEnemyRaces=new[]{0,1,2,3,5}, fixedEnemyRating=7 },
                new Scenario { name="animal-mantis-wolf", roles=new[]{0,0,0,1,1,2}, level=8, leaderLevel=8, rating=9, gear=2, fixedEnemyRaces=new[]{0,0,0,1,2,5,7,8}, fixedEnemyRating=9 }
            };
            report.assumptions.Add("Synthetic mixed formations include explicitly leveled animals; mage equipment is sponsored and results do not model campaign economics.");
        }
        if (Environment.GetCommandLineArgs().Contains("-balanceSummonVariety"))
        {
            scenarios = new[] {
                new Scenario { name="summon-four-v-five", roles=new[]{0,0,1,2}, level=6, leaderLevel=6, rating=7, gear=1, fixedEnemyRaces=new[]{0,0,1,2,3}, fixedEnemyRating=7 },
                new Scenario { name="summon-six-v-six", roles=new[]{0,0,0,1,1,2}, level=8, leaderLevel=8, rating=9, gear=2, fixedEnemyRaces=new[]{0,0,0,1,2,0}, fixedEnemyRating=12 }
            };
            report.assumptions.Add("Synthetic midgame formations with a sponsored summon and group-buff book; no artificial combat bonus or carryover.");
        }
        if (Environment.GetCommandLineArgs().Contains("-balanceBuffStudy"))
        {
            scenarios = new[] {
                new Scenario { name="utility-balanced", researchSnapshot="Logs/balance34f-02bfaddaeb6a472995eb69148fcbb75b/11301-relative-level10-p90/initial-company.bin", researchMassBook="spell.massshield" },
                new Scenario { name="utility-rematch", researchSnapshot="Logs/balance34f-4b7bd917894f4f16bc226531d969b0a2/11501-hard-level10-p135/initial-company.bin", researchMassBook="spell.massdeflect" },
                new Scenario { name="utility-contested", researchSnapshot="Logs/balance34f-e6383ae0ce6541c5a18bda43a1cb6423/11401-hard-level10-p120/initial-company.bin", researchMassBook="spell.massdeflect" }
            };
            report.assumptions.Add("Fixed prior synthetic rosters replayed with summon, control and group buff books; no artificial company bonus. Not a campaign forecast.");
        }
        if (Environment.GetCommandLineArgs().Contains("-balanceMirror"))
        {
            scenarios = new[] {
                new Scenario { name="mirror-four-l3", roles=new[]{0,0,1,2}, level=3, leaderLevel=3, rating=3 },
                new Scenario { name="mirror-six-l5", roles=new[]{0,0,0,1,1,2}, level=5, leaderLevel=5, rating=5, gear=1 }
            };
            report.assumptions.Add("Experimental mirror battles clone the company's units, stats, traits, levels and equipment onto the enemy side; names and sides differ. These are not naturally generated contracts.");
        }
        if (Environment.GetCommandLineArgs().Contains("-balanceBudgetSweep"))
        {
            var cases = new List<Scenario>();
            foreach (int size in new[] { 3, 4 })
                foreach (int enemyRating in new[] { 2, 3 })
                    foreach (int budget in new[] { 95, 115, 135, 155, 175 })
                        cases.Add(new Scenario { name="budget-n" + size + "-level" + enemyRating + "-p" + budget,
                            roles=size == 3 ? new[]{1,1,0} : new[]{0,0,1,2},
                            level=size == 3 ? 2 : 3, leaderLevel=size == 3 ? 2 : 3, rating=2,
                            auditBudget=budget, auditEnemyRating=enemyRating, oneBowUpgrade=true });
            scenarios = cases.ToArray();
            report.assumptions.Add("Editor-only generated-force budget sweep: independently vary enemy budget and maximum generation rating against healthy three-level-2 or four-level-3 companies with one upgraded bow. Rating 2 is a label; forces and budgets are synthetic. No shield or loss carryover.");
        }
        if (Environment.GetCommandLineArgs().Contains("-balanceSmallComposition"))
        {
            var cases = new List<Scenario>();
            foreach (int sapients in new[] { 3, 4, 5 })
                foreach (int animals in new[] { 1, 2 })
                {
                    var races = Enumerable.Range(0, sapients).Select(i => i % 3).Concat(Enumerable.Repeat(3, animals)).ToArray();
                    cases.Add(new Scenario { name="small-s" + sapients + "a" + animals,
                        roles=new[]{1,1,0}, level=2, leaderLevel=2, rating=2,
                        fixedEnemyRaces=races, fixedEnemyRating=3, oneBowUpgrade=true });
                }
            scenarios = cases.ToArray();
            report.assumptions.Add("Opening composition sensitivity: restored healthy three-member level-2 company with one upgraded bow versus manually assembled level-1–3 sapients and animals. These formations are not generated contracts and can exceed rating budgets; no shield or loss carryover.");
        }
        if (Environment.GetCommandLineArgs().Contains("-balanceOpeningLossRefine"))
        {
            var cases = new List<Scenario>();
            foreach (int rating in new[] { 2, 3, 4, 5, 6 })
                cases.Add(new Scenario { name="opening-l2-enemy" + rating, roles=new[]{1,1,0}, level=2, leaderLevel=2,
                    naturalOffer="opening-hard", forcedAuditRating=rating, oneBowUpgrade=true });
            scenarios = cases.ToArray();
            report.assumptions.Add("Opening sensitivity: restored healthy three-member level-2 company with one upgraded bow; forced enemy ratings are test parameters, not actual offer levels or rewards. No shield or loss carryover.");
        }
        if (Environment.GetCommandLineArgs().Contains("-balanceCurveReview"))
        {
            var selected = new HashSet<string> { "natural-opening", "natural-opening-r2", "natural-early-hard", "natural-mid-hard", "natural-ramp-day100-hard", "natural-ramp-day150-hard" };
            scenarios = scenarios.Where(s => selected.Contains(s.name)).ToArray();
            if (scenarios.Length != selected.Count) throw new InvalidOperationException("Curve review requires -balanceNaturalContracts.");
        }
        int shieldPercent = IntArgument("-balanceCompanyShield", 0);
        if (shieldPercent < 0 || shieldPercent > 50) throw new ArgumentOutOfRangeException("Synthetic company protection must be 0–50 percent.");
        if (shieldPercent > 0) report.assumptions.Add("Synthetic sensitivity only: each company combatant starts with a one-time shield equal to " + shieldPercent + "% of maximum HP, rounded up, added after enemy generation. It does not model human tactics or change player builds.");
        bool spellReview = Environment.GetCommandLineArgs().Contains("-balanceSpells40C");
        if (spellReview)
        {
            scenarios = new[] {
                new Scenario{name="spell-bolt",level=5,leaderLevel=5,rating=4,roles=new[]{2,2,2},spellReview="bolt"},
                new Scenario{name="spell-cinder",level=5,leaderLevel=5,rating=4,roles=new[]{2,2,2},spellReview="cinder"},
                new Scenario{name="spell-bow",level=5,leaderLevel=5,rating=4,roles=new[]{2,2,2},spellReview="bow"}
            };
            report.assumptions.Add("Exploratory paired level-5 Lizard companies: all retain Power Bolt; the second slot is empty, Cinder Field, or a basic bow respectively. Loadouts are synthetic, without purchase costs; fixed-rating enemies share generation seeds. Small samples are not a balance proof.");
        }
        if (calibration)
        {
            ConfigureCalibrationVariant();
            var catalog = ((IEnumerable)G(T("CompanyEquipment"), "Catalog")).Cast<object>().ToArray();
            for (int tier = 1; tier <= 3; tier++)
                report.lightArmorTotals[tier - 1] = catalog.Where(d => (int)G(d, "Tier") == tier &&
                    Convert.ToInt32(G(d, "Slot")) < 4).Sum(d => (float)G(d, "Evasion"));
            report.enemyReference = StringArgument("-balanceEnemyReference");
            if (report.enemyReference != null)
            {
                string logs = Path.GetFullPath("Logs") + Path.DirectorySeparatorChar;
                report.enemyReference = Path.GetFullPath(report.enemyReference);
                if (!report.enemyReference.StartsWith(logs, StringComparison.OrdinalIgnoreCase))
                    throw new ArgumentException("Enemy reference must be preserved synthetic data under project Logs.");
                var reference = JsonUtility.FromJson<Report>(File.ReadAllText(Path.Combine(report.enemyReference, "report.json")));
                if (!reference.complete || reference.battles.Any(b => !b.completed || !string.IsNullOrEmpty(b.error)))
                    throw new ArgumentException("Enemy reference must be a completed error-free batch.");
                report.assumptions.Add("Enemy characters/loadouts are decoded from each reference initial campaign. Stress modifications are already present and are not applied again.");
            }
            scenarios = CalibrationScenarios().ToArray();
            CalibrationMath();
            report.assumptions.Add("Calibration changes armor only. All branches retain generated weapons, with starting armor cleared before comparison. Fixed contract forces are generated in a separate seeded campaign.");
            report.assumptions.Add("Calibration omits recovery/economy counterfactuals. Initial and settled canonical company snapshots and battle logs remain preserved for each case. Same starting seed does not imply identical later random draws after outcomes diverge.");
        }
        int firstSeed = IntArgument("-balanceSeedStart", calibration ? 1001 : 101);
        int seedCount = IntArgument("-balanceSeedCount", calibration ? 8 : 3);
        if (seedCount < 1 || seedCount > 100 || firstSeed < 0)
            throw new ArgumentOutOfRangeException("Calibration seed range is invalid.");
        bool requestedSeedRange = Environment.GetCommandLineArgs().Contains("-balanceSeedStart") || Environment.GetCommandLineArgs().Contains("-balanceSeedCount");
        var seeds = calibration || requestedSeedRange ? Enumerable.Range(firstSeed, seedCount) : new[] { 101, 202, 303 }.AsEnumerable();
        string scenarioPrefix = StringArgument("-balanceScenarioPrefix");
        int limit=IntArgument("-balanceCount",int.MaxValue),done=0;
        foreach(int seed in seeds)foreach(var scenario in scenarios)
        {
            if(seed!=IntArgument("-balanceSeed",seed) || (StringArgument("-balanceScenario")!=null && scenario.name!=StringArgument("-balanceScenario")))continue;
            if (scenarioPrefix != null && !scenario.name.StartsWith(scenarioPrefix, StringComparison.Ordinal)) continue;
            if(done++>=limit)break;
            var row=new Battle{scenario=scenario.name,seed=seed,rating=scenario.road?0:scenario.rating};
            row.folder=Path.Combine(report.directory,seed+"-"+scenario.name);Directory.CreateDirectory(row.folder);report.battles.Add(row);WriteReport();
            var enumerator=BattleRun(scenario,seed,row);
            bool more=true;while(more)
            {
                try {more=enumerator.MoveNext();}
                catch(Exception ex)
                {
                    row.error=ex.ToString(); more=false;
                    try { if (gm != null && gm.TacticalMode != null) row.rounds = (int)G(gm.TacticalMode, "currentTurn"); }
                    catch { /* Preserve the original error if the battle did not initialize. */ }
                }
                if(more)yield return enumerator.Current;
            }
            CleanupBattle();WriteReport();UnityEngine.Debug.Log("Balance case "+row.scenario+" seed "+seed+": "+(row.error??row.outcome));yield return null;
        }
        if(!nativeTurbo && !calibration && !spellReview && !Environment.GetCommandLineArgs().Contains("-balanceNoEconomy")) EconomyRuns();
        WriteReport();
        if (report.battles.Any(b => !b.completed || !string.IsNullOrEmpty(b.error)))
            throw new InvalidOperationException("One or more native cases failed. See the preserved case errors.");
    }
    static int IntArgument(string key,int fallback)
    {var args=Environment.GetCommandLineArgs();int i=Array.IndexOf(args,key);return i>=0 && i+1<args.Length?int.Parse(args[i+1],CultureInfo.InvariantCulture):fallback;}
    static string StringArgument(string key)
    {var args=Environment.GetCommandLineArgs();int i=Array.IndexOf(args,key);return i>=0 && i+1<args.Length?args[i+1]:null;}
    static object Fresh(int seed,int[] roles,int level,int leaderLevel,bool sponsored)
    {
        State.Rand=new Rand(seed);var state=C(T("CompanyCampaign"),"Generate",seed,false);
        var races=new[]{Race.Gnolls,Race.Avians,Race.Lizards};
        var leader=C(T("CompanyEconomy"),"Create",state,races[roles[0]],roles[0],true,leaderLevel,false,null);C(T("CompanyEconomy"),"Begin",state,leader);
        if(sponsored)S(state,"Gold",30000);
        var town=L(state,"Towns").Cast<object>().First(t=>(int)G(t,"Tile")==(int)G(state,"Position"));
        for(int i=1;i<roles.Length;i++)
        {
            var c=C(T("CompanyEconomy"),"Create",state,races[roles[i]],roles[i],false,level,false,null);S(c,"TownId",Id(town));L(state,"Characters").Add(c);C(T("CompanyEconomy"),"Hire",state,c,town);
        }
        return state;
    }
    static object[] Members(object state)
    {return L(state,"Members").Cast<object>().Select(m=>L(state,"Characters").Cast<object>().Single(c=>Id(c)==(string)G(m,"CharacterId"))).ToArray();}
    static void VerifyCampaignFollowup()
    {
        var state = Fresh(73001, new[]{0,1,2}, 1, 8, true);
        var members = Members(state);
        var recovery = T("CompanyDailyRecovery");
        if (Math.Abs((double)C(recovery, "Rate", false, false) - .025) > .000001 ||
            Math.Abs((double)C(recovery, "Rate", true, false) - .20) > .000001 ||
            Math.Abs((double)C(recovery, "Rate", true, true) - .30) > .000001)
            throw new Exception("Campaign recovery rates differ from 2.5/20/30 percent.");
        if (Math.Abs((double)G(T("CompanyInjuries"), "ModerateDailyRisk") - .07) > .000001 ||
            Math.Abs((double)G(T("CompanyInjuries"), "SevereDailyRisk") - .14) > .000001)
            throw new Exception("Daily complication risks differ from 7/14 percent.");
        var unit = U(members[1]);
        C(unit, "BeginCombat"); S(unit, "Health", 0); C(unit, "FinishCombat");
        if (unit.Health != 1) throw new Exception("A zero-HP survivor did not return with 1 HP.");
        unit.Health = unit.MaxHealth;
        int gold = (int)G(state, "Gold");
        C(T("CompanyEquipment"), "LearnUniversal", state, "accelerated-training-4", members[1]);
        if ((int)C(T("CompanyEconomy"), "EarnedWageLevel", unit) < 4 ||
            (int)G(state, "Gold") != gold - 300 ||
            ((IList)G(unit, "UniversalSkills")).Contains("accelerated-training-4"))
            throw new Exception("Accelerated Training did not immediately grant level-four XP.");
        var other = U(members[2]);
        C(T("CompanyEquipment"), "BuyAndEquip", state, "weapon.hunting", members[2]);
        if (other.Items[6] == null || (string)G(other.Items[6], "CompanyDefinitionId") != "weapon.hunting")
            throw new Exception("Direct weapon purchase did not equip the purchased bow.");

        int cap = members.Max(m => U(m).Level);
        int wildAnimals = 0, tamers = 0, highLevelAnimals = 0;
        for (int trial = 0; trial < 24; trial++)
        {
            var wild = ((IEnumerable)C(T("CompanyRoadEvents"), "WildForce", state, 220.0)).Cast<object>().ToArray();
            if (wild.Length == 0 || wild.Length > 8) throw new Exception("Wild encounter size is invalid.");
            int sapients = wild.Count(c => C(T("SpeciesPolicy"), "GetKind", U(c).Race).ToString() == "Sapient");
            if (sapients > 1 || sapients == wild.Length) throw new Exception("Wild encounter composition is invalid.");
            if (wild.Any(c => U(c).Level > cap)) throw new Exception("Wild encounter exceeded the company level cap.");
            if (wild.Any(c => U(c).Race == Race.RockSlugs) && wild.Length < 5) throw new Exception("An isolated Rock Slug was generated.");
            tamers += sapients;
            foreach (var animal in wild.Where(c => C(T("SpeciesPolicy"), "GetKind", U(c).Race).ToString() == "Animal"))
            { wildAnimals++; if (U(animal).Level > 1) highLevelAnimals++; }
        }
        if (tamers == 0 || highLevelAnimals == 0) throw new Exception("Sampled wild encounters omitted tamers or leveled animals.");

        foreach (bool boss in new[]{false,true})
        {
            object[] args = { state, 12, boss, null, 350.0 };
            var force = ((IEnumerable)C(T("CompanyContracts"), "Generate", args)).Cast<object>().ToArray();
            if (force.Length == 0 || force.Length > 8 || force.Any(c => U(c).Level > cap))
                throw new Exception("Contract generation violated force size or enemy-level cap.");
            if (force.Any(c => U(c).Race == Race.RockSlugs) && force.Length < 5) throw new Exception("A contract generated an isolated Rock Slug.");
        }

        foreach (Race race in new[] { Race.Avians, Race.Gnolls, Race.Lizards })
        {
            var draft = C(T("CompanyEconomy"), "Create", state, race, 0, true, 1, false, null);
            C(T("CompanyEconomy"), "ChangeLeaderFocus", state, draft, 2);
            var leader = U(draft);
            if (leader.Items[5] != null || leader.Items[6] != null || !leader.InnateSpells.Contains(SpellTypes.PowerBolt) ||
                leader.Items[7] == null || !new[] { "spell.valor", "spell.shield" }.Contains((string)G(leader.Items[7], "CompanyDefinitionId")))
                throw new Exception("Magic leader focus did not give the correct two spells and empty weapon slots: " + race);
            C(T("CompanyEconomy"), "ChangeLeaderFocus", state, draft, 1);
            if (leader.Items[6] == null || leader.InnateSpells.Contains(SpellTypes.PowerBolt) || leader.Items[7] != null)
                throw new Exception("Changing away from magic focus left the wrong equipment or innate spell: " + race);
            C(T("CompanyEconomy"), "ChangeLeaderFocus", state, draft, 2);
            if (leader.Items[5] != null || leader.Items[6] != null || !leader.InnateSpells.Contains(SpellTypes.PowerBolt) || leader.Items[7] == null)
                throw new Exception("Changing back to magic focus did not restore the loadout: " + race);
        }
        S(state, "ElapsedDays", 14);
        if ((int)C(T("CompanyContracts"), "EnemyLevelCap", state) != cap) throw new Exception("Day 15 level cap is incorrect.");
        S(state, "ElapsedDays", 15);
        if ((int)C(T("CompanyContracts"), "EnemyLevelCap", state) != cap + 1) throw new Exception("Day 16 level cap did not relax.");
        S(state, "ElapsedDays", 0);
        var novice = L(state, "Contracts").Cast<object>().First(c => (bool)G(c, "Introductory"));
        int noviceReward = (int)G(novice, "Reward");
        if (noviceReward != 240 || (int)C(T("CompanyContracts"), "ExpectedReward", state, novice, (double?)1, null) != 240 ||
            (int)C(T("CompanyContracts"), "ExpectedReward", state, novice, (double?)100000, null) != 240)
            throw new Exception("Novice payout is not fixed across company power levels.");
        double standard = (double)G(T("CompanyContracts"), "StandardChallengeFraction") * (double)G(T("CompanyContracts"), "ContractChallengeScale");
        if (Math.Abs((double)C(T("CompanyContracts"), "RewardMultiplier", standard * .8, 1.0) - .4096) > .0001 ||
            Math.Abs((double)C(T("CompanyContracts"), "RewardMultiplier", standard * 1.25, 1.0) - 1.15) > .0001 ||
            Math.Abs((double)C(T("CompanyContracts"), "RewardMultiplier", standard * 1.5, 1.0) - 1.30) > .0001)
            throw new Exception("Contract reward multipliers differ from the approved curve.");
        var leaderUnit = U(members[0]);
        C(T("CompanyInjuries"), "Add", leaderUnit, Enum.Parse(T("CompanyBodyPart"), "Arm"), Enum.Parse(T("CompanyInjuryGrade"), "Bruised"));
        S(state, "BattleEncounterGraceSteps", 8); S(state, "BattleEncounterGraceUntilDay", 2);
        S(state, "TotalGoldEarned", 750); S(state, "GoldFromItemSales", 50);
        var restored = Clone(state);
        var restoredLeader = U(Members(restored)[0]);
        if (L(restoredLeader, "Injuries").Count != 1 || (int)G(restored, "BattleEncounterGraceSteps") != 8 ||
            (int)G(restored, "BattleEncounterGraceUntilDay") != 2)
            throw new Exception("Leader injury or encounter grace did not survive saving.");
        C(T("CompanyInjuries"), "Recover", restoredLeader, 5);
        if (L(restoredLeader, "Injuries").Count != 0) throw new Exception("Leader injury did not heal without an old injury.");
        var score = C(T("CompanyScoring"), "Calculate", restored, false);
        if ((int)G(score, "GoldPoints") != 700) throw new Exception("Score did not exclude item resale gold.");
        var spells = (IDictionary)G(T("SpellList"), "SpellDict");
        if ((int)G(spells[SpellTypes.Mending], "ManaCost") < 16 || (int)G(C(T("CompanyEquipment"), "Find", "spell.mending"), "Cost") <= 90)
            throw new Exception("Mending retained its former low mana cost or shop price.");

        C(T("CompanyContracts"), "OfferMercyAfterLoss", state, 2, 4);
        var mercy = L(state, "Contracts").Cast<object>().Where(c => (double)G(c, "MercyReduction") > 0).ToArray();
        if (mercy.Length != 2) throw new Exception("A major loss did not create two mercy offers.");
        double first = (double)C(T("CompanyContracts"), "OfferTarget", state, mercy[0], null);
        int day = (int)G(state, "ElapsedDays"); S(state, "ElapsedDays", day + 7);
        double middle = (double)C(T("CompanyContracts"), "OfferTarget", state, mercy[0], null);
        S(state, "ElapsedDays", day + 14);
        double end = (double)C(T("CompanyContracts"), "OfferTarget", state, mercy[0], null);
        if (!(first < middle && middle < end)) throw new Exception("Mercy did not fade over 14 days.");
        File.WriteAllLines(Path.Combine(report.directory, "campaign-followup-check.txt"), new[]{
            "Recovery rates and daily complication chances checked.",
            "Zero-HP survivor returns at 1 HP; accelerated training immediately grants XP.",
            "Weapon purchase equips its recipient.",
            "Wild encounter sample: " + wildAnimals + " animals, " + highLevelAnimals + " above level one, " + tamers + " beast tamers.",
            "Normal and boss contract generation respect eight-unit and company-level caps.",
            "Leader focus switching and day-15/day-16 enemy-level boundary checked.",
            "Novice payouts, contract multipliers, leader injury persistence, encounter grace, gold score and Mending costs checked.",
            "Two mercy offers appear after losses and fade across 14 days."});
    }
    static void VerifyTrainer()
    {
        var state = Fresh(30501, new[]{0,1,2}, 1, 1, true);
        var members = Members(state); var unit = U(members[0]);
        var inventory = L(state, "Inventory"); int gold = (int)G(state, "Gold");
        C(T("CompanyEquipment"), "Learn", state, "ability.push", members[0], 8);
        Item first = unit.Items[8];
        if (first == null || (string)G(first, "CompanyDefinitionId") != "ability.push" || !inventory.Contains(first) || (int)G(state, "Gold") != gold - 60)
            throw new Exception("Trainer purchase did not assign the ability and charge its price.");
        C(T("CompanyEquipment"), "Learn", state, "ability.called-shot", members[0], 8);
        if ((string)G(unit.Items[8], "CompanyDefinitionId") != "ability.called-shot" || inventory.Contains(first) || (int)G(state, "Gold") != gold - 120)
            throw new Exception("Trainer replacement did not discard the previous ability.");
        bool refusedRemoval = false, refusedShop = false;
        try { C(T("CompanyEquipment"), "Equip", state, members[0], null, 8); } catch (TargetInvocationException) { refusedRemoval = true; }
        try { C(T("CompanyEquipment"), "Buy", state, "ability.push"); } catch (TargetInvocationException) { refusedShop = true; }
        if (!refusedRemoval || !refusedShop) throw new Exception("A spell could be removed or bought as spare inventory.");
        var town = L(state,"Towns").Cast<object>().First(t => (int)G(t,"Tile") == (int)G(state,"Position"));
        var stock = ((IEnumerable)C(T("CompanyEquipment"), "AvailableAtTown", state, town)).Cast<object>().ToArray();
        var book = stock.First(d => G(d, "Slot").ToString() == "Spell1");
        string bookId = (string)G(book, "Id"); int price = (int)G(book, "Cost");
        C(T("CompanyEquipment"), "Learn", state, bookId, members[1], 8);
        if ((string)G(U(members[1]).Items[8], "CompanyDefinitionId") != bookId || (int)G(state, "Gold") != gold - 120 - price)
            throw new Exception("Trainer did not assign its stocked mage spell correctly.");
        int savedReputation=(int)G(state,"Reputation"), savedPayday=(int)G(state,"NextPayday");
        var distinctStocks=new HashSet<string>();
        foreach(int reputation in new[]{0,10,25,50})
        {
            S(state,"Reputation",reputation);
            for(int week=0;week<5;week++)
            {
                S(state,"NextPayday",savedPayday+week*7);
                var offers=((IEnumerable)C(T("CompanyEquipment"),"AvailableAtTown",state,town)).Cast<object>().Where(d=>G(d,"Slot").ToString()=="Spell1").ToArray();
                int maxTier=reputation>=50?4:reputation>=25?3:reputation>=10?2:1;
                if(offers.Any(d=>(int)G(d,"SpellPowerTier")>maxTier || ((string)G(d,"Id")).StartsWith("ability.",StringComparison.Ordinal)))
                    throw new Exception("Trainer mage stock ignored reputation or included a weapon ability.");
                if(offers.GroupBy(d=>G(d,"SpellCategory").ToString()).Any(g=>g.Count()>2)) throw new Exception("Trainer offered too many spells in one category.");
                var again=((IEnumerable)C(T("CompanyEquipment"),"AvailableAtTown",state,town)).Cast<object>().Where(d=>G(d,"Slot").ToString()=="Spell1").Select(d=>(string)G(d,"Id")).ToArray();
                var ids=offers.Select(d=>(string)G(d,"Id")).ToArray();
                if(!ids.SequenceEqual(again)) throw new Exception("Trainer stock changed before payday.");
                distinctStocks.Add(string.Join(",",ids));
            }
        }
        if(distinctStocks.Count<2) throw new Exception("Trainer stock did not vary across the sampled paydays.");
        S(state,"Reputation",savedReputation); S(state,"NextPayday",savedPayday);
        C(T("CompanyEconomy"), "Validate", state);
        var copy = Clone(state); var loaded = Members(copy);
        if ((string)G(U(loaded[0]).Items[8], "CompanyDefinitionId") != "ability.called-shot" || (string)G(U(loaded[1]).Items[8], "CompanyDefinitionId") != bookId)
            throw new Exception("Learned spells did not survive a campaign save round trip.");
        var uiState = Fresh(30502, new[]{0,1}, 1, 1, true); var uiMember = Members(uiState)[0];
        C(view, "Install", uiState); var ui = G(view, "management"); C(ui, "Trainer", 0);
        var page = (GameObject)G(ui, "Page");
        Action<string> click = label =>
        {
            var button = page.GetComponentsInChildren<UnityEngine.UI.Button>(true).FirstOrDefault(b => b.gameObject.activeSelf && b.transform.parent.gameObject.activeSelf &&
                b.GetComponentInChildren<UnityEngine.UI.Text>() != null && b.GetComponentInChildren<UnityEngine.UI.Text>().text == label);
            if (button == null || !button.interactable) throw new Exception("Trainer control unavailable: " + label);
            button.onClick.Invoke();
        };
        click("Archer Spells"); click("Learn 60"); click("Replace slot 2");
        if (U(uiMember).Items[8] == null || (string)G(U(uiMember).Items[8], "CompanyDefinitionId") != "ability.called-shot")
            throw new Exception("Trainer UI did not assign the selected ability.");
        File.WriteAllLines(Path.Combine(report.directory, "trainer-check.txt"), new[]{"Purchase, immediate assignment and price verified.",
            "Replacement discarded its previous ability; direct removal and merchant purchase were rejected.",
            "Rotating reputation-gated mage stock, spell assignment, inventory consistency and campaign save round trip verified.",
            "Trainer category, learn and slot buttons assigned Called Shot to a company member."});
    }
    static void VerifyMageRecruit()
    {
        var buffs = new HashSet<string>();
        for (int seed = 1; seed <= 12; seed++)
        {
            var state = Fresh(9000 + seed, new[] { 0 }, 1, 1, false);
            var town = L(state, "Towns").Cast<object>().First(t => (int)G(t, "Tile") == (int)G(state, "Position"));
            var recruit = C(T("CompanyEconomy"), "Create", state, Race.Lizards, 2, false, 1, false, null);
            var unit = U(recruit);
            if (unit.Items[5] != null || unit.Items[6] != null || !(unit.Items[7] is SpellBook) || unit.InnateSpells.Count == 0)
                throw new Exception("Mage recruit has an incorrect starting loadout.");
            var book = (SpellBook)unit.Items[7];
            var bookSpell = (SpellTypes)G(book, "ContainedSpell");
            if (bookSpell != SpellTypes.Valor && bookSpell != SpellTypes.Shield)
                throw new Exception("Mage recruit's starting book is not a low-level buff.");
            var usable = L(unit, "UseableSpells").Cast<object>().Select(s => (SpellTypes)G(s, "SpellType")).ToArray();
            if (!usable.Contains(bookSpell) || !unit.InnateSpells.Any(usable.Contains))
                throw new Exception("Mage recruit cannot use the innate spell and starting buff.");
            buffs.Add(bookSpell.ToString());
            int spellCost = (int)G(recruit, "RecruitInnateSpellCost");
            int expected = unit.InnateSpells.Contains(SpellTypes.Fireball) ? 45 : 30;
            if (spellCost != expected) throw new Exception("Innate-spell price does not match the generated spell.");
            S(recruit, "TownId", Id(town)); L(state, "Characters").Add(recruit);
            int quote = (int)C(T("CompanyEconomy"), "HirePrice", state, recruit);
            int expectedQuote = (int)C(T("CompanyEconomy"), "AdvanceWages", state, recruit) +
                (int)C(T("CompanyEquipment"), "GearPrice", unit) + spellCost;
            if (quote != expectedQuote) throw new Exception("Mage recruitment quote omits a charge.");
            var restored = Clone(state);
            var restoredRecruit = L(restored, "Characters").Cast<object>().Single(c => Id(c) == Id(recruit));
            if ((int)G(restoredRecruit, "RecruitInnateSpellCost") != spellCost)
                throw new Exception("Mage recruitment quote did not survive a save round trip.");
            int gold = (int)G(state, "Gold"); C(T("CompanyEconomy"), "Hire", state, recruit, town);
            if ((int)G(state, "Gold") != gold - quote || (int)G(recruit, "RecruitInnateSpellCost") != 0)
                throw new Exception("Mage recruitment did not charge and clear the quote once.");
        }
        if (buffs.Count != 2) throw new Exception("Both starting buff books should be reachable.");
        var townState = Fresh(14001, new[] { 0 }, 1, 1, false);
        var actualTown = L(townState, "Towns").Cast<object>().First(t => (int)G(t, "Tile") == (int)G(townState, "Position"));
        C(T("CompanyEconomy"), "Refresh", townState, actualTown);
        var actualOffers = ((IEnumerable)C(T("CompanyEconomy"), "Offers", townState, actualTown)).Cast<object>().ToArray();
        if (!actualOffers.Any(c => U(c).Race == Race.Lizards && U(c).Items[5] == null && U(c).Items[7] is SpellBook))
            throw new Exception("Town recruit generation did not offer the new mage loadout.");
    }

    // This fixture isolates role and stat effects without changing a saved campaign.
    static void ReviewStatEffectiveness(Actor_Unit[] actors, string folder)
    {
        var attacker = actors.First(a => a.Unit.Side == 0 && a.Unit.Race == Race.Avians);
        var target = actors.First(a => a.Unit.Side != attacker.Unit.Side && a.Unit.Race != Race.SpitterSlugs);
        foreach (var unit in new[] { attacker.Unit, target.Unit })
        {
            foreach (string name in new[] { "Tags", "PermanentTraits", "SharedTraits", "PersistentSharedTraits", "ActiveConditionalTraits", "TemporaryTraits" })
            { var list = G(unit, name) as IList; if (list != null) list.Clear(); }
            C(unit, "InitializeTraits");
            for (int i = 0; i < unit.Items.Length; i++) unit.SetItem(null, i);
            foreach (var stat in new[] { Stat.Strength, Stat.Agility, Stat.Intelligence, Stat.Voracity }) unit.SetStatBase(stat, 14);
            unit.Health = unit.MaxHealth;
        }
        attacker.Unit.SetItem((Item)C(T("CompanyEquipment"), "Create", "weapon.mace"), 5);
        attacker.Unit.SetItem((Item)C(T("CompanyEquipment"), "Create", "weapon.bow"), 6);
        var lines = new List<string> { "Level-1 sapients; target stats 14; other attacker stats 14; no personal traits; expected damage per attack or cast. Weapon comparison includes crits, grazes and minimum damage." };
        foreach (bool ranged in new[] { false, true })
        {
            Stat stat = ranged ? Stat.Agility : Stat.Strength;
            foreach (int initial in new[] { 10, 14, 20 })
            {
            var tags = L(attacker.Unit, "Tags"); tags.Clear(); tags.Add(ranged ? Traits.Featherweight : Traits.Warrior); C(attacker.Unit, "InitializeTraits");
            SetReviewStat(attacker.Unit, stat, initial);
            double baseline = AuditWeaponExpected(attacker, target, ranged);
            double armoredBaseline = AuditWeaponExpected(attacker, target, ranged, 4);
            double initialChance = target.GetAttackChance(attacker, ranged, true, 0, ranged ? 4 : 1);
            SetReviewStat(attacker.Unit, stat, initial + 5);
            double improved = AuditWeaponExpected(attacker, target, ranged);
            double improvedChance = target.GetAttackChance(attacker, ranged, true, 0, ranged ? 4 : 1);
            SetReviewStat(attacker.Unit, stat, initial); tags.Clear(); C(attacker.Unit, "InitializeTraits");
            double nonspecialist = AuditWeaponExpected(attacker, target, ranged);
            double armoredNonspecialist = AuditWeaponExpected(attacker, target, ranged, 4);
            lines.Add((ranged ? "Ranged" : "Melee") + " stat " + initial + ": specialist=" + baseline.ToString("F3", CultureInfo.InvariantCulture) +
                ", +5 stat=" + improved.ToString("F3", CultureInfo.InvariantCulture) + ", growth=" + (100 * (improved / baseline - 1)).ToString("F1", CultureInfo.InvariantCulture) +
                "%, hit chance=" + initialChance.ToString("P1", CultureInfo.InvariantCulture) + " to " + improvedChance.ToString("P1", CultureInfo.InvariantCulture) +
                ", non-specialist=" + nonspecialist.ToString("F3", CultureInfo.InvariantCulture) + ", ratio=" + (100 * nonspecialist / baseline).ToString("F1", CultureInfo.InvariantCulture) +
                "%, ratio against 4 AC=" + (100 * armoredNonspecialist / armoredBaseline).ToString("F1", CultureInfo.InvariantCulture) + "%");
            }
            SetReviewStat(attacker.Unit, stat, 14);
        }
        foreach (var type in new[] { SpellTypes.PowerBolt, SpellTypes.Fireball, SpellTypes.LightningBolt })
        {
            foreach (int initial in new[] { 10, 14, 20 })
            {
            var tags = L(attacker.Unit, "Tags"); tags.Clear(); tags.Add(Traits.NaturalCaster); C(attacker.Unit, "InitializeTraits");
            SetReviewStat(attacker.Unit, Stat.Intelligence, initial);
            double baseline = AuditSpellExpected(attacker, target, type);
            SetReviewStat(attacker.Unit, Stat.Intelligence, initial + 5); double improved = AuditSpellExpected(attacker, target, type);
            SetReviewStat(attacker.Unit, Stat.Intelligence, initial); tags.Clear(); C(attacker.Unit, "InitializeTraits");
            double nonspecialist = AuditSpellExpected(attacker, target, type);
            lines.Add(type + " INT " + initial + ": specialist=" + baseline.ToString("F3", CultureInfo.InvariantCulture) +
                ", +5 INT=" + improved.ToString("F3", CultureInfo.InvariantCulture) + ", growth=" + (100 * (improved / baseline - 1)).ToString("F1", CultureInfo.InvariantCulture) +
                "%, non-specialist=" + nonspecialist.ToString("F3", CultureInfo.InvariantCulture) + ", ratio=" + (100 * nonspecialist / baseline).ToString("F1", CultureInfo.InvariantCulture) + "%");
            }
            SetReviewStat(attacker.Unit, Stat.Intelligence, 14);
        }
        File.WriteAllLines(Path.Combine(folder, "stat-effectiveness.txt"), lines.ToArray());
        var grid = new List<string> { "kind,attacker_stat,defender_stat,armor,hit_chance,specialist,non_specialist,smooth_magic,damage_scale_60,damage_scale_90" };
        foreach (int defense in new[] { 10, 14, 20 })
        {
            target.Unit.SetStatBase(Stat.Agility, defense); target.Unit.SetStatBase(Stat.Intelligence, defense);
            foreach (bool ranged in new[] { false, true })
            {
                Stat stat = ranged ? Stat.Agility : Stat.Strength;
                for (int value = 8; value <= 30; value++)
                {
                    SetReviewStat(attacker.Unit, stat, value);
                    var tags = L(attacker.Unit, "Tags"); tags.Clear(); tags.Add(ranged ? Traits.Featherweight : Traits.Warrior); C(attacker.Unit, "InitializeTraits");
                    double chance = target.GetAttackChance(attacker, ranged, true, 0, ranged ? 4 : 1);
                    var withRole = new[] { AuditWeaponExpected(attacker, target, ranged, 0), AuditWeaponExpected(attacker, target, ranged, 4), AuditWeaponExpected(attacker, target, ranged, 10) };
                    var scale60 = new[] { AuditWeaponExpected(attacker, target, ranged, 0, 60), AuditWeaponExpected(attacker, target, ranged, 4, 60), AuditWeaponExpected(attacker, target, ranged, 10, 60) };
                    var scale90 = new[] { AuditWeaponExpected(attacker, target, ranged, 0, 90), AuditWeaponExpected(attacker, target, ranged, 4, 90), AuditWeaponExpected(attacker, target, ranged, 10, 90) };
                    tags.Clear(); C(attacker.Unit, "InitializeTraits");
                    var withoutRole = new[] { AuditWeaponExpected(attacker, target, ranged, 0), AuditWeaponExpected(attacker, target, ranged, 4), AuditWeaponExpected(attacker, target, ranged, 10) };
                    for (int j = 0; j < 3; j++) grid.Add(string.Join(",", new[] { ranged ? "ranged" : "melee", value.ToString(), defense.ToString(), new[] { 0, 4, 10 }[j].ToString(), chance.ToString("R", CultureInfo.InvariantCulture), withRole[j].ToString("R", CultureInfo.InvariantCulture), withoutRole[j].ToString("R", CultureInfo.InvariantCulture), "", scale60[j].ToString("R", CultureInfo.InvariantCulture), scale90[j].ToString("R", CultureInfo.InvariantCulture) }));
                }
                SetReviewStat(attacker.Unit, stat, 14);
            }
            foreach (var type in new[] { SpellTypes.PowerBolt, SpellTypes.Fireball, SpellTypes.LightningBolt })
            {
                for (int value = 8; value <= 30; value++)
                {
                    SetReviewStat(attacker.Unit, Stat.Intelligence, value);
                    var tags = L(attacker.Unit, "Tags"); tags.Clear(); tags.Add(Traits.NaturalCaster); C(attacker.Unit, "InitializeTraits");
                    var spell = ((IDictionary)G(T("SpellList"), "SpellDict"))[type];
                    double chance = (bool)G(spell, "Resistable") ? (float)C(target, "GetMagicChance", attacker, spell, 0f, Stat.Intelligence) : 1;
                    double specialist = AuditSpellExpected(attacker, target, type);
                    double effective = attacker.Unit.GetStat(Stat.Intelligence);
                    double smoothRaw = type == SpellTypes.PowerBolt ? 1 + effective / 5.0 : 5 + effective / 10.0;
                    double smooth = Math.Max(1, (double)C(target, "ScaleSpellDamage", attacker, smoothRaw, 1f)) * chance;
                    tags.Clear(); C(attacker.Unit, "InitializeTraits");
                    double nonspecialist = AuditSpellExpected(attacker, target, type);
                    grid.Add(string.Join(",", new[] { type.ToString(), value.ToString(), defense.ToString(), "0", chance.ToString("R", CultureInfo.InvariantCulture), specialist.ToString("R", CultureInfo.InvariantCulture), nonspecialist.ToString("R", CultureInfo.InvariantCulture), smooth.ToString("R", CultureInfo.InvariantCulture), "", "" }));
                }
                SetReviewStat(attacker.Unit, Stat.Intelligence, 14);
            }
        }
        File.WriteAllLines(Path.Combine(folder, "stat-grid.csv"), grid.ToArray());
    }
    static void SetReviewStat(Unit unit, Stat stat, int value)
    { unit.SetStatBase(stat, value); unit.Health = unit.MaxHealth; }
    static void VerifyGroupBuffs(Actor_Unit[] actors, string folder)
    {
        var friends = actors.Where(a => a.Unit.Side == 0).ToArray();
        var foes = actors.Where(a => a.Unit.Side == 1).ToArray();
        var caster = friends.First(a => a.Unit.Race == Race.Lizards);
        var near = friends.First(a => a != caster); var far = friends.First(a => a != caster && a != near);
        foreach (var actor in actors) actor.SetPos(new Vec2i(12, 12));
        caster.SetPos(new Vec2i(3, 3)); near.SetPos(new Vec2i(3, 4)); far.SetPos(new Vec2i(8, 8));
        var lines = new List<string>();
        foreach (var pair in new[] { new { Name = "MassValor", Effect = StatusEffectType.Valor },
            new { Name = "MassShield", Effect = StatusEffectType.Shielded }, new { Name = "MassDeflect", Effect = StatusEffectType.Deflect } })
        {
            foreach (var actor in actors) L(actor.Unit, "StatusEffects").Clear();
            caster.Movement = 3; C(caster.Unit, "RestoreManaPct", 1f);
            var spell = G(T("SpellList"), pair.Name);
            var method = T("Spell").GetMethod("TryCast", Flags, null, new[] { typeof(Actor_Unit), typeof(Actor_Unit) }, null);
            if (!(bool)method.Invoke(spell, new object[] { caster, caster })) throw new Exception(pair.Name + " did not cast.");
            if (C(caster.Unit, "GetStatusEffect", pair.Effect) == null || C(near.Unit, "GetStatusEffect", pair.Effect) == null ||
                C(far.Unit, "GetStatusEffect", pair.Effect) != null || foes.Any(a => C(a.Unit, "GetStatusEffect", pair.Effect) != null))
                throw new Exception(pair.Name + " affected the wrong units.");
            lines.Add(pair.Name + ": caster and nearby ally affected; distant ally and enemies unaffected.");
        }
        foreach (var actor in actors) L(actor.Unit, "StatusEffects").Clear();
        var attacker = foes.First(a => a.BestRanged != null); C(attacker, "UpdateBestWeapons");
        int rangedBefore = (int)C(attacker, "PreviewWeaponDamageAgainstTarget", near, true, 1f, false);
        int meleeBefore = (int)C(attacker, "PreviewWeaponDamageAgainstTarget", near, false, 1f, false);
        caster.Movement = 3; C(caster.Unit, "RestoreManaPct", 1f); var deflect = G(T("SpellList"), "Deflect");
        var cast = T("Spell").GetMethod("TryCast", Flags, null, new[] { typeof(Actor_Unit), typeof(Actor_Unit) }, null);
        if (!(bool)cast.Invoke(deflect, new object[] { caster, near })) throw new Exception("Deflect did not cast.");
        int rangedAfter = (int)C(attacker, "PreviewWeaponDamageAgainstTarget", near, true, 1f, false);
        int meleeAfter = (int)C(attacker, "PreviewWeaponDamageAgainstTarget", near, false, 1f, false);
        if (rangedAfter >= rangedBefore || meleeAfter != meleeBefore) throw new Exception("Deflect did not selectively reduce ranged weapon damage.");
        lines.Add("Deflect: ranged preview " + rangedBefore + " -> " + rangedAfter + "; melee unchanged at " + meleeBefore + ".");
        attacker.SetPos(new Vec2i(2, 3)); caster.Movement = 3; int mana = caster.Unit.Mana;
        if ((bool)cast.Invoke(deflect, new object[] { caster, near }) || caster.Unit.Mana != mana) throw new Exception("An adjacent enemy failed to block casting.");
        lines.Add("Adjacent enemy blocked casting without spending mana.");
        File.WriteAllLines(Path.Combine(folder, "buff-check.txt"), lines.ToArray());
    }

    static void VerifySummonLimit(Actor_Unit[] actors, object mode, object session, object state, string folder)
    {
        var team = actors.Where(a => a.Unit.Side == 0).Take(2).ToArray();
        var enemy = actors.First(a => a.Unit.Side == 1);
        if (team.Length != 2) throw new Exception("Summon test needs two allied actors.");
        var summon = G(T("SpellList"), "Summon");
        if ((int)G(summon, "ManaCost") != 48 || (int)G(summon, "Tier") != 3)
            throw new Exception("Summon cost or shop tier is incorrect.");
        foreach (var actor in team.Concat(new[] { enemy })) { S(actor.Unit, "Mana", 1000); actor.Movement = 3; }
        int initial = L(mode, "units").Count, mana = team[0].Unit.Mana;
        C(summon, "TryCast", team[0], team[0].Position); // An occupied tile cannot create a summon.
        if (team[0].Unit.Mana != mana || L(mode, "units").Count != initial || !(bool)C(mode, "CanSummon", team[0]))
            throw new Exception("An invalid summon consumed resources or allowance.");
        foreach (var actor in team)
        {
            var open = SummonTestTile(actor); int before = actor.Unit.Mana;
            if (!(bool)C(summon, "TryCast", actor, open) || actor.Unit.Mana != before - 48)
                throw new Exception("An eligible summon did not spend 48 mana.");
            var created = L(mode, "units").Cast<Actor_Unit>().Last();
            if (created.Unit.Type != UnitType.Summon || created.Unit.Health != created.Unit.MaxHealth || created.Unit.Level < 1 || created.Unit.Level > actor.Unit.Level + 5)
                throw new Exception("Summoned animal has an invalid level or starting health.");
        }
        if (L(mode, "units").Count != initial + 2 || (bool)C(mode, "CanSummon", team[0]) || !(bool)C(mode, "CanSummon", enemy))
            throw new Exception("Summon allowance was not shared by allies and independent for enemies.");
        foreach (string variant in new[] { "SummonDoppelganger", "SummonSpawn" })
            if ((bool)C(G(T("SpellList"), variant), "AvailableFor", team[0])) throw new Exception("Summon variants bypass the side limit.");
        team[0].Movement = 3; mana = team[0].Unit.Mana;
        if ((bool)C(summon, "TryCast", team[0], SummonTestTile(team[0])) || team[0].Unit.Mana != mana)
            throw new Exception("A third allied summon was allowed or spent mana.");
        if (!(bool)C(summon, "TryCast", enemy, SummonTestTile(enemy))) throw new Exception("Enemy summon was incorrectly blocked.");
        C(session, "Capture");
        var copy = Clone(C(T("CompanySnapshot"), "Take", state));
        var tactical = G(G(copy, "Battle"), "Tactical");
        var counts = (IDictionary)G(tactical, "summonCasts");
        if (counts == null || (int)counts[0] != 2 || (int)counts[1] != 1)
            throw new Exception("Summon allowances did not survive the battle-save round trip.");
        C(mode, "Import", tactical);
        var restored = L(mode, "units").Cast<Actor_Unit>().Where(a => a.Unit.Type != UnitType.Summon).ToArray();
        if ((bool)C(mode, "CanSummon", restored.First(a => a.Unit.Side == 0)) || !(bool)C(mode, "CanSummon", restored.First(a => a.Unit.Side == 1)))
            throw new Exception("Imported summon allowances are incorrect.");
        S(tactical, "summonCasts", null); C(mode, "Import", tactical);
        if (!(bool)C(mode, "CanSummon", restored.First(a => a.Unit.Side == 0)))
            throw new Exception("A legacy save without summon counts was not accepted.");
        File.WriteAllText(Path.Combine(folder, "summon-check.txt"), "Summoned animals start at full health within their allowed level range; two allied casts shared; invalid and third attempts free; opponent independent; save/import and legacy fallback passed; mana 48, tier 3.");
    }
    static Vec2i SummonTestTile(Actor_Unit actor)
    {
        int width = (int)G(T("Config"), "TacticalSizeX"), height = (int)G(T("Config"), "TacticalSizeY");
        for (int x = 0; x < width; x++) for (int y = 0; y < height; y++)
        {
            var pos = new Vec2i(x, y); int range = actor.Position.GetNumberOfMovesDistance(pos);
            if (range <= 4 && (bool)C(T("TacticalUtilities"), "OpenTile", x, y, null)) return pos;
        }
        throw new Exception("No open synthetic summon tile.");
    }

    static void VerifyEarnedWages()
    {
        var state = Fresh(6101, new[] { 0, 1, 2 }, 1, 1, false);
        var merc = Members(state).First(c => Id(c) != (string)G(state, "LeaderId"));
        var unit = U(merc); int level = unit.Level;
        float threshold = unit.GetExperienceRequiredForLevel(level);
        unit.SetExp(threshold - 1);
        int before = (int)C(T("CompanyEconomy"), "Wage", state, merc);
        unit.SetExp(threshold);
        int after = (int)C(T("CompanyEconomy"), "Wage", state, merc);
        if (unit.Level != level || after <= before || after != (int)C(T("CompanyEconomy"), "WageAtLevel", state, merc, level + 1))
            throw new Exception("Wage did not increase at the earned level before choosing a stat.");
        unit.SetExp(unit.GetExperienceRequiredForLevel(level + 2));
        int earned = (int)C(T("CompanyEconomy"), "EarnedWageLevel", unit);
        int wage = (int)C(T("CompanyEconomy"), "Wage", state, merc);
        if (earned != level + 3 || wage != (int)C(T("CompanyEconomy"), "WageAtLevel", state, merc, earned))
            throw new Exception("Wages did not account for multiple earned levels.");
        S(merc, "Debt", 17); S(merc, "DebtDueDay", (int)G(state, "NextPayday"));
        var copy = Clone(state); var restored = Members(copy).Single(c => Id(c) == Id(merc));
        if ((int)G(restored, "Debt") != 17 || (int)C(T("CompanyEconomy"), "Wage", copy, restored) != wage)
            throw new Exception("Earned wages or existing debt changed across serialization.");
        var choices = (Stat[])C(T("CompanyEconomy"), "LevelChoices", state, merc);
        int quote = (int)C(T("CompanyEconomy"), "WageForNextLevel", state, merc);
        C(T("CompanyEconomy"), "Level", state, merc, choices[0]);
        if ((int)C(T("CompanyEconomy"), "Wage", state, merc) != quote || (int)G(merc, "Debt") != 17)
            throw new Exception("Level-up wage quote or existing debt is wrong.");
        report.assumptions.Add("Earned wage thresholds, multiple pending levels, save round trip, existing debt and post-selection quote verified with synthetic data.");
    }

    static void VerifyVindication(Actor_Unit[] actors, string folder)
    {
        var attacker = actors.First(a => a.Unit.Side == 0 && a.Unit.Type != UnitType.Leader);
        var target = actors.First(a => a.Unit.Side != 0 && a.Unit.Race != Race.SpitterSlugs);
        foreach (var a in new[] { attacker, target })
        {
            foreach (string name in new[] { "Tags", "PermanentTraits", "SharedTraits", "PersistentSharedTraits", "ActiveConditionalTraits", "TemporaryTraits" })
            { var list = G(a.Unit, name) as IList; if (list != null) list.Clear(); }
            C(a.Unit, "InitializeTraits");
            for (int i = 0; i < a.Unit.Items.Length; i++) a.Unit.SetItem(null, i);
            a.Unit.Health = a.Unit.MaxHealth;
        }
        attacker.Unit.SetStatBase(Stat.Strength, 13);
        attacker.Unit.SetItem((Item)C(T("CompanyEquipment"), "Create", "weapon.mace"), 5);
        C(attacker, "UpdateBestWeapons");
        double exact = (double)C(attacker, "WeaponDamagePrecise", target, false, 1f, false, false);
        S(target.Unit, "DamageRemainderMillionths", 0);
        int one = (int)C(target, "ResolveVindicationStrike", attacker);
        int two = (int)C(target, "ResolveVindicationStrike", attacker);
        if (Math.Abs(exact - Math.Floor(exact)) < .00001 || one + two != (int)Math.Floor(exact * 2 + .000001))
            throw new Exception("Vindication fractional damage did not carry: " + exact + ", " + one + ", " + two);
        target.Unit.SetItem((Item)C(T("CompanyEquipment"), "Create", "armor.torso.heavy.3"), 1);
        int armor = (int)C(T("CompanyEquipment"), "ArmorClass", target.Unit);
        if (armor <= 0) throw new Exception("Vindication armor fixture has no armor.");
        int minimum = int.MaxValue, maximum = 0;
        for (int i = 0; i < 48; i++)
        {
            target.Unit.Health = target.Unit.MaxHealth;
            S(target.Unit, "DamageRemainderMillionths", 0);
            int dealt = (int)C(target, "ResolveVindicationStrike", attacker);
            minimum = Math.Min(minimum, dealt); maximum = Math.Max(maximum, dealt);
            if (dealt < 1 || dealt > Math.Max(1, (int)Math.Floor(exact)))
                throw new Exception("Vindication armor damage outside normal hit range: " + dealt);
        }
        if (minimum >= (int)Math.Floor(exact)) throw new Exception("Armor never reduced Vindication damage.");
        File.WriteAllLines(Path.Combine(folder, "vindication-check.txt"), new[] { "Precise unarmored strike=" + exact.ToString("R", CultureInfo.InvariantCulture), "Two applied strikes=" + one + "+" + two, "Armored strikes: AC=" + armor + ", 48 trials, damage=" + minimum + "-" + maximum });
    }

    static void VerifyCandidate(Actor_Unit[] actors, string folder)
    {
        if (!Environment.GetCommandLineArgs().Contains("-balanceCandidate")) throw new Exception("Candidate checks require the experimental flag.");
        var attacker = actors.First(a => a.Unit.Side == 0 && !(bool)C(T("WarbandStats"), "IsMage", a.Unit));
        var mage = actors.First(a => a.Unit.Side == 0 && (bool)C(T("WarbandStats"), "IsMage", a.Unit));
        var target = actors.First(a => a.Unit.Side != 0 && a.Unit.Race != mage.Unit.Race);
        foreach (var actor in new[] { attacker, mage, target })
        {
            for (int i = 0; i < actor.Unit.Items.Length; i++) actor.Unit.SetItem(null, i);
            actor.Unit.SetStatBase(Stat.Intelligence, 14);
            actor.Unit.Health = actor.Unit.MaxHealth;
        }
        int nonMageMana = (int)G(attacker.Unit, "MaxMana"), mageMana = (int)G(mage.Unit, "MaxMana");
        if (nonMageMana != 7 || mageMana != 56) throw new Exception("Unexpected INT-14 candidate mana: " + nonMageMana + ", " + mageMana);
        S(attacker.Unit, "Mana", 0); C(attacker.Unit, "RegenerateCombatMana");
        if (attacker.Unit.Mana != 1) throw new Exception("Non-mage mana regeneration changed.");
        S(mage.Unit, "Mana", 0); C(mage.Unit, "RegenerateCombatMana");
        if (mage.Unit.Mana != 3) throw new Exception("Mage minimum mana regeneration changed.");
        var spells = (IDictionary)G(T("SpellList"), "SpellDict");
        var bolt = spells[SpellTypes.PowerBolt]; var fireball = spells[SpellTypes.Fireball];
        double rawNonMage = (double)C(T("WarbandBalanceExperiment"), "SpellDamage", bolt, attacker, 3.0);
        int preview = (int)C(target, "PreviewSpellDamage", attacker, rawNonMage, DamageTypes.Generic);
        var ai = G(gm.TacticalMode, "currentAI");
        var scoring = T("TacticalAI").GetMethod("ExpectedSpellDamage", Flags);
        float estimated = (float)scoring.Invoke(ai, new[] { (object)attacker, target, bolt });
        if (Math.Abs(estimated - preview) > .0001) throw new Exception("AI spell estimate does not match target damage preview.");
        double bolt14 = (double)C(T("WarbandBalanceExperiment"), "SpellDamage", bolt, mage, 3.0);
        mage.Unit.SetStatBase(Stat.Intelligence, 19);
        double bolt19 = (double)C(T("WarbandBalanceExperiment"), "SpellDamage", bolt, mage, 4.0);
        if (Math.Abs(bolt14 - 3) > .0001 || Math.Abs(bolt19 - 3.0 * 49 / 44) > .0001) throw new Exception("Power Bolt fraction did not scale as expected.");
        mage.Unit.SetStatBase(Stat.Intelligence, 14);
        float untagged = (float)C(target, "GetMagicChance", mage, fireball, 0f, Stat.Intelligence);
        var balance = G(mage.Unit, "SpeciesBalance"); var definitions = L(balance, "UnitTags");
        const int id = 987654322;
        var tag = new UnitTag { id = id, name = "Synthetic accuracy check", AssociatedTraits = new List<Traits>(), modifiers = new List<UnitTagModifier> { new UnitTagModifier { tagEffect = UnitTagModifierEffect.MagicShift, tagCase = UnitTagModifierCase.FromAnyTarget, modifierValue = 1.5f } } };
        definitions.Add(tag); var race = C(G(balance, "Settings"), "GetExisting", mage.Unit.Race); L(race, "RaceTags").Add(id);
        float tagged = (float)C(target, "GetMagicChance", mage, fireball, 0f, Stat.Intelligence);
        if (!(tagged < untagged)) throw new Exception("Non-neutral custom magic shift was not applied.");
        File.WriteAllLines(Path.Combine(folder, "candidate-check.txt"), new[] { "INT 14 non-mage/mage mana: " + nonMageMana + "/" + mageMana, "Non-mage/mage regeneration: 1/3", "AI Power Bolt estimate/target preview: " + estimated + "/" + preview, "Power Bolt INT 14/19 raw: " + bolt14 + "/" + bolt19, "Magic hit chance before/after custom 1.5 shift: " + untagged + "/" + tagged });
    }

    static void InstallNeutralShiftTag(Unit unit)
    {
        const int syntheticId = 987654321;
        var balance = G(unit, "SpeciesBalance");
        if (balance == null) throw new InvalidOperationException("The synthetic unit has no frozen species balance.");
        var definitions = L(balance, "UnitTags");
        if (!definitions.Cast<UnitTag>().Any(t => t.id == syntheticId))
        {
            var tag = new UnitTag { id = syntheticId, name = "Synthetic neutral accuracy", AssociatedTraits = new List<Traits>(), modifiers = new List<UnitTagModifier>() };
            foreach (var effect in new[] { UnitTagModifierEffect.MeleeShift, UnitTagModifierEffect.RangedShift, UnitTagModifierEffect.MagicShift })
                tag.modifiers.Add(new UnitTagModifier { tagEffect = effect, tagCase = UnitTagModifierCase.AgainstAnyTarget, modifierValue = 0 });
            definitions.Add(tag);
        }
        var settings = G(balance, "Settings");
        var race = C(settings, "GetExisting", unit.Race);
        var ids = L(race, "RaceTags");
        if (!ids.Contains(syntheticId)) ids.Add(syntheticId);
    }
    static double AuditWeaponExpected(Actor_Unit attacker, Actor_Unit target, bool ranged, int armor = 0, int candidateScale = 30)
    {
        double hit = target.GetAttackChance(attacker, ranged, true, 0, ranged ? 4 : 1);
        double critical = attacker.CritCheck(attacker, target);
        double normal = (double)C(attacker, "WeaponDamagePrecise", target, ranged, 1f, false, false);
        double crit = (double)C(attacker, "WeaponDamagePrecise", target, ranged, 1.5f, false, false);
        double graze = (double)C(attacker, "WeaponDamagePrecise", target, ranged, .3f, false, false);
        int stat = attacker.Unit.GetStat(ranged ? Stat.Agility : Stat.Strength);
        double adjustment = ((candidateScale + (double)stat) / (30 + (double)stat)) * (44.0 / (candidateScale + 14.0));
        normal *= adjustment; crit *= adjustment; graze *= adjustment;
        return hit * ((1 - critical) * AuditArmor(normal, armor) + critical * AuditArmor(crit, armor)) + (hit >= .51 ? (1 - hit) * hit * AuditArmor(graze, armor) : 0);
    }
    static double AuditArmor(double damage, int armor)
    {
        var method = T("CompanyEquipment").GetMethod("ExpectedAfterArmor", Flags, null, new[] { typeof(double), typeof(int), typeof(int) }, null);
        return (double)method.Invoke(null, new object[] { damage, armor, 0 });
    }
    static double AuditSpellExpected(Actor_Unit attacker, Actor_Unit target, SpellTypes type)
    {
        var spell = ((IDictionary)G(T("SpellList"), "SpellDict"))[type];
        var damage = (Delegate)G(spell, "Damage");
        double raw = Convert.ToDouble(damage.DynamicInvoke(attacker, target));
        double scaled = (double)C(target, "ScaleSpellDamage", attacker, raw, 1f);
        double chance = (bool)G(spell, "Resistable") ? (float)C(target, "GetMagicChance", attacker, spell, 0f, Stat.Intelligence) : 1;
        return Math.Max(1, scaled) * chance;
    }
    static void VerifyWeaponMechanics(Actor_Unit[] actors, object mode, object session, object state, string folder)
    {
        var attacker = actors.First(a => a.Unit.Side == 0 && a.Unit.Race == Race.Gnolls);
        var archer = actors.First(a => a.Unit.Side == 0 && a.Unit.Race == Race.Avians);
        var target = actors.First(a => a.Unit.Side == 1 && a.Unit.Race == Race.Gnolls);
        foreach (var actor in actors) actor.SetPos(new Vec2i(15,15));
        int x0 = -1, y0 = -1;
        for (int x=3; x<12 && x0<0; x++) for(int y=3; y<12 && x0<0; y++)
            if ((bool)C(T("TacticalUtilities"),"OpenTile",x,y,attacker) && (bool)C(T("TacticalUtilities"),"OpenTile",x+1,y,attacker) &&
                (bool)C(T("TacticalUtilities"),"OpenTile",x+2,y,attacker) && (bool)C(T("TacticalUtilities"),"OpenTile",x+3,y,attacker)) { x0=x; y0=y; }
        if(x0<0) throw new Exception("No open tiles for weapon-ability fixture.");
        for(int slot=0;slot<4;slot++) target.Unit.SetItem(null,slot);
        target.Unit.SetStatBase(Stat.Strength,200); target.Unit.SetStatBase(Stat.Agility,100);
        attacker.SetPos(new Vec2i(x0,y0)); target.SetPos(new Vec2i(x0+1,y0));
        int originalInt = attacker.Unit.GetStatBase(Stat.Intelligence);
        attacker.Unit.SetStatBase(Stat.Intelligence,1);
        float meleeAim = target.GetAttackChance(attacker,false,true);
        double meleeDamage = (double)C(attacker,"WeaponDamagePrecise",target,false,1f,false,false);
        float lowIntCrit = attacker.CritCheck(attacker,target);
        attacker.Unit.SetStatBase(Stat.Intelligence,100);
        if(Math.Abs(target.GetAttackChance(attacker,false,true)-meleeAim)>.0001f || Math.Abs((double)C(attacker,"WeaponDamagePrecise",target,false,1f,false,false)-meleeDamage)>.0001)
            throw new Exception("Ordinary melee accuracy or base damage changed with attacker INT.");
        if(attacker.CritCheck(attacker,target)<=lowIntCrit) throw new Exception("Physical critical chance did not retain its INT rule.");
        attacker.Unit.SetStatBase(Stat.Intelligence,originalInt);
        var push=((IDictionary)G(T("SpellList"),"SpellDict"))[SpellTypes.Push];
        var called=((IDictionary)G(T("SpellList"),"SpellDict"))[SpellTypes.CalledShot];
        var cast=T("Spell").GetMethod("TryCast",Flags,null,new[]{typeof(Actor_Unit),typeof(Actor_Unit)},null);
        var events=L(G(mode,"Log"),"events"); var outcomes=new HashSet<string>();
        int sampled=0, hitSeed=0;
        for(int seed=1;seed<=700 && outcomes.Count<4;seed++)
        {
            target.SetPos(new Vec2i(x0+1,y0)); target.Unit.Health=target.Unit.MaxHealth; target.Unit.SetBarrier(0);
            S(target.Unit,"DamageRemainderMillionths",0); L(target.Unit,"StatusEffects").Clear();
            attacker.Movement=3; S(attacker,"MovedThisTurn",false); S(attacker,"WeaponAttackThisTurn",false);
            S(attacker.Unit,"PushCooldown",0); S(attacker.Unit,"Mana",1000); int mana=attacker.Unit.Mana;
            State.Rand=new Rand(seed); int before=events.Count;
            if(!(bool)cast.Invoke(push,new object[]{attacker,target})) throw new Exception("Push could not be cast in its valid fixture.");
            if ((bool)G(G(mode,"Opportunities"),"Busy") || events.Cast<object>().Skip(before).Any(e => (bool)G(e,"Opportunity")))
                throw new Exception("Push triggered an opportunity attack.");
            if(attacker.Unit.Mana != mana-12 || (int)G(attacker.Unit,"PushCooldown") != 3) throw new Exception("Push did not consume 12 mana and enter cooldown.");
            var hit=events.Cast<object>().Skip(before).LastOrDefault(e=>ReferenceEquals(G(e,"Unit"),attacker.Unit) && ReferenceEquals(G(e,"Target"),target.Unit) && (G(e,"Type").ToString()=="Hit" || G(e,"Type").ToString()=="Miss"));
            if(hit==null) throw new Exception("Push did not produce a weapon result.");
            string result=G(hit,"Type").ToString()=="Miss" ? "miss" : (string)G(hit,"WeaponResult") ?? "hit";
            if (result == "hit") hitSeed = seed;
            bool moved=target.Position.x!=x0+1 || target.Position.y!=y0;
            if(moved != (result=="hit" || result=="critical")) throw new Exception("Push displacement did not match the hit result: "+result);
            int dealt=target.Unit.MaxHealth-target.Unit.Health;
            target.SetPos(new Vec2i(x0+1,y0)); target.Unit.Health=target.Unit.MaxHealth; target.Unit.SetBarrier(0);
            S(target.Unit,"DamageRemainderMillionths",0); L(target.Unit,"StatusEffects").Clear();
            attacker.Movement=3; S(attacker,"MovedThisTurn",false); S(attacker,"WeaponAttackThisTurn",false); S(attacker.Unit,"Mana",mana-12);
            State.Rand=new Rand(seed); attacker.Attack(target,false);
            int ordinary=target.Unit.MaxHealth-target.Unit.Health;
            if(result=="hit" || result=="critical")
            { if(Math.Abs(dealt - ordinary*.75) > 2) throw new Exception("Push normal/critical damage was not approximately 75% of the matching attack."); }
            else if(Math.Abs(dealt-ordinary)>1) throw new Exception("Push changed graze or miss damage.");
            outcomes.Add(result); sampled++;
        }
        if(!new[]{"hit","critical","graze","miss"}.All(outcomes.Contains)) throw new Exception("Could not sample all Push result types: "+string.Join(",",outcomes.ToArray()));
        var blocker=actors.First(a=>a!=attacker && a!=target && a!=archer);
        blocker.SetPos(new Vec2i(x0+2,y0)); target.SetPos(new Vec2i(x0+1,y0)); target.Unit.Health=target.Unit.MaxHealth;
        attacker.Movement=3; S(attacker,"MovedThisTurn",false); S(attacker,"WeaponAttackThisTurn",false); S(attacker.Unit,"PushCooldown",0); S(attacker.Unit,"Mana",1000);
        State.Rand=new Rand(hitSeed);
        if(!(bool)cast.Invoke(push,new object[]{attacker,target}) || target.Position.x!=x0+1 || target.Position.y!=y0)
            throw new Exception("Push displaced a target into a blocked tile.");
        blocker.SetPos(new Vec2i(15,15)); target.SetPos(new Vec2i(x0+1,y0)); target.Unit.Health=1; target.Unit.SetBarrier(0);
        attacker.Movement=3; S(attacker,"MovedThisTurn",false); S(attacker,"WeaponAttackThisTurn",false); S(attacker.Unit,"PushCooldown",0); S(attacker.Unit,"Mana",1000);
        State.Rand=new Rand(hitSeed);
        bool downingCast = (bool)cast.Invoke(push,new object[]{attacker,target});
        if(!downingCast || !(bool)G(target.Unit,"Downed") || target.Movement != 0 || target.Position.x!=x0+2)
        {
            var dest=new Vec2i(x0+2,y0); bool open=(bool)C(T("TacticalUtilities"),"OpenTile",dest,target);
            bool busy=(bool)G(G(mode,"Opportunities"),"Busy"); target.Movement=3; S(target,"MovedThisTurn",false);
            bool direct=(bool)C(target,"ForcePushTo",dest,G(mode,"tiles"),0f);
            throw new Exception("Downing Push diagnostic: cast=" + downingCast + " down=" + G(target.Unit,"Downed") + " hp=" + target.Unit.Health + " position=" + target.Position.x + "," + target.Position.y + " expected=" + (x0+2) + "," + y0 + " open="+open+" busy="+busy+" direct="+direct+" last=" + string.Join("/",events.Cast<object>().Skip(Math.Max(0,events.Count-3)).Select(e=>G(e,"Type")+":"+G(e,"WeaponResult")).ToArray()));
        }
        S(target.Unit,"Downed",false); target.Unit.Health=target.Unit.MaxHealth;
        var ai=G(mode,"currentAI"); var protect=typeof(TacticalAI).GetMethod("PushProtectsAlly",Flags);
        attacker.SetPos(new Vec2i(x0,y0)); target.SetPos(new Vec2i(x0+1,y0)); archer.SetPos(new Vec2i(x0,y0-1));
        if(!(bool)protect.Invoke(ai,new object[]{attacker,target})) throw new Exception("AI did not recognize a Push that frees an archer.");
        blocker.SetPos(new Vec2i(x0+2,y0));
        if((bool)protect.Invoke(ai,new object[]{attacker,target})) throw new Exception("AI accepted a blocked protective Push.");
        blocker.SetPos(new Vec2i(15,15)); archer.SetPos(new Vec2i(x0+1,y0-1));
        if((bool)protect.Invoke(ai,new object[]{attacker,target})) throw new Exception("AI accepted a Push that leaves the ally adjacent.");
        archer.SetPos(new Vec2i(x0,y0)); target.SetPos(new Vec2i(x0+3,y0)); attacker.SetPos(new Vec2i(15,15));
        archer.UpdateBestWeapons(); archer.Movement=3; S(archer.Unit,"Mana",1000); S(archer.Unit,"CalledShotCooldown",0);
        int archerInt=archer.Unit.GetStatBase(Stat.Intelligence); archer.Unit.SetStatBase(Stat.Intelligence,1);
        float rangedAim=target.GetAttackChance(archer,true,true); double rangedDamage=(double)C(archer,"WeaponDamagePrecise",target,true,1f,false,false);
        archer.Unit.SetStatBase(Stat.Intelligence,100);
        if(Math.Abs(target.GetAttackChance(archer,true,true)-rangedAim)>.0001f || Math.Abs((double)C(archer,"WeaponDamagePrecise",target,true,1f,false,false)-rangedDamage)>.0001)
            throw new Exception("Ordinary ranged accuracy or base damage changed with attacker INT.");
        archer.Unit.SetStatBase(Stat.Intelligence,archerInt);
        float ordinaryChance=target.GetAttackChance(archer,true,true); float calledChance=(float)C(called,"HitChance",archer,target);
        if(Math.Abs(calledChance-Math.Min(1f,ordinaryChance+.2f))>.0001f) throw new Exception("Called Shot did not add 20 percentage points to final odds.");
        int beforeMana=archer.Unit.Mana;
        if(!(bool)cast.Invoke(called,new object[]{archer,target}) || archer.Unit.Mana != beforeMana-12 || (int)G(archer.Unit,"CalledShotCooldown")!=3)
            throw new Exception("Called Shot did not spend 12 mana or enter cooldown.");
        archer.Movement=3; int during=archer.Unit.Mana;
        if((bool)cast.Invoke(called,new object[]{archer,target}) || archer.Unit.Mana!=during) throw new Exception("Called Shot bypassed its cooldown.");
        var calledBook=(Item)C(T("CompanyEquipment"),"Create","ability.called-shot");
        var oldBook=archer.Unit.Items[8]; if(oldBook!=null) L(state,"Inventory").Remove(oldBook);
        L(state,"Inventory").Add(calledBook); archer.Unit.SetItem(calledBook,8); archer.UpdateBestWeapons();
        var useRanged=typeof(TacticalAI).GetMethod("UseRangedAttack",Flags);
        archer.Unit.SetStatBase(Stat.Agility,200); target.Unit.SetStatBase(Stat.Agility,1);
        archer.Movement=3; S(archer,"MovedThisTurn",false); S(archer,"WeaponAttackThisTurn",false); S(archer.Unit,"CalledShotCooldown",0); S(archer.Unit,"Mana",1000);
        if(target.GetAttackChance(archer,true,true)<=.85f) throw new Exception("High-accuracy AI test did not reach its threshold.");
        int highMana=archer.Unit.Mana; useRanged.Invoke(ai,new object[]{archer,target});
        if(archer.Unit.Mana!=highMana || (int)G(archer.Unit,"CalledShotCooldown")!=0) throw new Exception("AI used Called Shot above 85% accuracy.");
        archer.Unit.SetStatBase(Stat.Agility,6); target.Unit.SetStatBase(Stat.Agility,100);
        archer.Movement=3; S(archer,"MovedThisTurn",false); S(archer,"WeaponAttackThisTurn",false); S(archer.Unit,"CalledShotCooldown",0); S(archer.Unit,"Mana",1000);
        if(target.GetAttackChance(archer,true,true)>.85f) throw new Exception("Low-accuracy AI test did not reach its threshold.");
        int lowMana=archer.Unit.Mana; useRanged.Invoke(ai,new object[]{archer,target});
        if(archer.Unit.Mana!=lowMana-12 || (int)G(archer.Unit,"CalledShotCooldown")!=3) throw new Exception("AI did not use an available Called Shot at or below 85% accuracy.");
        for(int i=2;i>=0;i--)
        {
            archer.NewTurn();
            if((int)G(archer.Unit,"CalledShotCooldown")!=i) throw new Exception("Called Shot cooldown did not advance once per turn.");
        }
        archer.Movement=3; S(archer.Unit,"Mana",11);
        if((bool)cast.Invoke(called,new object[]{archer,target}) || archer.Unit.Mana!=11) throw new Exception("Called Shot spent unavailable mana.");
        S(archer.Unit,"Mana",1000); target.SetPos(new Vec2i(x0+1,y0));
        int adjacentMana=archer.Unit.Mana;
        if((bool)cast.Invoke(called,new object[]{archer,target}) || archer.Unit.Mana!=adjacentMana) throw new Exception("Called Shot worked while an enemy was adjacent.");
        target.SetPos(new Vec2i(x0+3,y0));
        S(attacker.Unit,"PushCooldown",3);
        for(int i=2;i>=0;i--)
        {
            attacker.NewTurn();
            if((int)G(attacker.Unit,"PushCooldown")!=i) throw new Exception("Push cooldown did not advance once per turn.");
        }
        S(archer.Unit,"CalledShotCooldown",3);
        S(attacker.Unit,"PushCooldown",3); C(session,"Capture"); var copy=Clone(C(T("CompanySnapshot"),"Take",state));
        C(T("CompanyBattleSnapshot"),"RequirePreserved",state,copy);
        var loaded=L(G(G(copy,"Battle"),"Tactical"),"units").Cast<Actor_Unit>().ToArray();
        if((int)G(loaded[Array.IndexOf(actors,attacker)].Unit,"PushCooldown")!=3 || (int)G(loaded[Array.IndexOf(actors,archer)].Unit,"CalledShotCooldown")!=3)
            throw new Exception("Weapon ability cooldowns did not survive battle save/load.");
        File.WriteAllLines(Path.Combine(folder,"weapon-mechanics-check.txt"),new[]{"Push tested over "+sampled+" seeded outcomes: "+string.Join(", ",outcomes.ToArray()),
            "Normal and critical Push damage, graze/miss damage, blocked and downing-hit displacement compared with matched ordinary attacks.",
            "AI protective Push checks, Called Shot thresholds, 12-mana cost, cooldown and battle-save persistence verified.",
            "Ordinary melee/ranged base accuracy and damage remained independent of attacker INT; physical critical chance retained INT scaling."});
    }
    static void VerifyCarrierReactions(Actor_Unit[] actors, object mode, object session, object state, string folder)
    {
        var friends = actors.Where(a => a.Unit.Side == 0).ToArray();
        var enemies = actors.Where(a => a.Unit.Side == 1).ToArray();
        if (friends.Length < 1 || enemies.Length < 4) throw new Exception("Carrier fixture needs one company unit and four enemies.");
        var carrier = friends.First(a => a.Unit.Predator);
        var prey = enemies[0]; var first = enemies[1]; var second = enemies[2]; var nextPrey = enemies[3];
        foreach (var actor in actors) actor.SetPos(new Vec2i(1, 1));
        carrier.SetPos(new Vec2i(8, 8)); prey.SetPos(new Vec2i(7, 8));
        first.SetPos(new Vec2i(8, 9)); second.SetPos(new Vec2i(9, 8)); nextPrey.SetPos(new Vec2i(13, 13));
        carrier.Unit.Health = carrier.Unit.MaxHealth; carrier.Unit.SetBarrier(9999); carrier.Movement = 3;
        S(carrier, "OpportunityAttacksSinceSwallow", 4);
        C(carrier.PredatorComponent, "ForceConsume", prey, PreyLocation.stomach);
        if ((int)G(carrier, "OpportunityAttacksSinceSwallow") != 0) throw new Exception("Swallow did not reset reaction history.");

        var ai = G(mode, "currentAI");
        var protect = typeof(TacticalAI).GetMethod("TryProtectOwnPrey", Flags);
        var pathField = typeof(TacticalAI).GetField("path", Flags);
        if (!(bool)protect.Invoke(ai, new object[]{carrier}) || pathField.GetValue(ai) == null)
            throw new Exception("Carrier did not plan its initial breakaway.");
        var planned = pathField.GetValue(ai);
        var path = (IList)G(planned, "Path");
        if (!(bool)G(planned, "CarrierRetreat") || !(bool)C(T("OpportunityAttacks"), "RouteHasReaction", carrier, path))
            throw new Exception("Initial retreat did not accept the adjacent reactions.");
        var step = path[0]; var destination = new Vec2i((int)G(step, "X"), (int)G(step, "Y"));
        var reactions = G(mode, "Opportunities");
        if (!(bool)C(reactions, "Begin", carrier, destination)) throw new Exception("The initial movement did not queue reactions.");
        C(reactions, "Advance", 0f);
        if ((int)G(carrier, "OpportunityAttacksSinceSwallow") != 2) throw new Exception("Both initial opportunity attacks were not counted.");
        if (!(bool)C(carrier, "MoveTo", destination, G(mode, "tiles"), 0f, false)) throw new Exception("Initial breakaway did not complete after reactions.");

        C(session, "Capture"); var clone = Clone(C(T("CompanySnapshot"), "Take", state));
        C(T("CompanyBattleSnapshot"), "RequirePreserved", state, clone);
        var savedActors = L(G(G(clone, "Battle"), "Tactical"), "units").Cast<Actor_Unit>().ToArray();
        int actorIndex = Array.IndexOf(actors, carrier);
        if ((int)G(savedActors[actorIndex], "OpportunityAttacksSinceSwallow") != 2) throw new Exception("Reaction count was lost in the battle save.");

        first.SetPos(new Vec2i(carrier.Position.x, carrier.Position.y + 1));
        second.SetPos(new Vec2i(13, 12)); carrier.Movement = 3;
        pathField.SetValue(ai, null);
        if (!(bool)protect.Invoke(ai, new object[]{carrier})) throw new Exception("Carrier did not handle a subsequent turn.");
        var later = pathField.GetValue(ai);
        if (later != null && (bool)C(T("OpportunityAttacks"), "RouteHasReaction", carrier, G(later, "Path")))
            throw new Exception("Carrier planned a second opportunity attack.");
        foreach (var actor in actors) actor.SetPos(new Vec2i(15, 15));
        int safeX = -1, safeY = -1;
        for (int x = 4; x < 12 && safeX < 0; x++) for (int y = 4; y < 12 && safeX < 0; y++)
            if ((bool)C(T("TacticalUtilities"), "OpenTile", x, y, carrier) && (bool)C(T("TacticalUtilities"), "OpenTile", x - 1, y, carrier) &&
                (bool)C(T("TacticalUtilities"), "OpenTile", x + 3, y, carrier)) { safeX = x; safeY = y; }
        if (safeX < 0) throw new Exception("No open tiles for the safe-retreat fixture.");
        carrier.SetPos(new Vec2i(safeX, safeY)); first.SetPos(new Vec2i(safeX + 3, safeY));
        carrier.Movement = 3; S(carrier, "OpportunityAttacksSinceSwallow", 2); pathField.SetValue(ai, null);
        if (!(bool)protect.Invoke(ai, new object[]{carrier})) throw new Exception("Carrier did not consider a safe retreat.");
        var safeRetreat = pathField.GetValue(ai);
        if (safeRetreat == null || (bool)C(T("OpportunityAttacks"), "RouteHasReaction", carrier, G(safeRetreat, "Path")))
        {
            var pressure = typeof(TacticalAI).GetMethod("NearbyEnemyPressure", Flags);
            var points = new[] { new Vec2i(safeX - 1,safeY), new Vec2i(safeX,safeY - 1), new Vec2i(safeX,safeY + 1) };
            var lines = new List<string> { "actor=" + DecisionState(ai, actors), "pressure=" + pressure.Invoke(ai, new object[]{carrier, carrier.Position}) };
            foreach (var point in points)
            {
                var route = C(T("TacticalPathfinder"), "GetPath", carrier.Position, point, 0, carrier, 3, false, true) as IList;
                lines.Add(point.x + "," + point.y + " open=" + C(T("TacticalUtilities"), "OpenTile", point, carrier) + " pressure=" + pressure.Invoke(ai, new object[]{carrier,point}) + " path=" + (route == null ? "null" : route.Count.ToString()));
            }
            File.WriteAllLines(Path.Combine(folder, "safe-retreat-diagnostics.txt"), lines.ToArray());
            throw new Exception("Carrier failed to take an available reaction-free retreat.");
        }
        S(carrier, "OpportunityAttacksSinceSwallow", 2);
        C(carrier.PredatorComponent, "ForceConsume", nextPrey, PreyLocation.stomach);
        if ((int)G(carrier, "OpportunityAttacksSinceSwallow") != 0) throw new Exception("Another swallow did not reset reaction history.");
        C(carrier.PredatorComponent, "FreeUnit", prey, false);
        foreach (var actor in actors) if (actor != carrier && actor != prey && actor != first) actor.SetPos(new Vec2i(1, 1));
        carrier.SetPos(new Vec2i(1, 1)); prey.SetPos(new Vec2i(1, 1)); first.SetPos(new Vec2i(1, 1));
        int ox = -1, oy = -1;
        for (int x = 3; x < 12 && ox < 0; x++) for (int y = 3; y < 12 && ox < 0; y++)
            if ((bool)C(T("TacticalUtilities"), "OpenTile", x, y, carrier) && (bool)C(T("TacticalUtilities"), "OpenTile", x + 1, y, carrier) &&
                (bool)C(T("TacticalUtilities"), "OpenTile", x + 2, y, carrier) && (bool)C(T("TacticalUtilities"), "OpenTile", x, y + 1, carrier)) { ox = x; oy = y; }
        if (ox < 0) throw new Exception("No open tiles for pursuit fixture.");
        carrier.SetPos(new Vec2i(ox, oy)); prey.SetPos(new Vec2i(ox, oy + 1)); first.SetPos(new Vec2i(ox + 2, oy));
        carrier.Unit.SetStatBase(Stat.Strength, 200); carrier.Unit.Health = carrier.Unit.MaxHealth;
        carrier.Unit.SetBarrier(0); carrier.Movement = 3;
        var charge = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(T("PathNode")));
        charge.Add(Activator.CreateInstance(T("PathNode"), new object[]{ox + 1, oy}));
        if (!(bool)C(T("OpportunityAttacks"), "CanAffordCharge", carrier, first, charge))
            throw new Exception("A high-payoff, affordable threatened charge was rejected.");
        carrier.Unit.Health = 1;
        if ((bool)C(T("OpportunityAttacks"), "CanAffordCharge", carrier, first, charge))
            throw new Exception("A dangerous threatened charge was accepted at critical HP.");
        prey.SetPos(new Vec2i(12, 12));
        if (!(bool)C(T("OpportunityAttacks"), "CanAffordCharge", carrier, first, charge))
            throw new Exception("An unthreatened charge was rejected at critical HP.");
        File.WriteAllLines(Path.Combine(folder, "carrier-check.txt"), new[]{
            "Carrier planned initial threatened breakaway; two reactions counted; movement completed.",
            "Battle snapshot round trip preserved the count; later retreat avoided further reactions and retained safe escape routes.",
            "A subsequent successful swallow reset the count.",
            "Pursuit allowed an affordable high-payoff reaction, rejected it at critical HP, and allowed a safe route." });
    }
    static void Kit(object state,object c,int role,int tier,bool light)
    {
        string[] keys={"helmet","torso","legs","arms"};
        string weapon=role==1?(tier==1?"weapon.hunting":tier==2?"weapon.compound":"weapon.bow.3"):(tier==1?"weapon.cleaver":"weapon.mace."+tier);
        if (role != 2 || !Environment.GetCommandLineArgs().Contains("-balanceSquadGear"))
            EquipBuy(state,c,weapon,role==1?6:5);
        for(int slot=0;slot<4;slot++)
        {
            string id=tier==1?light?(slot==2?"armor.legs":"armor."+keys[slot]+".light.1"):(slot==2?"armor.legs.heavy.1":"armor."+keys[slot]):"armor."+keys[slot]+(light?".light.":".heavy.")+tier;
            EquipBuy(state,c,id,slot);
        }
        // A sponsored challenge should not leave level-10 mages with recruit books.
        // Their two slots exercise existing summoning and movement-control options.
        if (role == 2 && tier >= 2 && Environment.GetCommandLineArgs().Contains("-balanceHardStudy"))
        {
            foreach (var entry in new[] { new { Id = "spell.summon", Slot = 7 }, new { Id = "spell.bolas", Slot = 8 } })
            {
                var definition = C(T("CompanyEquipment"), "Find", entry.Id);
                var item = (Item)C(T("CompanyEquipment"), "Create", entry.Id);
                L(state, "Inventory").Add(item);
                S(state, "Gold", (int)G(state, "Gold") - (int)G(definition, "Cost"));
                C(T("CompanyEquipment"), "Equip", state, c, item, entry.Slot);
            }
        }
    }
    static void EquipBuy(object state,object c,string id,int slot)
    {
        if(U(c).Items[slot]!=null && (string)G(U(c).Items[slot],"CompanyDefinitionId")==id)return;
        C(T("CompanyEquipment"),"Buy",state,id);var item=(Item)L(state,"Inventory")[L(state,"Inventory").Count-1];C(T("CompanyEquipment"),"Equip",state,c,item,slot);
    }
    static IEnumerator BattleRun(Scenario scenario,int seed,Battle row)
    {
        bool sponsored=scenario.level>1 || scenario.leaderLevel>1 || scenario.gear>0 || scenario.roles.Length>3;
        var state=Fresh(seed,scenario.roles,scenario.level,scenario.leaderLevel,sponsored);var company=Members(state);
        if (scenario.wolfDuel)
        {
            foreach (var member in company)
            {
                var wolf = U(C(T("CompanyContracts"), "AnimalEnemyAtLevel", state, Race.FeralWolves, scenario.level));
                wolf.Side = 0; wolf.FixedSide = 0;
                S(member, "Unit", wolf);
                foreach (var item in wolf.Items.Where(item => item != null)) L(state, "Inventory").Add(item);
            }
        }
        if (Environment.GetCommandLineArgs().Contains("-balanceAnimalDuels") || Environment.GetCommandLineArgs().Contains("-balanceAnimalDuelsAdvanced"))
        {
            var ordinary = C(T("CompanyContracts"), "SapientEnemyAtLevel", state, Race.Gnolls, 0, scenario.level);
            var warrior = U(ordinary); warrior.Side = 0; warrior.FixedSide = 0;
            for (int slot = 0; slot < warrior.Items.Length; slot++) warrior.SetItem(null, slot);
            warrior.SetItem((Item)C(T("CompanyEquipment"), "Create", "weapon.mace"), 5);
            warrior.UpdateSpells(); warrior.Health = warrior.MaxHealth;
            S(company[0], "Unit", warrior);
            foreach (var item in warrior.Items.Where(item => item != null)) L(state, "Inventory").Add(item);
        }
        if (scenario.spellReview != null)
            foreach (var member in company)
            {
                var unit = U(member);
                var bolt = (Item)C(T("CompanyEquipment"), "Create", "spell.bolt");
                var extra = scenario.spellReview == "cinder" ? (Item)C(T("CompanyEquipment"), "Create", "spell.cinder") : null;
                var bow = scenario.spellReview == "bow" ? (Item)C(T("CompanyEquipment"), "Create", "weapon.bow") : null;
                L(state, "Inventory").Add(bolt);
                if (extra != null) L(state, "Inventory").Add(extra);
                if (bow != null) L(state, "Inventory").Add(bow);
                unit.SetItem(bolt, 7); unit.SetItem(extra, 8); unit.SetItem(bow, 6);
                unit.UpdateSpells();
            }
        row.fixtureFunding=sponsored?30000-(int)G(T("CompanyEconomy"),"StartingGold"):0;S(state,"Reputation",25);
        if (scenario.armorOnly)
            foreach (var member in company) CalibrationArmor(state, member, scenario);
        else if(scenario.gear>0)for(int i=0;i<company.Length;i++)Kit(state,company[i],scenario.roles[i],scenario.gear,scenario.light);
        if (scenario.oneBowUpgrade)
        {
            int archer = Array.FindIndex(scenario.roles, role => role == 1);
            if (archer < 0) throw new InvalidOperationException("Bow-upgrade fixture requires a ranged company member.");
            EquipBuy(state, company[archer], "weapon.hunting", 6);
        }
        string mageBook = StringArgument("-balanceMageBook");
        if (mageBook != null && scenario.gear > 0)
        {
            var definition = C(T("CompanyEquipment"), "Find", mageBook);
            if (definition == null || (bool)G(definition, "Retired") || (int)G(definition, "SpellPowerTier") < 1 ||
                (int)G(definition, "SpellPowerTier") > 3) throw new InvalidOperationException("Invalid synthetic mage spellbook.");
            for (int i = 0; i < company.Length; i++)
                if (scenario.roles[i] == 2)
                {
                    var item = (Item)C(T("CompanyEquipment"), "Create", mageBook);
                    L(state, "Inventory").Add(item);
                    U(company[i]).SetItem(item, 8); U(company[i]).UpdateSpells();
                }
        }
        if ((Environment.GetCommandLineArgs().Contains("-balanceSummonVariety") || Environment.GetCommandLineArgs().Contains("-balanceAnimalRolesStudy")) &&
            !Environment.GetCommandLineArgs().Contains("-balanceNoUltimateBooks"))
            for (int i = 0; i < company.Length; i++)
                if (scenario.roles[i] == 2)
                {
                    string[] books = { "spell.summon", "spell.massvalor" };
                    for (int slot = 0; slot < books.Length; slot++)
                    {
                        var item = (Item)C(T("CompanyEquipment"), "Create", books[slot]);
                        L(state, "Inventory").Add(item); U(company[i]).SetItem(item, 7 + slot);
                    }
                    U(company[i]).UpdateSpells();
                }
        S(state,"Reputation",0);
        if (Environment.GetCommandLineArgs().Contains("-balanceMatchPower"))
        {
            double force = (double)C(T("CompanyPower"), "Force", (object)company.Select(U).ToArray());
            scenario.rating = Math.Max(1, Math.Min(20, (int)Math.Round((force - 45) / 30)));
            row.rating = scenario.rating;
        }
        for(int i=0;i<company.Length;i++)
        {
            U(company[i]).Health=Math.Max(1,(int)(U(company[i]).MaxHealth*scenario.hp));
            if(scenario.injury && i==1)C(T("CompanyInjuries"),"Add",U(company[i]),Enum.Parse(T("CompanyBodyPart"),"Eyes"),Enum.Parse(T("CompanyInjuryGrade"),"Battered"));
        }
        int initialInjuries=company.Sum(c=>L(U(c),"Injuries").Count);
        row.gearValue=company.Sum(c=>(int)C(T("CompanyEquipment"),"GearPrice",U(c)));row.setupSpent=(int)G(T("CompanyEconomy"),"StartingGold")+row.fixtureFunding-(int)G(state,"Gold");
        int home=(int)G(state,"Position"),tile=(int)G(L(state,"Contracts")[0],"Tile");
        if(scenario.road)
        {
            S(state,"Position",tile);
            for(int attempt=0;attempt<200;attempt++)
            {
                S(state,"RoadEvent",null);S(state,"Battle",null);S(state,"NextRoadEventDay",0);C(T("CompanyRoadEvents"),"AfterTravel",state,home);
                if(G(state,"RoadEvent")!=null && G(G(state,"RoadEvent"),"Kind").ToString()=="SpitterSlugs")break;
            }
            if(G(state,"Battle")==null)throw new Exception("Could not select a native slug encounter.");
            if(scenario.slugs>0)
            {
                var occurrence=G(state,"RoadEvent");var ids=(List<string>)G(occurrence,"EnemyIds");var characters=L(state,"Characters");
                foreach(var c in characters.Cast<object>().Where(c=>ids.Contains(Id(c))).ToArray())characters.Remove(c);
                ids.Clear();for(int i=0;i<scenario.slugs;i++){var c=C(T("CompanyContracts"),"Enemy",state,Race.SpitterSlugs,1);S(c,"Employment",Enum.Parse(T("CompanyEmployment"),"Unavailable"));characters.Add(c);ids.Add(Id(c));}
            }
        }
        else if (scenario.naturalOffer != null)
        {
            var town = L(state, "Towns").Cast<object>().First(t => (int)G(t, "Tile") == home);
            if (!scenario.naturalOffer.StartsWith("opening", StringComparison.Ordinal))
            {
                town = L(state, "Towns").Cast<object>().First(t => (int)G(t, "ContractRefreshDay") == 0);
                home = (int)G(town, "Tile"); S(state, "Position", home);
                S(state, "ElapsedDays", scenario.naturalDay); S(state, "Reputation", scenario.naturalReputation);
                S(state, "ContractsCompleted", scenario.naturalWins);
                C(T("CompanyContracts"), "EnsureTown", state, town);
            }
            var offers = L(state, "Contracts").Cast<object>().Where(c => (string)G(c, "TownId") == Id(town) && G(c, "Status").ToString() == "Offered").ToArray();
            var eligible = offers.Where(c => scenario.naturalOffer == "boss" ? G(c, "Objective").ToString() == "RoutBoss" : G(c, "Objective").ToString() != "RoutBoss").ToArray();
            if (eligible.Length == 0) throw new InvalidOperationException("No matching natural contract was offered.");
            var contract = (scenario.naturalOffer == "hard" || scenario.naturalOffer == "opening-hard") ? eligible.OrderByDescending(c => (int)G(c, "Rating")).First() : eligible.OrderBy(c => (int)G(c, "Rating")).First();
            if (scenario.forcedAuditRating > 0)
            {
                S(contract, "Rating", scenario.forcedAuditRating);
                if (report.battles.Count == 1) report.assumptions.Add("Early rating comparison overrides selected offer ratings for isolated battles; ratings 3 and 4 may not be normally offered at the synthetic reputation. Rewards were not recalibrated; do not use these fixtures for economy analysis.");
            }
            row.rating = (int)G(contract, "Rating"); tile = (int)G(contract, "Tile");
            C(T("CompanyContracts"), "Accept", state, contract);
            S(state, "Position", tile); C(T("CompanyBattleSession"), "Prepare", state, contract);
            S(G(state, "Battle"), "PositionCommitted", true);
        }
        else
        {
            object[] enemies;
            if (Environment.GetCommandLineArgs().Contains("-balanceMirror"))
            {
                enemies = company.Select(member =>
                {
                    var clone = SerializationUtility.DeserializeValue<object>(SerializationUtility.SerializeValue(member, DataFormat.Binary), DataFormat.Binary);
                    S(clone, "Id", Guid.NewGuid().ToString("N"));
                    S(clone, "Employment", Enum.Parse(T("CompanyEmployment"), "Unavailable"));
                    foreach (var item in U(clone).Items.Where(item => item != null))
                        S(item, "CompanyInstanceId", Guid.NewGuid().ToString("N"));
                    C(U(clone), "BindCompanyItems", G(T("CompanyEquipment"), "Repository"));
                    U(clone).SetName("Rival " + U(clone).Name); U(clone).Side = 1; U(clone).FixedSide = 1;
                    return clone;
                }).ToArray();
            }
            else if (scenario.fixedEnemyRaces != null)
            {
                var enemyState = C(T("CompanyCampaign"), "Generate", seed + 7000, false);
                var races = new[] { Race.Gnolls, Race.Avians, Race.Lizards, Race.SpitterSlugs, Race.SpringSlugs, Race.RockSlugs, Race.CoralSlugs, Race.FeralWolves, Race.Mantis };
                enemies = scenario.fixedEnemyRaces.Select(r => (Environment.GetCommandLineArgs().Contains("-balanceMantisStudy") || Environment.GetCommandLineArgs().Contains("-balanceAnimalDuels") || Environment.GetCommandLineArgs().Contains("-balanceAnimalDuelsAdvanced")) ?
                    C(T("CompanyContracts"), "AnimalEnemyAtLevel", enemyState, races[r], scenario.fixedEnemyRating) :
                    Environment.GetCommandLineArgs().Contains("-balanceAnimalRolesStudy") &&
                    r >= 3 ? C(T("CompanyContracts"), "AnimalEnemyAtLevel", enemyState, races[r], scenario.fixedEnemyRating - 1) :
                    C(T("CompanyContracts"), "Enemy", enemyState, races[r], scenario.fixedEnemyRating)).ToArray();
            }
            else if (calibration && report.enemyReference != null)
                enemies = ReferenceEnemies(seed, scenario);
            else
            {
                var enemyState=C(T("CompanyCampaign"),"Generate",seed+7000,false);
                double budgetOverride = scenario.auditRelativeBudget > 0 ?
                    (double)C(T("CompanyPower"), "Force", (object)company.Select(U).ToArray()) * scenario.auditRelativeBudget : scenario.auditBudget;
                if (budgetOverride > 0) S(T("CompanyContracts"), "ForceBudgetAuditOverride", (double?)budgetOverride);
                if (scenario.auditEnemyRating > 0) S(T("CompanyContracts"), "EnemyRatingAuditOverride", (int?)scenario.auditEnemyRating);
                try { enemies=((IEnumerable)C(T("CompanyContracts"),"Generate",enemyState,scenario.rating,false,null)).Cast<object>().ToArray(); }
                finally { S(T("CompanyContracts"), "ForceBudgetAuditOverride", null); S(T("CompanyContracts"), "EnemyRatingAuditOverride", null); }
            }
            if (Environment.GetCommandLineArgs().Contains("-balanceEightVsEight"))
            {
                var forced = enemies.ToList();
                while (forced.Count < 8)
                    forced.Add(C(T("CompanyContracts"), "Enemy", state, Race.Gnolls, scenario.level));
                enemies = forced.Take(8).ToArray();
            }
            if (report.enemyReference == null && (scenario.enemyDamageBonus != 0 || scenario.enemyAccuracyBonus != 0))
                foreach (var enemy in enemies)
                    foreach (var weapon in U(enemy).Items.OfType<Weapon>())
                    {
                        S(weapon, "Damage", weapon.Damage + scenario.enemyDamageBonus);
                        S(weapon, "AccuracyModifier", weapon.AccuracyModifier + scenario.enemyAccuracyBonus);
                    }
            foreach(var c in enemies)L(state,"Characters").Add(c);
            var contract=Activator.CreateInstance(T("CompanyContract"));S(contract,"Id",Guid.NewGuid().ToString("N"));S(contract,"TownId",Id(L(state,"Towns")[0]));
            S(contract,"Rating",scenario.rating);S(contract,"Reward",C(T("CompanyContracts"),"Reward",scenario.rating,0));S(contract,"Tile",tile);S(contract,"Deadline",30);
            S(contract,"Status",Enum.Parse(T("CompanyContractStatus"),"Active"));S(contract,"EnemyIds",enemies.Select(Id).ToList());S(contract,"Power",C(T("CompanyPower"),"Force",(object)enemies.Select(U).ToArray()));
            L(state,"Contracts").Add(contract);C(T("CompanyBattleSession"),"Prepare",state,contract);S(G(state,"Battle"),"PositionCommitted",true);S(state,"Position",tile);
        }
        int terrain = IntArgument("-balanceTerrain", 0);
        if (terrain < 0 || terrain > 3) throw new ArgumentOutOfRangeException("Synthetic terrain must be 0 through 3.");
        if (scenario.naturalOffer == null) ((int[])G(state,"Terrain"))[tile]=terrain;
        S(G(state,"Battle"),"Seed",seed+9000);
        if (Environment.GetCommandLineArgs().Contains("-balanceReplayCompany"))
        {
            if (!calibration || report.enemyReference == null)
                throw new ArgumentException("Exact replay requires a validated calibration reference.");
            string original = Path.Combine(report.enemyReference, seed + "-" + scenario.name, "initial-company.bin");
            state = C(T("CompanyCampaignSave"), "Decode", File.ReadAllBytes(original));
            company = Members(state);
            initialInjuries = company.Sum(c => L(U(c), "Injuries").Count);
            row.gearValue = company.Sum(c => (int)C(T("CompanyEquipment"), "GearPrice", U(c)));
            var sourceReport = JsonUtility.FromJson<Report>(File.ReadAllText(Path.Combine(report.enemyReference, "report.json")));
            var sourceRow = sourceReport.battles.Single(b => b.seed == seed && b.scenario == scenario.name);
            row.fixtureFunding = sourceRow.fixtureFunding;
            row.setupSpent = sourceRow.setupSpent;
            if (report.battles.Count == 1)
                report.assumptions.Add("Exact company replay decodes the original initial snapshot for both sides, retaining stats, equipment, battle seed and campaign state. Current gameplay retirement rules apply to stored traits.");
        }
        string snapshot = scenario.researchSnapshot ?? StringArgument("-balanceReplaySnapshot");
        if (snapshot != null)
        {
            string source = Path.GetFullPath(snapshot), logs = Path.GetFullPath("Logs") + Path.DirectorySeparatorChar;
            if (!source.StartsWith(logs, StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Synthetic replay must stay in project Logs.");
            state = C(T("CompanyCampaignSave"), "Decode", File.ReadAllBytes(source));
            if (Environment.GetCommandLineArgs().Contains("-balanceReplayFullHealth"))
                foreach (var character in L(state, "Characters").Cast<object>())
                    if (!(bool)G(U(character), "Digested") && !(bool)G(U(character), "Downed")) U(character).Health = U(character).MaxHealth;
            if (Environment.GetCommandLineArgs().Contains("-balanceReplaySeed")) S(G(state, "Battle"), "Seed", seed);
            company = Members(state);
            row.rating = (int)C(T("CompanyBattleSession"), "Rating", state, G(state, "Battle"));
            initialInjuries = company.Sum(c => L(U(c), "Injuries").Count);
            report.assumptions.Add("Replayed a preserved synthetic campaign battle snapshot; reports are diagnostic, not a new independent sample.");
        }
        if (scenario.summonStudy != null)
        {
            var mage = company.FirstOrDefault(member => (int)G(member, "Focus") == 2);
            if (mage == null) throw new InvalidOperationException("Summon study requires a company mage.");
            string[] books = { scenario.summonStudy == "summon" || scenario.summonStudy == "both" ? "spell.summon" : "spell.bolt",
                scenario.summonStudy == "valor" || scenario.summonStudy == "both" ? "spell.massvalor" : "spell.shield" };
            for (int slot = 0; slot < books.Length; slot++)
            {
                var item = (Item)C(T("CompanyEquipment"), "Create", books[slot]);
                L(state, "Inventory").Add(item); U(mage).SetItem(item, 7 + slot);
            }
            U(mage).UpdateSpells();
        }
        if (scenario.researchMassBook != null)
        {
            var mages = company.Where(member => (int)G(member, "Focus") == 2).ToArray();
            if (mages.Length < 2) throw new InvalidOperationException("Utility study requires two company mages.");
            string[][] books = { new[] { "spell.summon", "spell.bolas" }, new[] { "spell.massvalor", scenario.researchMassBook } };
            for (int i = 0; i < 2; i++)
            {
                for (int slot = 0; slot < 2; slot++)
                {
                    var item = (Item)C(T("CompanyEquipment"), "Create", books[i][slot]);
                    L(state, "Inventory").Add(item);
                    U(mages[i]).SetItem(item, 7 + slot);
                }
                U(mages[i]).UpdateSpells();
            }
        }
        if (scenario.weaponStudy != null)
        {
            var enemies = ((IEnumerable)C(T("CompanyBattleSession"), "Survivors", state, G(state, "Battle"))).Cast<object>().ToArray();
            foreach (var enemy in enemies)
            {
                Unit unit = U(enemy);
                if (C(T("SpeciesPolicy"), "GetKind", unit.Race).ToString() != "Sapient") continue;
                bool melee = unit.Items.OfType<Weapon>().Any(w => w.Range <= 1);
                bool ranged = unit.GetBestRanged() != null;
                foreach (var choice in new[] { new { Id="ability.push", Enabled=melee && (scenario.weaponStudy == "push" || scenario.weaponStudy == "both") },
                    new { Id="ability.called-shot", Enabled=ranged && (scenario.weaponStudy == "called" || scenario.weaponStudy == "both") } })
                {
                    if (!choice.Enabled) continue;
                    int slot = unit.Items[7] == null ? 7 : unit.Items[8] == null ? 8 : -1;
                    if (slot >= 0) { var item=(Item)C(T("CompanyEquipment"), "Create", choice.Id); L(state,"Inventory").Add(item); unit.SetItem(item,slot); }
                }
                unit.UpdateSpells();
            }
            if (Environment.GetCommandLineArgs().Contains("-balancePlayerAbilities"))
            {
                foreach (var member in company)
                {
                    Unit unit = U(member);
                    bool melee = unit.Items.OfType<Weapon>().Any(w => w.Range <= 1);
                    bool ranged = unit.GetBestRanged() != null;
                    string ability = (int)G(member, "Focus") == 1 && ranged ? "ability.called-shot" : melee ? "ability.push" : null;
                    if (ability == null) continue;
                    int slot = unit.Items[7] == null ? 7 : unit.Items[8] == null ? 8 : -1;
                    if (slot >= 0) { var item=(Item)C(T("CompanyEquipment"), "Create", ability); L(state,"Inventory").Add(item); unit.SetItem(item,slot); unit.UpdateSpells(); }
                }
                report.assumptions.Add("Company members also receive a weapon ability suited to their role for manual testing.");
            }
            S(T("Spell"), "AuditEnemyPushCasts", 0); S(T("Spell"), "AuditEnemyPushMoves", 0); S(T("Spell"), "AuditEnemyCalledCasts", 0);
        }
        if (Environment.GetCommandLineArgs().Contains("-balanceVoreThreat"))
        {
            var threats = ((IEnumerable)C(T("CompanyBattleSession"), "Survivors", state, G(state, "Battle"))).Cast<object>()
                .Where(c => U(c).Predator && U(c).Race != Race.SpitterSlugs)
                .OrderByDescending(c => U(c).GetStatBase(Stat.Voracity)).Take(2).ToArray();
            if (threats.Length == 0) throw new InvalidOperationException("The research force has no eligible predator.");
            foreach (var threat in threats)
            {
                var predator = U(threat);
                predator.SetStatBase(Stat.Voracity, predator.GetStatBase(Stat.Voracity) + 30);
            }
            report.assumptions.Add("Experimental fixture: up to two enemy predators receive +30 base VOR after normal generation; this does not change shipped species or contract generation.");
        }
        C(view,"Install",state);var session=Activator.CreateInstance(T("CompanyBattleSession"),Flags,null,new object[]{view,state},null);
        File.WriteAllBytes(Path.Combine(row.folder,"initial-company.bin"),Encode(state));C(session,"Start");
        if (Environment.GetCommandLineArgs().Contains("-balanceIndependentCombatSeed"))
        {
            File.WriteAllText(Path.Combine(row.folder, "starting-conditions.txt"), StartingConditions(gm.TacticalMode));
            State.Rand = new Rand(seed);
            UnityEngine.Random.InitState(seed);
            report.assumptions.Add("After identical battle setup, replace combat random state with the trial seed; terrain and starting deployment retain the recorded battle seed.");
        }
        var mode=gm.TacticalMode;S(mode,"AIAttacker",true);S(mode,"AIDefender",true);S(mode,"IsPlayerTurn",false);S(mode,"turboMode",true);C(mode,"RefreshAIIfNecessary");
        foreach(var camera in Resources.FindObjectsOfTypeAll<Camera>())camera.enabled=false;
        foreach(var renderer in Resources.FindObjectsOfTypeAll<UnityEngine.Tilemaps.TilemapRenderer>())renderer.enabled=false;
        var actors=L(mode,"units").Cast<Actor_Unit>().ToArray();
        if (Environment.GetCommandLineArgs().Contains("-balanceWeaponMechanicsCheck"))
        {
            VerifyWeaponMechanics(actors, mode, session, state, row.folder);
            row.completed = true; row.outcome = "weapon-mechanics-check"; yield break;
        }
        if (Environment.GetCommandLineArgs().Contains("-balanceCarrierCheck"))
        {
            VerifyCarrierReactions(actors, mode, session, state, row.folder);
            row.completed = true; row.outcome = "carrier-check"; yield break;
        }
        if (Environment.GetCommandLineArgs().Contains("-balanceAbsorptionCheck"))
        {
            var pred = actors.First(a => a.Unit.Side == 0 && a.Unit.Predator);
            var victim = actors.First(a => a.Unit.Side == 1 && !a.Unit.IsDead);
            pred.Unit.Health = Math.Max(1, pred.Unit.MaxHealth / 2);
            int before = pred.Unit.Health;
            C(pred.PredatorComponent, "ForceConsume", victim, PreyLocation.stomach);
            S(victim.Unit, "Digested", true); victim.Unit.Health = 0;
            for (int i = 0; i < 3; i++) C(pred.PredatorComponent, "Digest", "");
            if (pred.Unit.Health != before) throw new Exception("Absorption changed the predator's health.");
            File.WriteAllText(Path.Combine(row.folder, "absorption-check.txt"), "Three absorption ticks left predator health unchanged at " + before + ".");
            row.completed = true; row.outcome = "absorption-check"; yield break;
        }
        if (Environment.GetCommandLineArgs().Contains("-balanceBuffCheck"))
        {
            VerifyGroupBuffs(actors, row.folder); row.completed = true; row.outcome = "buff-check"; yield break;
        }
        int shieldPercent = IntArgument("-balanceCompanyShield", 0);
        if (shieldPercent > 0)
            foreach (var actor in actors.Where(a => a.Unit.Side == 0))
                actor.Unit.SetBarrier(actor.Unit.Barrier + (int)Math.Ceiling(actor.Unit.MaxHealth * shieldPercent / 100.0));
        if (Environment.GetCommandLineArgs().Contains("-balanceNeutralShift"))
            foreach (var actor in actors) InstallNeutralShiftTag(actor.Unit);
        row.initial=actors.Select(Snapshot).ToList();row.companyCount=company.Length;row.enemyCount=actors.Count(a=>a.Unit.Side==1);
        if (Environment.GetCommandLineArgs().Contains("-balanceSummonCheck"))
        {
            VerifySummonLimit(actors, mode, session, state, row.folder);
            row.completed = true; row.outcome = "summon-check";
            yield break;
        }
        if (Environment.GetCommandLineArgs().Contains("-balanceVindicationCheck"))
        {
            VerifyVindication(actors, row.folder);
            row.completed = true; row.outcome = "vindication-check";
            yield break;
        }
        if (Environment.GetCommandLineArgs().Contains("-balanceCandidateCheck"))
        {
            VerifyCandidate(actors, row.folder);
            row.completed = true; row.outcome = "candidate-check";
            yield break;
        }
        if (Environment.GetCommandLineArgs().Contains("-balanceStatReview"))
        {
            ReviewStatEffectiveness(actors, row.folder);
            row.completed = true; row.outcome = "stat-review";
            yield break;
        }
        var companyActors=actors.Where(a=>a.Unit.Side==0).ToArray();
        var enemyActors=actors.Where(a=>a.Unit.Side==1).ToArray();
        row.mapSize=(int)G(T("Config"),"TacticalSizeX");
        if(companyActors.Length>0 && enemyActors.Length>0)
        {
            row.companyFormationWidth=companyActors.Max(a=>a.Position.x)-companyActors.Min(a=>a.Position.x)+1;
            row.enemyFormationWidth=enemyActors.Max(a=>a.Position.x)-enemyActors.Min(a=>a.Position.x)+1;
            row.initialClosestDistance=companyActors.SelectMany(a=>enemyActors.Select(b=>Math.Abs(a.Position.x-b.Position.x)+Math.Abs(a.Position.y-b.Position.y))).Min();
        }
        if (Environment.GetCommandLineArgs().Contains("-balanceTrace"))
        {
            var points = new[] { new Vec2i(8,7), new Vec2i(7,8), new Vec2i(8,9), new Vec2i(7,5),
                new Vec2i(8,6), new Vec2i(9,7), new Vec2i(8,5), new Vec2i(4,5), new Vec2i(3,6) };
            File.WriteAllLines(Path.Combine(row.folder, "terrain-trace.txt"), points.Select(p => TerrainState(actors[0], p)).ToArray());
        }
        if (calibration && report.battles.Count == 1)
            VerifyNativeHitRolls(actors.First(a => a.Unit.Side == 0), actors.First(a => a.Unit.Side == 1));
        row.companyPower=(double)C(T("CompanyPower"),"Force",(object)company.Select(U).ToArray());row.enemyPower=(double)C(T("CompanyPower"),"Force",(object)actors.Where(a=>a.Unit.Side==1).Select(a=>a.Unit).ToArray());
        int gold=(int)G(state,"Gold");var downed=new HashSet<Unit>();var watch=Stopwatch.StartNew();var slice=Stopwatch.StartNew();
        var traced=new HashSet<string>();
        if(nativeTurbo)
        {
            // Exercise the player-facing synchronous loop, without suppressing its save calls.
            S(mode,"turboMode",false);
            bool checkFractions = Environment.GetCommandLineArgs().Contains("-balanceFractionCheck");
            int previousRemainder = (int)G(actors[0].Unit, "DamageRemainderMillionths");
            if (checkFractions)
            {
                S(actors[0].Unit, "DamageRemainderMillionths", 0);
                if ((int)C(actors[0].Unit, "ResolveFractionalHit", 2.5) != 2 ||
                    (int)G(actors[0].Unit, "DamageRemainderMillionths") != 500000)
                    throw new Exception("First fractional hit did not carry half a point.");
                C(session, "Capture");
                var savedBattle = Clone(C(T("CompanySnapshot"), "Take", state));
                var savedActors = L(G(G(savedBattle, "Battle"), "Tactical"), "units");
                var savedUnit = ((Actor_Unit)savedActors[0]).Unit;
                if ((int)G(savedUnit, "DamageRemainderMillionths") != 500000 ||
                    (int)C(savedUnit, "ResolveFractionalHit", 2.5) != 3)
                    throw new Exception("Fractional damage was not preserved across the battle save round trip.");
                S(actors[0].Unit, "DamageRemainderMillionths", previousRemainder);
            }
            string saves=(string)G(view,"SaveDirectory");
            int before=Directory.GetFiles(saves,"*.company").Length;
            C(mode,"SaveCompanyTurn");
            // Company saves are asynchronous; wait here in the audit, never in the gameplay path.
            while ((bool)G(T("CompanySaveWorker"), "Busy")) yield return null;
            row.normalTurnSaved=Directory.GetFiles(saves,"*.company").Length==before+1;
            if(!row.normalTurnSaved)throw new Exception("Normal battle turn did not autosave.");
            string normalPath=Directory.GetFiles(saves,"*.company").OrderByDescending(p=>p,StringComparer.Ordinal).First();
            var loaded=C(T("CompanyCampaignSave"),"LoadForResume",normalPath);
            row.normalSaveValid=(bool)G(loaded,"InBattle") && (int)G(G(G(loaded,"Battle"),"Tactical"),"currentTurn")== (int)G(mode,"currentTurn");
            if(!row.normalSaveValid)throw new Exception("Normal autosave was not a valid resumable battle.");
            var existing=new HashSet<string>(Directory.GetFiles(saves,"*.company"));
            watch.Restart();C(mode,"TurboMode");
            var writes=Directory.GetFiles(saves,"*.company").Where(p=>!existing.Contains(p)).ToArray();
            row.autoResolveSaveFiles=writes.Length;row.autoResolveSaveBytes=writes.Sum(p=>new FileInfo(p).Length);
            row.finalRandomState=(int[])C(State.Rand,"Capture");
            if(!(bool)G(mode,"battleFinished"))throw new Exception("Native auto-resolve did not complete.");
        }
        var capturedCompany = new HashSet<Actor_Unit>();
        while(!nativeTurbo && !(bool)G(mode,"battleFinished"))
        {
            if (++row.steps % 5000 == 0 && Environment.GetCommandLineArgs().Contains("-balanceProgress"))
                File.AppendAllText(Path.Combine(row.folder, "progress.txt"), "steps=" + row.steps + " turn=" + G(mode, "currentTurn") + " elapsed=" + watch.Elapsed.TotalSeconds.ToString("F1", CultureInfo.InvariantCulture) + " " + DecisionState(G(mode, "currentAI"), actors) + Environment.NewLine);
            if(row.steps>IntArgument("-balanceStepLimit", 30000) || watch.Elapsed.TotalSeconds>IntArgument("-balanceSeconds", 45))throw new TimeoutException("Native battle step/time cap; not classified as a loss or draw.");
            foreach(var a in actors)if((bool)G(a.Unit,"Downed"))downed.Add(a.Unit);
            var currentlyCaptured = new HashSet<Actor_Unit>(companyActors.Where(a => a.Unit.Health > 0 && !a.Surrendered && G(a, "SelfPrey") != null &&
                ((Actor_Unit)G(G(a, "SelfPrey"), "Predator"))?.Unit?.Side == 1));
            row.livingCompanyCaptures += currentlyCaptured.Count(a => !capturedCompany.Contains(a));
            capturedCompany = currentlyCaptured;
            if(enemyActors.Length>0)
            {
                int turn=(int)G(mode,"currentTurn");
                if(row.firstAllDownedOrSwallowedRound==0 && enemyActors.All(a=>!a.Fled && (a.Surrendered || G(a,"SelfPrey")!=null || a.Unit.IsDead)))
                    row.firstAllDownedOrSwallowedRound=turn;
                if(row.firstNoActiveEnemyRound==0 && enemyActors.All(a=>a.Fled || a.Surrendered || G(a,"SelfPrey")!=null || a.Unit.IsDead))
                    row.firstNoActiveEnemyRound=turn;
            }
            if(companyActors.Length>0 && row.firstCompanyDownedOrSwallowedRound==0 &&
                companyActors.All(a=>!a.Fled && (a.Surrendered || G(a,"SelfPrey")!=null || a.Unit.IsDead)))
                row.firstCompanyDownedOrSwallowedRound=(int)G(mode,"currentTurn");
            if(row.firstSideDownedOrSwallowedRound==0 &&
                (row.firstAllDownedOrSwallowedRound>0 || row.firstCompanyDownedOrSwallowedRound>0))
                row.firstSideDownedOrSwallowedRound=(int)G(mode,"currentTurn");
            var reactions=G(mode,"Opportunities");
            if(!(bool)G(reactions,"Busy") && (bool)C(mode,"VictoryCheck"))break;
            if((bool)G(mode,"waitingForDialog"))throw new Exception("Native combat requested an interactive dialog.");
            if((bool)C(reactions,"Advance",0f))
            {
                if((bool)G(mode,"DirtyPack"))C(mode,"UpdateAreaTraits");
                var currentAI = G(mode, "currentAI");
                bool traceDecision = Environment.GetCommandLineArgs().Contains("-balanceTrace") &&
                    (int)G(mode, "currentTurn") == 50 && (int)G(currentAI, "AISide") == 0;
                string beforeDecision = traceDecision ? DecisionState(currentAI, actors) : null;
                if (Environment.GetCommandLineArgs().Contains("-balanceTraceEach"))
                    File.WriteAllText(Path.Combine(row.folder, "last-decision.txt"), "turn=" + G(mode, "currentTurn") + " step=" + row.steps + " side=" + G(currentAI, "AISide") + " " + DecisionState(currentAI, actors));
                string cycleBefore = Environment.GetCommandLineArgs().Contains("-balanceTraceCycle") && row.steps >= 340 && row.steps < 380 ? DecisionState(currentAI, actors) : null;
                var carrierBefore = ((int)G(currentAI, "AISide") == 1 ? enemyActors : new Actor_Unit[0])
                    .Where(enemy => currentlyCaptured.Any(prey => G(prey, "SelfPrey") != null && ReferenceEquals(G(G(prey, "SelfPrey"), "Predator"), enemy)))
                    .Select(enemy => new { actor = enemy, x = enemy.Position.x, y = enemy.Position.y,
                        nearest = companyActors.Where(a => a.Targetable && !a.Fled && !a.Surrendered && !a.Unit.IsDead)
                            .Select(a => a.Position.GetNumberOfMovesDistance(enemy.Position)).DefaultIfEmpty(99).Min() }).ToArray();
                bool reactionWasBusy = (bool)G(reactions, "Busy");
                var priorPlan = Environment.GetCommandLineArgs().Contains("-balanceCarrierInvariant") ? G(currentAI, "path") : null;
                bool ran = (bool)C(currentAI, "RunAI");
                if (Environment.GetCommandLineArgs().Contains("-balanceCarrierInvariant"))
                {
                    var nextPlan = G(currentAI, "path");
                    if (nextPlan != null && !ReferenceEquals(priorPlan, nextPlan) && !(bool)G(nextPlan, "CarrierRetreat") && (bool)G(nextPlan, "AllowsAIRouteRisk"))
                    {
                        float risk = (float)G(nextPlan, "MaximumAIRouteRisk"); var moving = (Actor_Unit)G(nextPlan, "Actor");
                        if (risk > 0)
                        {
                            row.pursuitRiskyPlans++;
                            if (risk >= moving.Unit.Health * .25f) throw new Exception("AI planned a pursuit risking at least a quarter of its current HP.");
                        }
                    }
                }
                if (Environment.GetCommandLineArgs().Contains("-balanceCarrierInvariant") && !reactionWasBusy && (bool)G(reactions, "Busy"))
                {
                    var mover = (Actor_Unit)G(reactions, "Mover");
                    var planned = G(currentAI, "path");
                    if (mover != null && planned != null && (bool)G(planned, "CarrierRetreat"))
                    {
                        row.carrierThreatenedRetreats++;
                        if ((int)G(mover, "OpportunityAttacksSinceSwallow") > 0)
                            throw new Exception("A prey carrier initiated another threatened retreat after receiving a reaction.");
                    }
                }
                foreach (var carrier in carrierBefore.Where(c => c.actor.Position.x != c.x || c.actor.Position.y != c.y))
                {
                    int nearest = companyActors.Where(a => a.Targetable && !a.Fled && !a.Surrendered && !a.Unit.IsDead)
                        .Select(a => a.Position.GetNumberOfMovesDistance(carrier.actor.Position)).DefaultIfEmpty(99).Min();
                    if (nearest > carrier.nearest) row.carrierMovesAway++;
                    else if (nearest < carrier.nearest) row.carrierMovesCloser++;
                    else row.carrierMovesOther++;
                }
                if (cycleBefore != null)
                    File.AppendAllText(Path.Combine(row.folder, "cycle.txt"), "step=" + row.steps + " before=" + cycleBefore + " after=" + DecisionState(currentAI, actors) + " ran=" + ran + Environment.NewLine);
                if (traceDecision)
                    File.AppendAllLines(Path.Combine(row.folder, "decision-trace.txt"), new[]
                    { "Before " + beforeDecision, "After " + DecisionState(currentAI, actors) + " ran=" + ran });
                if(!ran)
                {
                    if(Environment.GetCommandLineArgs().Contains("-balanceTrace"))
                    {
                        int turn=(int)G(mode,"currentTurn");var ai=G(mode,"currentAI");
                        string key=turn+"/"+G(ai,"AISide");
                        if(new[]{20,25,50,199}.Contains(turn) && traced.Add(key))TraceCleanup(row,ai,actors,turn);
                    }
                    C(mode,"EndTurn");
                }
            }
            if(slice.ElapsedMilliseconds>40){slice.Restart();yield return null;}
        }
        row.seconds=watch.Elapsed.TotalSeconds;row.rounds=(int)G(mode,"currentTurn");row.final=actors.Select(Snapshot).ToList();
        row.downedCompany=downed.Count(u=>u.Side==0);row.downedEnemies=downed.Count(u=>u.Side==1);row.digestedCompany=actors.Count(a=>a.Unit.Side==0 && (bool)G(a.Unit,"Digested"));row.digestedEnemies=actors.Count(a=>a.Unit.Side==1 && (bool)G(a.Unit,"Digested"));
        row.fledCompany=actors.Count(a=>a.Unit.Side==0 && a.Fled);row.fledEnemies=actors.Count(a=>a.Unit.Side==1 && a.Fled);
        File.WriteAllBytes(Path.Combine(row.folder,"battle-log.bin"),SerializationUtility.SerializeValue(mode.Log,DataFormat.Binary));
        var events=L(mode.Log,"events").Cast<object>().ToArray();
        row.weaponHits=events.Count(e=>G(e,"Type").ToString()=="Hit");row.weaponMisses=events.Count(e=>G(e,"Type").ToString()=="Miss");row.spells=events.Count(e=>G(e,"Type").ToString()=="SpellHit");row.swallows=events.Count(e=>new[]{"Devour","Unbirth","CockVore","BreastVore"}.Contains(G(e,"Type").ToString()));row.escapes=events.Count(e=>G(e,"Type").ToString()=="Escape");row.opportunities=events.Count(e=>(bool)G(e,"Opportunity"));
        var incoming=events.Where(e=>(G(e,"Type").ToString()=="Hit" || G(e,"Type").ToString()=="SpellHit") && G(e,"Unit") is Unit && ((Unit)G(e,"Unit")).Side==1 && G(e,"Target") is Unit && ((Unit)G(e,"Target")).Side==0).ToArray();
        row.enemyDamageToCompany=incoming.Sum(e=>(int)G(e,"Damage"));row.mostDamageToOneMember=incoming.GroupBy(e=>G(e,"Target")).Select(g=>g.Sum(e=>(int)G(e,"Damage"))).DefaultIfEmpty(0).Max();
        var result=G(view,"returnedCampaign");if(result==null)throw new Exception("Native company settlement was not queued.");
        row.goldReward=(int)G(result,"Gold")-gold;row.ended=(bool)G(result,"Ended");row.permanentLosses=L(result,"Memorial").Count;
        row.paid=!scenario.road && L(result,"Contracts").Cast<object>().Any(c=>(string)G(c,"Id")== (string)G(G(state,"Battle"),"ContractId") && G(c,"Status").ToString()=="Completed");
        row.leaderDigested=(bool)G(U(L(result,"Characters").Cast<object>().Single(c=>Id(c)==(string)G(result,"LeaderId"))),"Digested");
        row.newInjuries=Math.Max(0,company.Sum(c=>L(U(c),"Injuries").Count)-initialInjuries);
        row.outcome=((string)G(G(result,"Battle"),"Summary")).StartsWith("Stalemate")?"stalemate":row.ended?"company-ended":row.paid?"contract-completed":scenario.road && row.fledEnemies+row.digestedEnemies==row.enemyCount?"road-cleared":"retreated-or-target-remains";
        if(nativeTurbo && !row.ended)
        {
            // Return the detached result to the campaign view before acknowledging it.
            // Result acknowledgement is not an autosave boundary; campaign day/player-turn starts are.
            C(view,"Update");
        }
        if (G(G(result,"Battle"),"Phase").ToString()=="Summary") C(T("CompanyBattleSession"),"Acknowledge",result);
        if(!row.ended && G(G(result,"Battle"),"Phase").ToString()=="Revival"){int cash=(int)G(result,"Gold");C(T("CompanyBattleSession"),"Revive",result);row.revivalCost=cash-(int)G(result,"Gold");}
        File.WriteAllBytes(Path.Combine(row.folder,"settled-company.bin"),Encode(result));
        if(!nativeTurbo && !calibration && !row.ended && !Environment.GetCommandLineArgs().Contains("-balanceNoRecovery"))
            foreach(string recovery in new[]{"camp","town","town-treated"})row.recovery.Add(Recover(result,recovery,seed));
        if (scenario.weaponStudy != null)
        {
            row.enemyPushCasts = (int)G(T("Spell"), "AuditEnemyPushCasts");
            row.enemyPushMoves = (int)G(T("Spell"), "AuditEnemyPushMoves");
            row.enemyCalledCasts = (int)G(T("Spell"), "AuditEnemyCalledCasts");
        }
        row.completed=true;
        Enrich(row);
    }
    static UnitRow Snapshot(Actor_Unit actor)
    {return SnapshotUnit(actor.Unit,actor.Fled);}
    static string TerrainState(Actor_Unit actor, Vec2i position)
    {
        var utilities = T("TacticalUtilities");
        var tiles = (Array)G(utilities, "tiles");
        var blocked = (bool[,])G(utilities, "blockedTiles");
        object tile = tiles.GetValue(position.x, position.y);
        return position.x + "," + position.y + " terrain=" + tile +
            " blocked=" + (blocked != null && blocked[position.x, position.y]) +
            " walkable=" + C(T("TacticalTileInfo"), "CanWalkInto", tile, actor);
    }
    static string DecisionState(object ai, Actor_Unit[] actors)
    {
        var path = G(ai, "path");
        string order = "none";
        if (path != null)
        {
            var action = (Action)G(path, "Action");
            var actor = (Actor_Unit)G(path, "Actor");
            string nodes = string.Join(" ", L(path, "Path").Cast<object>().Select(n =>
                G(n, "X") + "," + G(n, "Y")).ToArray());
            var first = L(path, "Path").Cast<object>().FirstOrDefault();
            string detail = first == null ? "" : " firstOpen=" + C(T("TacticalUtilities"), "OpenTile", (int)G(first, "X"), (int)G(first, "Y"), actor) +
                " cost=" + C(T("TacticalTileInfo"), "TileCost", new Vec2((int)G(first, "X"), (int)G(first, "Y"))) +
                " routeAllowed=" + C(T("OpportunityAttacks"), "RouteAllowed", actor, G(path, "Path"), G(path, "ChargeTarget"));
            order = actor.Unit.Name + "[" + nodes + "] action=" + (action == null ? "none" : action.Method.Name) + detail;
        }
        return "retreat=" + G(ai, "retreating") + " path=" + order + " found=" + G(ai, "foundPath") + " acted=" + G(ai, "didAction") + " | " +
            string.Join(" | ", actors.Where(a => a.Unit.Side == 0).Select(a =>
                a.Unit.Name + "@" + a.Position.x + "," + a.Position.y + " AP=" + a.Movement +
                " occupiedOpen=" + C(T("TacticalUtilities"), "OpenTile", a.Position.x, a.Position.y, a) +
                " overlapping=" + C(T("TacticalUtilities"), "TileContainsMoreThanOneUnit", a.Position.x, a.Position.y)).ToArray());
    }
    static void TraceCleanup(Battle row,object ai,Actor_Unit[] actors,int turn)
    {
        var lines=new List<string>{"Round "+turn+" side "+G(ai,"AISide")+" type="+ai.GetType().Name+
            " onlyDowned="+G(ai,"onlySurrenderedEnemies")+" lackPredators="+G(ai,"lackPredators")+
            " retreating="+G(ai,"retreating")+" foundPath="+G(ai,"foundPath")+" didAction="+G(ai,"didAction")};
        foreach(var a in actors)
        {
            var pred=G(a,"PredatorComponent");
            string prey=pred==null?"none":string.Join(",",((IEnumerable)C(ai,"GetListOfPotentialPrey",a,true,a.Position,3)).Cast<object>().Select(t=>((Actor_Unit)G(t,"actor")).Unit.Name).ToArray());
            lines.Add(a.Unit.Name+" side="+a.Unit.Side+" pos="+a.Position.x+","+a.Position.y+" HP="+a.Unit.Health+" downed="+G(a,"Surrendered")+" dead="+G(a.Unit,"IsDead")+" fled="+a.Fled+" targetable="+a.Targetable+" predator="+G(a.Unit,"Predator")+" bulk="+C(a,"Bulk",0)+" cap="+(pred==null?"none":C(pred,"TotalCapacity")+"/"+C(pred,"FreeCap"))+" prey="+prey);
            string statuses = string.Join(",", L(a.Unit, "StatusEffects").Cast<object>().Select(e =>
                G(e, "Type") + "(" + G(e, "Duration") + ")").ToArray());
            lines.Add("  AP=" + a.Movement + "/" + a.MaxMovement() + " canAct=" + C(T("OpportunityAttacks"), "CanAct", a) +
                " paralyzed=" + a.Paralyzed + " sinceParalysis=" + G(a, "TurnsSinceLastParalysis") +
                " skipped=" + G(a, "SkippedBySlacking") + " contained=" + (G(a, "SelfPrey") != null) +
                " flight=" + a.Unit.HasTrait(Traits.Flight) + " statuses=" + statuses);
        }
        File.AppendAllLines(Path.Combine(row.folder,"cleanup-trace.txt"),lines);
    }
    static UnitRow SnapshotUnit(Unit u,bool fled=false)
    {
        return new UnitRow{id=u.Name,race=u.Race.ToString(),side=u.Side,level=u.Level,hp=u.Health,maxHp=u.MaxHealth,
            healthyPower=(double)C(T("CompanyPower"), "Healthy", u), experience=u.Experience,
            injuries=L(u,"Injuries").Count,digested=(bool)G(u,"Digested"),fled=fled,
            stats=string.Join("/",new[]{Stat.Strength,Stat.Agility,Stat.Intelligence,Stat.Voracity}.Select(s=>u.GetStatBase(s).ToString()).ToArray()),
            weapons=string.Join("/",u.Items.OfType<Weapon>().Select(w=>w.Damage+":"+w.Range+":"+w.AccuracyModifier.ToString("R",CultureInfo.InvariantCulture)).ToArray()),
            gear=string.Join("/",u.Items.Where(i=>i!=null).Select(i=>(string)G(i,"CompanyDefinitionId")).ToArray())};
    }
    static void WriteSpellBreakdown(Battle row)
    {
        string root = Path.GetFullPath(report.directory) + Path.DirectorySeparatorChar;
        if (!Path.GetFullPath(row.folder).StartsWith(root, StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Case data escaped its synthetic run directory.");
        var log = SerializationUtility.DeserializeValue<TacticalMessageLog>(File.ReadAllBytes(Path.Combine(row.folder, "battle-log.bin")), DataFormat.Binary);
        var counts = new Dictionary<string, int>();
        foreach (object entry in L(log, "events"))
        {
            var field = entry.GetType().GetField("SpellType", Flags);
            if (field == null)
            {
                string message = G(entry, "Message") as string;
                if (message != null && message.Contains("has summoned the"))
                { string summonKey = "summon-message " + message; int total; counts.TryGetValue(summonKey, out total); counts[summonKey] = total + 1; }
                continue;
            }
            var unit = G(entry, "Unit") as Unit;
            string key = "side=" + (unit == null ? "?" : unit.Side.ToString()) + " " + field.GetValue(entry) + " " + G(entry, "Type");
            int current; counts.TryGetValue(key, out current); counts[key] = current + 1;
        }
        File.WriteAllLines(Path.Combine(row.folder, "spell-breakdown.txt"), counts.OrderBy(pair => pair.Key).Select(pair => pair.Key + "=" + pair.Value).ToArray());
    }

    static void Enrich(Battle row)
    {
        string root=Path.GetFullPath(report.directory)+Path.DirectorySeparatorChar;
        if(!Path.GetFullPath(row.folder).StartsWith(root,StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("Case data escaped its synthetic run directory.");
        var initial=C(T("CompanyCampaignSave"),"Decode",File.ReadAllBytes(Path.Combine(row.folder,"initial-company.bin")));
        var names=new HashSet<string>(Members(initial).Select(c=>U(c).Name));
        foreach(var snapshot in row.initial.Concat(row.final))snapshot.side=names.Contains(snapshot.id)?0:1;
        var log=SerializationUtility.DeserializeValue<TacticalMessageLog>(File.ReadAllBytes(Path.Combine(row.folder,"battle-log.bin")),DataFormat.Binary);
        int round=1,last=1;var types=new HashSet<string>{"Hit","Miss","SpellHit","SpellMiss","Devour","Unbirth","CockVore","Escape"};
        foreach(var e in L(log,"events"))
        {
            string type=G(e,"Type").ToString();
            if(type=="NewTurn")
            {var match=System.Text.RegularExpressions.Regex.Match((string)G(e,"Message"),@"^Turn (\d+) -");if(match.Success)round=int.Parse(match.Groups[1].Value,CultureInfo.InvariantCulture);}
            if(types.Contains(type))last=round;
        }
        row.lastActionRound=last;row.roundsAfterLastAction=Math.Max(0,row.rounds-last);
        var state=C(T("CompanyCampaignSave"),"Decode",File.ReadAllBytes(Path.Combine(row.folder,"settled-company.bin")));
        row.settled=Members(state).Select(c=>SnapshotUnit(U(c))).ToList();
    }
    static int OldCount(object state) {return Members(state).Sum(c=>L(U(c),"Injuries").Cast<object>().Count(i=>G(i,"Grade").ToString()=="Old"));}
    static void RecoveryFixtures()
    {
        for(int mode=0;mode<3;mode++)if(Math.Abs((double)C(T("CompanyDailyRecovery"),"Rate",mode!=0,mode==2)-new[]{.10,.20,.30}[mode])>.000001)throw new Exception("HP recovery rates must be 10/20/30 percent.");
        var source=Fresh(951,new[]{0,1,2},1,1,false);C(view,"Install",source);
        string[] grades={"Bruised","Battered","Mangled"};int[] oldDays={3,5,8},newDays={5,14,28};double[] health={.70,.45,.20};
        for(int grade=0;grade<3;grade++)for(int mode=0;mode<3;mode++)foreach(bool old in new[]{true,false})foreach(bool treated in new[]{false,true})
        {
            if(old && treated)continue;
            var state=Clone(source);var u=U(Members(state)[1]);S(u,"BattleActive",false);S(u,"PermanentInjuryImmune",true);
            u.Health=Math.Max(1,(int)(u.MaxHealth*health[grade]));
            C(T("CompanyInjuries"),"Add",u,Enum.Parse(T("CompanyBodyPart"),"Arm"),Enum.Parse(T("CompanyInjuryGrade"),grades[grade]));
            var injury=L(u,"Injuries")[0];S(injury,"DaysRemaining",old?oldDays[grade]:newDays[grade]);S(injury,"RecoveryRoll",.9);
            if(treated)C(T("CompanyInjuries"),"TreatInjuries",u);
            var sample=new RecoverySample{rules=old?"previous-counterfactual":"current",grade=grades[grade],mode=new[]{"ordinary","field-rest","town-rest"}[mode],treated=treated};
            double rate=old?new[]{.03,.10,.15}[mode]:(double)C(T("CompanyDailyRecovery"),"Rate",mode!=0,mode==2);
            for(int day=1;day<=60;day++)
            {
                C(T("CompanyDailyRecovery"),"Recover",u,rate,old?mode+1:1);
                if(sample.hpDays==0 && u.Health>=(int)G(u,"HealingCeiling"))sample.hpDays=day;
                if(sample.injuryDays==0 && !L(u,"Injuries").Cast<object>().Any(i=>(bool)C(T("CompanyInjuries"),"Temporary",i)))sample.injuryDays=day;
                if(sample.hpDays>0 && sample.injuryDays>0){sample.readyDays=day;break;}
            }
            if(sample.readyDays==0 || (!old && (sample.hpDays>sample.injuryDays || (!treated && sample.hpDays==sample.injuryDays) || sample.injuryDays!=newDays[grade]-(treated?2:0))))throw new Exception("Recovery timeline did not separate general HP from specific injury: "+grades[grade]+"/"+mode);
            report.recoverySamples.Add(sample);
        }
        var wages=Clone(source);S(wages,"Gold",10000);var merc=Members(wages)[1];var unit=U(merc);S(unit,"BattleActive",false);S(unit,"PermanentInjuryImmune",true);
        C(T("CompanyInjuries"),"Add",unit,Enum.Parse(T("CompanyBodyPart"),"Arm"),Enum.Parse(T("CompanyInjuryGrade"),"Mangled"));
        S(L(unit,"Injuries")[0],"RecoveryRoll",.9);unit.Health=unit.MaxHealth/5;
        int bill=Members(wages).Sum(c=>(int)C(T("CompanyEconomy"),"Wage",wages,c));
        for(int day=1;day<=7;day++)Day(wages,true);
        if(unit.Health!=unit.MaxHealth || (int)G(L(unit,"Injuries")[0],"DaysRemaining")!=21 || (int)G(wages,"Gold")!=10000-bill)throw new Exception("Injured full-HP mercenary recovery/wage week failed.");
        S(unit,"PermanentInjuryImmune",false); // End the controlled fixture's immunity before checking canonical campaign serialization.
        var restored=Clone(wages);C(T("CompanyCampaignSave"),"RequireHealthPreserved",wages,restored);
        report.assumptions.Add("Controlled Arm injuries at70/45/20% HP, no additional random complications, stored recovery roll0.9; prior timings are rate/progress/duration counterfactuals under the current mechanics. Current treated injuries shorten by two days. Native seven-day clock verified full HP with21 Mangled days remaining, wages still charged, and serialized injury/HP preservation.");
    }
    static bool Ready(object state) {return Members(state).All(c=>U(c).Health>=(int)G(U(c),"HealingCeiling") && !L(U(c),"Injuries").Cast<object>().Any(i=>(bool)C(T("CompanyInjuries"),"Temporary",i)));}
    static Recovery Recover(object source,string mode,int seed)
    {
        var state=Clone(source);State.Rand=new Rand(seed+44000);int before=OldCount(state),members=Members(state).Length,cash=(int)G(state,"Gold");
        int position=mode=="camp"?Enumerable.Range(0,((int[])G(state,"Terrain")).Length).First(tile=>!L(state,"Towns").Cast<object>().Any(t=>(int)G(t,"Tile")==tile)):(int)G(L(state,"Towns")[0],"Tile");S(state,"Position",position);
        var result=new Recovery{mode=mode};
        if(mode=="town-treated")foreach(var c in Members(state).Where(c=>(bool)C(T("CompanyInjuries"),"CanTreat",U(c))))
        {int gold=(int)G(state,"Gold");if(gold<(int)G(T("CompanyInjuries"),"TreatmentCost"))continue;C(T("CompanyInjuries"),"Treat",state,Id(c));result.treatment+=gold-(int)G(state,"Gold");}
        while(!Ready(state) && result.days<30){PayAffordable(state);Day(state,true);PayAffordable(state);result.days++;}
        result.ready=Ready(state);result.wagesPaid=cash-(int)G(state,"Gold")-result.treatment;result.debt=Members(state).Sum(c=>(int)G(c,"Debt"));result.departures=members-Members(state).Length;result.newOldInjuries=OldCount(state)-before;
        return result;
    }
    static int Day(object state,bool resting)
    {
        int notices=0;C(G(view,"clock"),"EndDay",state,resting);
        for(int guard=0;(bool)G(state,"UpdatingDay") && guard<12;guard++)
        {
            if(!string.IsNullOrEmpty((string)G(state,"PendingDecision"))){notices++;S(state,"PendingDecision",null);S(state,"PendingDecisionKind",null);S(state,"PendingCharacterIds",new string[0]);S(state,"DeferredWageDecision",null);}
            C(G(view,"clock"),"Resume",state);
        }
        if((bool)G(state,"UpdatingDay"))throw new Exception("Daily decision loop failed to settle.");return notices;
    }
    static void EconomyRuns()
    {
        foreach(int seed in new[]{101,202,303})foreach(int cadence in new[]{4,7,10,0})foreach(bool repay in new[]{false,true})
        {
            var state=Fresh(seed,new[]{0,1,2},1,1,false);int wages=0,rewards=0,notices=0;State.Rand=new Rand(seed+55000);
            for(int day=1;day<=28;day++)
            {
                // Explicit perfect-success income counterfactual, not fabricated battle victories.
                if(cadence>0 && day%cadence==0){int reward=(int)C(T("CompanyContracts"),"Reward",1,0);S(state,"Gold",(int)G(state,"Gold")+reward);rewards+=reward;}
                int cash=(int)G(state,"Gold");if(repay)PayAffordable(state);notices+=Day(state,false);if(repay)PayAffordable(state);wages+=cash-(int)G(state,"Gold");
            }
            report.economy.Add(new Economy{scenario="starter-income-cadence",debtPolicy=repay?"pay-affordable-full-debts-in-roster-order":"ignore-debt",seed=seed,days=28,rewardEveryDays=cadence,rewardRating=1,goldEarned=rewards,wagesPaid=wages,finalGold=(int)G(state,"Gold"),debt=L(state,"Characters").Cast<object>().Sum(c=>(int)G(c,"Debt")),departures=3-Members(state).Length,notices=notices});
        }
    }
    static void PayAffordable(object state)
    {
        foreach(var c in Members(state).Where(c=>(int)G(c,"Debt")>0))
            if((int)G(state,"Gold")>=(int)G(c,"Debt"))C(T("CompanyEconomy"),"Pay",state,c);
    }
    static object[] ReferenceEnemies(int seed, Scenario scenario)
    {
        string path = Path.Combine(report.enemyReference, seed + "-" + scenario.name, "initial-company.bin");
        var state = C(T("CompanyCampaignSave"), "Decode", File.ReadAllBytes(path));
        string id = (string)G(G(state, "Battle"), "ContractId");
        var contract = L(state, "Contracts").Cast<object>().Single(c => Id(c) == id);
        var ids = ((IEnumerable)G(contract, "EnemyIds")).Cast<string>();
        return ids.Select(enemyId => L(state, "Characters").Cast<object>().Single(c => Id(c) == enemyId)).ToArray();
    }

    [Serializable] public sealed class NativeRollSample
    {
        public double accuracy, expectedGraze, expectedCritical;
        public int samples, hits, grazes, criticals;
    }

    [Serializable] public sealed class NativeRollReport
    {
        public List<NativeRollSample> samples = new List<NativeRollSample>();
    }

    static void VerifyNativeHitRolls(Actor_Unit attacker, Actor_Unit target)
    {
        var results = new NativeRollReport();
        var random = State.Rand;
        var targetBoosts = G(target.Unit, "TraitBoosts");
        var attackerBoosts = G(attacker.Unit, "TraitBoosts");
        float flat = (float)G(targetBoosts, "FlatHitReduction");
        try
        {
            State.Rand = new Rand(38001);
            foreach (float wanted in new[] { .50f, .5101f, .625f, .95f })
            {
                S(targetBoosts, "FlatHitReduction", 1f);
                float raw = target.GetAttackChance(attacker, false);
                S(targetBoosts, "FlatHitReduction", wanted / raw);
                float accuracy = target.GetAttackChance(attacker, false);
                float critical = attacker.CritCheck(attacker, target);
                critical += (float)G(G(attackerBoosts, "Outgoing"), "CritRateShift") -
                    (float)G(G(targetBoosts, "Incoming"), "CritRateShift");
                critical *= (float)C(T("TagConditionChecker"), "ApplyTagEffect", attacker.Unit, target.Unit,
                    Enum.Parse(T("UnitTagModifierEffect"), "CritRateShift"));
                critical += (float)C(T("TieredTraits"), "Amount", attacker.Unit, Enum.Parse(T("TierEffect"), "CriticalChance")) -
                    (float)C(T("CompanyInjuries"), "CriticalPenalty", attacker.Unit);
                var row = new NativeRollSample
                {
                    accuracy = accuracy,
                    expectedGraze = (1 - accuracy) * (attacker.Unit.HasTrait(Traits.KeenEye) ? 1 : accuracy * (2 - accuracy)),
                    expectedCritical = accuracy * Mathf.Clamp01(critical),
                    samples = 10000
                };
                for (int i = 0; i < row.samples; i++)
                {
                    object[] args = { target, false, 0f };
                    int outcome = (int)C(attacker, "ResolveWeaponHit", args);
                    if (outcome == 1 || outcome == 2) row.hits++;
                    if (outcome == 2) row.criticals++;
                    if (outcome == 3 || outcome == 4) row.grazes++;
                }
                VerifyFrequency(row.hits, row.samples, row.accuracy);
                VerifyFrequency(row.grazes, row.samples, row.expectedGraze);
                VerifyFrequency(row.criticals, row.samples, row.expectedCritical);
                results.samples.Add(row);
            }
            File.WriteAllText(Path.Combine(report.directory, "calibration-native-rolls.json"), JsonUtility.ToJson(results, true));
        }
        finally
        {
            S(targetBoosts, "FlatHitReduction", flat);
            State.Rand = random;
        }
    }

    static void VerifyFrequency(int observed, int samples, double probability)
    {
        double tolerance = .002 + 6 * Math.Sqrt(probability * (1 - probability) / samples);
        if (Math.Abs(observed / (double)samples - probability) > tolerance)
            throw new InvalidOperationException("Native hit/graze/critical frequencies disagree with the expected model.");
        report.calibrationChecks++;
    }

    static void ConfigureCalibrationVariant()
    {
        report.calibrationVariant = StringArgument("-balanceVariant") ?? "current";
        if (report.calibrationVariant == "current") return;
        if (report.calibrationVariant != "evasive")
            throw new ArgumentException("Unknown calibration variant.");
        // In-memory candidate only. Finish restores definitions, including failed runs.
        float[][] values =
        {
            new[] { .03f, .04f, .06f, .03f },
            new[] { .06f, .08f, .08f, .06f },
            new[] { .08f, .10f, .14f, .08f }
        };
        foreach (var definition in (IEnumerable)G(T("CompanyEquipment"), "Catalog"))
        {
            float evasion = (float)G(definition, "Evasion");
            int slot = Convert.ToInt32(G(definition, "Slot"));
            if (evasion <= 0 || slot < 0 || slot > 3) continue;
            oldArmorEvasion[definition] = evasion;
            int tier = (int)G(definition, "Tier");
            S(definition, "Evasion", values[tier - 1][slot]);
        }
        report.assumptions.Add("Historical candidate sets light armor to 16/28/40 percentage points by tier in memory on both sides. The report records active totals; the compiled current catalog depends on source version. Finish restores the original definitions.");
    }

    static IEnumerable<Scenario> CalibrationScenarios()
    {
        var contexts = new List<Scenario>
        {
            new Scenario { name = "starter", level = 1, leaderLevel = 1, rating = 1 },
            new Scenario { name = "mixed", level = 5, leaderLevel = 5, rating = 4 },
            new Scenario { name = "elite", level = 10, leaderLevel = 10, rating = 8 },
            new Scenario { name = "five", level = 5, leaderLevel = 5, rating = 8, roles = new[] { 0, 1, 2, 0, 1 } },
            new Scenario { name = "melee", level = 5, leaderLevel = 5, rating = 4, roles = new[] { 0, 0, 0 } },
            new Scenario { name = "ranged", level = 5, leaderLevel = 5, rating = 4, roles = new[] { 1, 1, 1 } },
            new Scenario { name = "magic", level = 5, leaderLevel = 5, rating = 4, roles = new[] { 2, 2, 2 } },
            new Scenario { name = "wounded", level = 5, leaderLevel = 5, rating = 4, hp = .45f, injury = true },
            new Scenario { name = "leader", level = 1, leaderLevel = 8, rating = 4 }
        };
        if (Environment.GetCommandLineArgs().Contains("-balanceExtended"))
        {
            contexts.Add(new Scenario { name = "hard", level = 5, leaderLevel = 5, rating = 8 });
            contexts.Add(new Scenario { name = "highhit", level = 5, leaderLevel = 5, rating = 4, enemyDamageBonus = 12 });
            contexts.Add(new Scenario { name = "accurate", level = 5, leaderLevel = 5, rating = 4, enemyAccuracyBonus = .75f });
            report.assumptions.Add("Extended stress fixtures explicitly add 12 base enemy weapon damage or 0.75 enemy weapon accuracy rating, or face rating8 with three level5 members. These are diagnostic counterfactuals; their recorded enemy power differs from nominal rating where gear was modified.");
        }
        foreach (var context in contexts)
        {
            int tier = context.level >= 10 ? 3 : context.level >= 5 ? 2 : 1;
            for (int branch = 0; branch < 3; branch++)
                yield return new Scenario
                {
                    name = context.name + new[] { "-none", "-heavy", "-light" }[branch],
                    level = context.level,
                    leaderLevel = context.leaderLevel,
                    rating = context.rating,
                    roles = context.roles,
                    hp = context.hp,
                    injury = context.injury,
                    gear = branch == 0 ? 0 : tier,
                    armorOnly = true,
                    light = branch == 2,
                    enemyDamageBonus = context.enemyDamageBonus,
                    enemyAccuracyBonus = context.enemyAccuracyBonus
                };
        }
        // Single-piece alternatives at the same level, with all other armor slots empty.
        foreach (bool light in new[] { false, true })
            yield return new Scenario
            {
                name = "torso-" + (light ? "light" : "heavy"),
                level = 5, leaderLevel = 5, rating = 4,
                gear = 2, armorOnly = true, armorSlot = 1, light = light
            };
    }

    static void CalibrationArmor(object state, object member, Scenario scenario)
    {
        for (int slot = 0; slot < 4; slot++)
            C(T("CompanyEquipment"), "Equip", state, member, null, slot);
        if (scenario.gear == 0) return;
        string[] keys = { "helmet", "torso", "legs", "arms" };
        for (int slot = 0; slot < 4; slot++)
        {
            if (scenario.armorSlot >= 0 && slot != scenario.armorSlot) continue;
            string id;
            if (scenario.gear > 1)
                id = "armor." + keys[slot] + (scenario.light ? ".light." : ".heavy.") + scenario.gear;
            else if (scenario.light)
                id = slot == 2 ? "armor.legs" : "armor." + keys[slot] + ".light.1";
            else
                id = slot == 2 ? "armor.legs.heavy.1" : "armor." + keys[slot];
            EquipBuy(state, member, id, slot);
        }
    }

    [Serializable] public sealed class MitigationSample
    {
        public int incomingDamage, armor, barrier, temporaryHP;
        public double expectedPoolLoss, expectedLastingLoss;
    }

    [Serializable] public sealed class OutcomeSample
    {
        public double accuracy, criticalChance, miss, normal, critical, graze, damageMultiplier;
        public bool keenEye;
    }

    [Serializable] public sealed class CalibrationCalculation
    {
        public int productionChecks;
        public float grazeMultiplier, criticalMultiplier;
        public List<MitigationSample> mitigation = new List<MitigationSample>();
        public List<OutcomeSample> outcomes = new List<OutcomeSample>();
        public List<string> assumptions = new List<string>();
    }

    static void CalibrationMath()
    {
        var calculation = new CalibrationCalculation
        {
            grazeMultiplier = (float)G(T("Config"), "GrazeDamageMod"),
            criticalMultiplier = (float)G(T("Config"), "CritDamageMod")
        };
        calculation.assumptions.Add("Incoming damage is after outgoing/incoming modifiers, elemental resistance and mana-barrier reduction. Armor deflects uniformly from zero through AC, with minimum one before barrier/temporary HP.");
        calculation.assumptions.Add("Outcome multipliers are before integer rounding, flat damage additions and armor. Native battle fixtures handle those effects, statuses, vore and positioning. Crit rolls apply only to initial hits; grazes never become critical hits.");
        foreach (int damage in new[] { 1, 2, 4, 8, 12, 20, 40 })
        foreach (int armor in new[] { 0, 1, 2, 3, 5, 10, 15 })
        foreach (int barrier in new[] { 0, 5 })
        foreach (int temporaryHP in new[] { 0, 5 })
        {
            double poolLoss = 0, lastingLoss = 0;
            for (int roll = 0; roll <= armor; roll++)
            {
                int hit = Math.Max(1, damage - roll);
                poolLoss += Math.Max(0, hit - barrier) / (armor + 1.0);
                lastingLoss += Math.Max(0, hit - barrier - temporaryHP) / (armor + 1.0);
            }
            double productionPool = (double)C(T("CompanyEquipment"), "ExpectedAfterArmor", damage, armor, barrier);
            double productionLasting = (double)C(T("CompanyEquipment"), "ExpectedAfterArmor", damage, armor, barrier + temporaryHP);
            if (Math.Abs(poolLoss - productionPool) > .000001 || Math.Abs(lastingLoss - productionLasting) > .000001)
                throw new InvalidOperationException("Enumerated armor outcomes disagree with production arithmetic.");
            calculation.productionChecks += 2;
            calculation.mitigation.Add(new MitigationSample
            {
                incomingDamage = damage, armor = armor, barrier = barrier, temporaryHP = temporaryHP,
                expectedPoolLoss = poolLoss, expectedLastingLoss = lastingLoss
            });
        }
        foreach (double accuracy in new[] { .25, .50, .51, .625, .75, .95, 1.0 })
        foreach (double criticalChance in new[] { .075, .15, .30 })
        foreach (bool keenEye in new[] { false, true })
        {
            double standardGraze = (1 - accuracy) * (keenEye ? 1 : accuracy);
            double lightGraze = keenEye ? 0 : (1 - accuracy) * (1 - accuracy) * accuracy;
            double graze = standardGraze + lightGraze;
            var outcome = new OutcomeSample
            {
                accuracy = accuracy, criticalChance = criticalChance, keenEye = keenEye,
                critical = accuracy * criticalChance,
                normal = accuracy * (1 - criticalChance), graze = graze,
                miss = 1 - accuracy - graze
            };
            outcome.damageMultiplier = outcome.normal + outcome.critical * calculation.criticalMultiplier + (standardGraze + .5 * lightGraze) * calculation.grazeMultiplier;
            if (Math.Abs(outcome.normal + outcome.critical + outcome.graze + outcome.miss - 1) > .000001)
                throw new InvalidOperationException("Attack outcome probabilities do not sum to one.");
            double production = (double)C(T("CompanyPower"), "WeaponOutcomeFactor", accuracy, criticalChance,
                (double)calculation.criticalMultiplier, (double)calculation.grazeMultiplier, keenEye);
            if (Math.Abs(production - outcome.damageMultiplier) > .000001)
                throw new InvalidOperationException("Healthy power disagrees with the exact weapon outcome probabilities.");
            calculation.productionChecks++;
            calculation.outcomes.Add(outcome);
        }
        report.calibrationMath = Path.Combine(report.directory, "calibration-math.json");
        report.calibrationChecks = calculation.productionChecks;
        File.WriteAllText(report.calibrationMath, JsonUtility.ToJson(calculation, true));
    }

    static void CleanupBattle()
    {
        var session=G(gm,"CompanyBattle");
        if(gm.CurrentScene==gm.TacticalMode)C(gm,"ReturnFromCompanyBattle");
        if(session!=null)C(session,"RestoreServices");
        S(view,"returnedCampaign",null);S(view,"returningSession",null);gm.StatScreen.gameObject.SetActive(false);
    }
}
