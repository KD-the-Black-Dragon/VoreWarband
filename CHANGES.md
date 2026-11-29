# Vore Warband change summary


This is a concise index of substantive implemented work, not a design or test diary. Plans, design discussions, test output, acceptance and closure notes belong elsewhere and are not repeated here. Dated notices in modified source files provide the exact source-level modification record. Exact paths are named below for important non-commentable project data and assets. GNU GPL version 3 is included in `License.txt`; this summary alone is not a compliance claim.

## 2026-11-28 — Combat pacing

- Add high-VOR research battles in `Assets/Resources/ResearchBattles/round4-1.bytes`, `Assets/Resources/ResearchBattles/round4-2.bytes`, and `Assets/Resources/ResearchBattles/round4-3.bytes` and their `.meta` companions.
- Extend the developer battle audit to create high-VOR research opponents and measure captures and carrier movement.
- Coordinate opening movement and prey-carrier protection, prioritize rescuing swallowed allies, and keep allied deployment positions close by walkable routes.
- Keep non-boss enemy levels within three and tune digestion against prey health with an escalating rate after the grace period.
- Refresh the test battles with `Assets/Resources/ResearchBattles/round3-1.bytes`, `Assets/Resources/ResearchBattles/round3-2.bytes`, and `Assets/Resources/ResearchBattles/round3-3.bytes` and their `.meta` companions.
- Shift campaign XP from shared contract rewards toward swallowing and completing digestion, with reduced rewards for prey swallowed at zero HP.
- Limit Opossum to half health or below, focus AI pounces on ranged and magic targets, increase early-vore odds and higher-level digestion damage, and moderate absorption healing growth.
- Add refreshed isolated research fixtures `Assets/Resources/ResearchBattles/round2-1.bytes`, `Assets/Resources/ResearchBattles/round2-2.bytes`, and `Assets/Resources/ResearchBattles/round2-3.bytes` and their `.meta` companions.
- Prevent ranged attacks while engaged, strengthen critical hits and vore attempts against healthier prey, offer leveled animal candidates, and make Ice Blast terrain temporary and traversable.
- Smooth weapon and health progression, improve direct bolt scaling, and add two grades of graze at all accuracy levels.
- Add updated battle fixtures in `Assets/Resources/ResearchBattles/pacing1.bytes`, `Assets/Resources/ResearchBattles/pacing2.bytes`, and `Assets/Resources/ResearchBattles/pacing3.bytes` and their `.meta` companions.

## 2026-11-28 — Research battles

- Extend the editor audit with weapon-pacing previews for the isolated battle fixtures.
- Add isolated, reproducible campaign-battle setups accessible from the main menu, without writing campaign saves or high scores.
- Add synthetic fixtures `Assets/Resources/ResearchBattles/setup1.bytes`, `Assets/Resources/ResearchBattles/setup2.bytes`, `Assets/Resources/ResearchBattles/setup3.bytes` and their `.meta` companions, plus `Assets/Resources/ResearchBattles.meta` and `Assets/Scripts/Subwindows/ResearchBattleMenu.cs.meta`.

## 2026-11-28 — Trait names

- Display trait names with readable word spacing while retaining their saved identifiers and hover descriptions.

## 2026-11-28 — Official balance balance-20261128-2bbbf3a79b2a4a8a88794dec38e23320 and animal curation

- Updated the shipped animal balance in `Assets/Resources/WarbandBalance/Profiles/balance-20261128-2bbbf3a79b2a4a8a88794dec38e23320.json`, its `.meta` companion, `Assets/Resources/WarbandBalance/active.txt`, and `Assets/Resources/WarbandBalance/NOTICE.txt`.
- Improve enemy force generation with on-demand level and equipment variants and substitutions between animals and sapients.
- Curate Spring, Rock and Coral Slugs, Feral Wolves and Mantises, including species-specific natural attacks and Rock Slug opportunity restrictions; allow all enabled animals to be summoned.

## 2026-11-27 — Opening and combat progression

- Extend the editor-only balance audit to compare protection allowances, restored synthetic squads, independently varied enemy force budgets, and experimental adaptive difficulty.

- Shorten and rebalance the introductory contract selection and bring contract locations closer to town.
- Improve natural voracity growth and generate enemy level-up choices using the company progression rules.
- Show available level-ups on the map and avoid rewarding unnecessary melee repositioning.

## 2026-11-25 — Campaign playtest fixes

- Keep friendly regurgitation as a fixed rule, add a digestion grace turn, and retain fractional absorption healing.
- Add Content Settings access to Options and show injury and status details consistently.
- Continue confirmed map journeys across days and refresh town contracts individually each week, with a smoother early difficulty progression.

## 2026-11-23 — Scale minimum contract difficulty

- Raise the minimum difficulty of newly offered contracts gradually as campaign time advances.
- Accelerate calendar difficulty smoothly after day 100, including its existing effect on road encounters.

## 2026-11-23 — Limit summoning

- Limit each side to two successful summon casts per battle and increase summon mana cost to 32.
- Extend the editor-only combat audit with varied squad comparisons, naturally generated contract fixtures and late-ramp checks.

## 2026-11-22 — Expand combat balance checks

- Calculate mercenary wages from experience-earned levels, even before a level-up choice.

- Extended synthetic progression, mage-loadout, per-unit power and Vindication checks to cover equipment and armor.

## 2026-11-21 — Correct tactical route planning

- Prevent tactical AI from repeatedly selecting movement routes it cannot afford.
- Apply weapon armor and fractional damage handling to Vindication strikes.
- Extend editor-only combat balance trials to compare candidate accuracy, damage, mana and AI spell estimates.

## 2026-11-20 — Maintain balance research tooling

- Updated the synthetic battle audit for current generation, staged audio loading, combat pacing, map measurements, stat comparisons, and isolated squad and accuracy experiments.
- Began combat balance changes with intelligence-based critical chance, two randomized level-up choices, fractional mana regeneration, centered starting stat rolls, and reduced strength-based health growth.
- Added inborn combat specializations, revised weapon and magic damage scaling and mana capacity, and updated the company power estimate.
- Preserve fractional weapon and direct-spell damage between hits, including across battle saves, while displaying whole damage values.
- Reduced automatically scaled battlefield sizes, tightened deployment, and limited bows, Spitter Slug attacks and spell targeting ranges.
- Gave new mage recruits an innate spell and a Shield or Valor book, with the innate spell included in the recruitment quote.

## 2026-11-13 — Refine company management

- Added species-name tokens for in-battle vore narrative roles.
- Labeled the character Background view consistently and hid its button for the company leader while retaining it for recruits and other company members.
- Added persistent generated recruit backgrounds with editable `Assets/StreamingAssets/Narrative/BackgroundTemplates.json` and `Assets/StreamingAssets/Narrative/BackgroundWordLists.json` and metadata `Assets/StreamingAssets/Narrative/BackgroundTemplates.json.meta` and `Assets/StreamingAssets/Narrative/BackgroundWordLists.json.meta`; Unity metadata for the new generator is `Assets/Scripts/Core/CompanyBiography.cs.meta`.
- Unified member status and subpage navigation, added company member appearance and name customization, and refined roster spacing and paging.
- Separated the company ending overview from its memorial and simplified high-score ending labels.
- Kept save-browser controls stable when selecting a save and highlighted the selected entry.
- Positioned High Scores above Credits on the main menu.
- Kept valid in-battle narrative lines usable when other lines in the same category contain unknown placeholders.
- Added opt-in startup and sprite-load timing with isolated campaign data to investigate main-menu and Single Battle loading performance, eliminated redundant Single Battle initialization, and prepared Single Battle, campaign and empty save interfaces before the main menu appears.
- Load species sprite sheets on demand and prepare curated species artwork during startup, while preserving shared artwork and developer access to inactive species.
- Staged battle-audio loading after the first menu frame, with a loading message if a battle needs it early; added opt-in per-load profiling, stabilized the dialog layout, and enabled background audio data loading. The exact modified Unity metadata paths are recorded in `docs/implementation/startup-audio-imports-2026-11-13.txt`.

## 2026-11-12 — Improve company management and tactical spell selection

- Updated tactical AI to prioritize available summons and avoid stacking magic buffs on allies or magic debuffs on enemies.
- Redesigned company and recruitment information around visible traits, character status, injuries and a separate backstory view. Newly generated recruits receive compatible good and bad personal traits, with a 50% chance of a third good or bad trait.
- Prevented disabled Company and Town page buttons from briefly appearing enabled when created.
- Simplified repeated Company and Town text and refined the campaign status bar and map contract summary.
- Streamlined campaign messages and battle aftermath, hid enemy generation values, and moved tactical damage details to a tooltip.
- Standardized percentage notation in trait descriptions.
- Simplified approved trait descriptions, retired NightEye and StunningStrike, and removed cheat labels from size traits.
- Made Berserk activate at half HP and allowed automatic release of downed allies while preserving Greedy's exception.
- Added randomized campaign town names from `Assets/StreamingAssets/villageNames.txt` (Unity metadata: `Assets/StreamingAssets/villageNames.txt.meta`).
- Centered new-company setup, simplified leader-creation text, and added a main-menu confirmation to campaign screens.
- Vertically centered the company name, rest duration, leader name and nickname fields.
- Hid unavailable company actions and made the company leader immune to temporary injuries as well as permanent ones.
- Cleared tactical unit inspection at the start of each battle and when its unit is no longer available.

## 2026-10-30–2026-11-01 — Establish the mercenary-company conversion

- Replaced the playable strategic empire campaign with the company-campaign foundation, while retaining Single Battle. Retired strategic systems and legacy events, established curated species/content gates, and added campaign state, roster, recruitment, wages, towns, contracts, battle settlement, injuries and saves. Main source areas: `Assets/Scripts/Core/`, `Assets/Scripts/Entities/`, `Assets/Scripts/Modes/`, `Assets/Scripts/Subwindows/`.

## 2026-11-02–2026-11-03 — Unify player-facing screens

- Redesigned the main menu, campaign setup, Options, Content Settings, leader creation, Single Battle setup, campaign screens, tactical HUD, credits and Help around the shared blue-and-gold UI. Updated the project identity and supplied menu artwork. Main source areas: `Assets/Scripts/Modes/`, `Assets/Scripts/Subwindows/`, `Assets/Scripts/UI/`.

## 2026-11-03–2026-11-04 — Consolidate combat and character progression

- Replaced the active stat set with STR, AGI, INT and VOR; revised accuracy, damage, criticals, grazes, armor, opportunity attacks, tactical AI, traits and injuries. Added the developer battle lab. Main source areas: `Assets/Scripts/AI/`, `Assets/Scripts/Entities/Units/`, `Assets/Scripts/Modes/Tactical/`, `Assets/Scripts/Races/`, `Assets/Scripts/Subwindows/`.

## 2026-11-05–2026-11-06 — Expand campaign travel and protect responsiveness

- Revised region generation, town roads, travel planning and movement; added campaign events and spell progression. Moved turn-boundary saves and save browsing off blocking player actions. Added the official species-balance authoring workflow.

## 2026-11-07–2026-11-09 — Develop campaign progression and combat systems

- Added calendar and company progression, upkeep and wage rules, boss contracts, ending scores and High Scores. Refined enemy generation, tactical AI, spell tiers, weapon classes and armor progression. Added the developer weapon-art gallery and balance tools.

## 2026-11-10–2026-11-11 — Add battle aftermath and editable vore narratives

- Implemented post-battle event selection and trait outcomes, then added editable in-battle vore narrative catalogs with actor/target, pronoun and synonym tokens. Units now store explicit proper-name, generic-species or generic-archetype metadata for reliable `{display}` rendering.

## 2026-11-11 — Set Vore Warband application icon

- Set the Standalone player icon to the supplied high-resolution PNG and retained the supplied ICO. Affected paths: `ProjectSettings/ProjectSettings.asset`, `Assets/VoreWarbandIcon.png`, `Assets/VoreWarbandIcon.png.meta`, `Assets/VoreWarbandIcon.ico` and `Assets/VoreWarbandIcon.ico.meta`.

## 2026-11-11 — Add company-name selection

- New campaigns now receive a random name from the shared `armyNames.txt` list, with a dice reroll and editable text field. The curator-maintained `Assets/StreamingAssets/armyNames.txt` was not modified.

## Selected non-commentable project files

- Project identity and build destination: `ProjectSettings/ProjectSettings.asset`, `Assets/MultiBuild/MultiBuildSettings.asset`.
- Main-menu and credit content: `Assets/Resources/UI/VoreWarbandLogo.png`, `Assets/StreamingAssets/Credits.txt`.
- Curator-maintained name lists (policy noted 2026-11-11): files under `Assets/StreamingAssets/` may be added, removed, or revised at the curator's discretion. Individual `.txt` edits are intentionally not itemized here; `Assets/StreamingAssets/armyNames.txt` is the current shared campaign list.
- Official balance balance-20261106-f5c113757d3d4a77b53c1d0a51a1bf50 is the current species-balance revision (spec 40A); its profile history and index are `Assets/Resources/WarbandBalance/Profiles/legacy-pre40a.json`, `Assets/Resources/WarbandBalance/Profiles/balance-40a-initial.json`, `Assets/Resources/WarbandBalance/Profiles/balance-20261106-f5c113757d3d4a77b53c1d0a51a1bf50.json`, `Assets/Resources/WarbandBalance/active.txt` and `Assets/Resources/WarbandBalance/NOTICE.txt`.
- Editable battle-narrative data: `Assets/StreamingAssets/Narrative/InBattleVoreNarratives.json` and `Assets/StreamingAssets/Narrative/NarrativeSynonyms.json`. Narrative wording remains curator-maintained; individual wording edits are not duplicated here.
- Shared tactical art and serialized UI work include `Assets/Sprites/TacticalEffects/SharedDiamondProjectile.png`, `Assets/Sprites/TacticalEffects/SharedSlashFrames.png`, `Assets/Sprites/Units/SharedMaskParts.png` and `Assets/base.unity`.

## 2026-11-20 — Official balance balance-20261120-6442d216adec4f5fb63afa0dd058f528

- Updated favored starting-stat ranges. Data paths: `Assets/Resources/WarbandBalance/Profiles/balance-20261120-6442d216adec4f5fb63afa0dd058f528.json`, `Assets/Resources/WarbandBalance/Profiles/balance-20261120-6442d216adec4f5fb63afa0dd058f528.json.meta`, `Assets/Resources/WarbandBalance/active.txt`, and `Assets/Resources/WarbandBalance/NOTICE.txt`. Earlier profiles remain available.


## 2026-11-22 — Official balance balance-20261122-038febb7fd0444fa894874e657c14b3b

- Removed inherited Lizard and Gnoll species traits while retaining their combat specializations.
- Updated `Assets/Resources/WarbandBalance/Profiles/balance-20261122-038febb7fd0444fa894874e657c14b3b.json`, its `.meta` companion, `Assets/Resources/WarbandBalance/active.txt`, and `Assets/Resources/WarbandBalance/NOTICE.txt`.
