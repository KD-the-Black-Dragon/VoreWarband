# Difficulty review — 2026-11-27

## Purpose and method

Assess the current difficulty curve after the opening, voracity-growth and AI changes. These are editor-only, synthetic measurements; no player-facing balance or enemy-generation rule was changed.

For sensitivity, paired runs use either ordinary AI or a one-time shield equal to 15% of each company combatant's maximum HP, rounded up. The shield is installed after the opponent is generated and is not part of the company power used for offer generation. It absorbs ordinary damage but is not a player retreat, does not directly prevent swallowing, may alter AI decisions and can change later random draws. It is an arbitrary diagnostic allowance, not a calibrated model of the player's tactics. Every paired isolated setup was checked for matching team species, levels, stats, equipment and contract rating; this does not mean action sequences remain identical. Four seeds in each group are a small correlated sample, and some seeded unit distributions coincide. Wins and losses do not establish player win probabilities.

The main set consists of 104 completed isolated battles: 24 baseline and 24 shielded broad cases, eight baseline and eight shielded focused cases, eight baseline and eight shielded day-75/day-125 cases, and 12 baseline and 12 shielded early-rating comparisons. Companies at later milestones are preconstructed and sponsored, not the product of a played campaign. Targets use generated terrain and normally offered contracts, except the explicitly forced rating-2/3/4 comparison. Actual towns generate offers on first visit, then refresh individually; the audit visits a previously unvisited synthetic town rather than forcing the old whole-pool refresh. Its offer-rating override is editor-only and its forced offers are not suitable for economy conclusions.

## Matched isolated results

| Fixture | Ordinary AI: wins / 4, mercenaries lost | 15% shield: wins / 4, mercenaries lost |
| --- | --- | --- |
| Opening rating 1, three level-1 company members | 4 / 4, 1 lost | 4 / 4, 0 lost |
| Opening rating 2, three level-1 members | 3 / 4, 4 lost | 3 / 4, 4 lost |
| Opening rating 2, three level-2 members | 4 / 4, 0 lost | 4 / 4, 0 lost |
| Day-15 rating 2, four level-3 members | 4 / 4, 0 lost | 4 / 4, 0 lost |
| Day-75 harder offer, eight level-10 members | 4 / 4, 0 lost | 4 / 4, 0 lost |
| Day-100 harder offer, same level-10 setup | 4 / 4, 0 lost | 4 / 4, 0 lost |
| Day-125 harder offer, same level-10 setup | 4 / 4, 1 lost | 4 / 4, 0 lost |
| Day-150 harder offer, same level-10 setup | 2 / 4, 15 lost | 3 / 4, 9 lost |

The day-75/100/125/150 fixtures intentionally hold the company approximately fixed to isolate enemy pressure. They do not reflect how an actual company would acquire levels, equipment, injuries, reserves, or traits between those days. The rating-150 results include complete wipes and are sensitive to small samples and composition. They show a reason to watch the late ramp, not a demonstrated one-day cliff. The real player may avoid some losses by moving or retreating wounded units.

The one-time shield prevented the single ordinary-AI loss in the four sampled opening rating-1 fights, consistent with the user's observation that the opening is safer in human hands, but four trials cannot determine an appropriate numerical offset. In the initial rating-2 pair, one shielded run avoided a wipe while a different shielded run ended in a wipe when its unshielded pair won. Changed decisions and random-roll order prevent treating the allowance as an automatically beneficial, deterministic correction.

## Early rating comparison

Four level-3 company members were compared against rating 2, 3 and 4 forces, using the same company for each rating and four seeds. Ratings were overridden after offer selection solely for this fixture; ratings 3 and 4 need not be available to a real company at the synthetic reputation, and the selected offer's reward was not recalibrated.

All 12 ordinary-AI fights and all 12 shielded fights were won with no mercenary downed or lost. One ordinary rating-4 case recorded an injury. First side incapacitation took 5–8 rounds for rating 2, 7–11 for rating 3 and 5–11 for rating 4 in the ordinary runs. This is a strong reason to examine whether early forces are too weak for a four-member level-3 company, but it does not mean every rating-4 offer or human experience is easy. There is no clear monotonic time increase in this small set; the force composition and action sequence matter.

## Connected campaign histories

Three ordinary and three shielded histories ran to a 45-day horizon using the editor-only `mobile-balanced` policy: it recruits toward six, buys equipment when affordable, may accept two contracts, and visits another town when local offers are exhausted. It uses AI combat, heuristic buying/resting, synthetic navigation knowledge and no actual human wounded-unit management. It is not a human campaign forecast. Completion at day 45 means the run was stopped by the horizon, not that the company is indefinitely sustainable.

- Ordinary: seed 6301 was wiped out on day 5 after one completed contract; seeds 6302 and 6303 reached day 45 with six members and 14 and 13 completed contracts respectively.
- With the shield: all three reached day 45. Seed 6301 completed 13 contracts with one permanent combat loss; seed 6303 had six members and 15 completed contracts; seed 6302 had five wage-related departures, only the leader remaining and upkeep debt. A durability allowance cannot model equipment decisions, wages or human recovery planning.

A shielded seed-6303 campaign was continued from its preserved day-30 checkpoint. An old editor policy limit stopped the first continuation at day 90; the audit-only limit was corrected and its saved day-90 state resumed. It was wiped out on day 104 after completing a rating-15 contract with one loss and entering a rating-9 contract later that day. A replay of the retained pre-battle snapshot confirmed one veteran at 44/66 HP and one level-1 member in a six-member company; it reproduced the loss. This does not prove the cause of the loss or implicate the day-100 curve: the rating-9 contract was offered earlier, and a human could have chosen to recover. It does demonstrate how the AI can carry consequences into another battle.

## Conclusions

- The player's direct report that the first rating-1 fight feels very easy should outweigh a single AI loss. A 15% shield is useful as a second sensitivity series, not as a calibrated human-play adjustment.
- The sampled level-3 four-member company was not seriously threatened by even the forced rating-4 opponents. The current early-offer reputation/rating ceiling is worth reviewing against the goal of making post-introduction fights interesting; simply replacing every early offer with rating 3 has not been shown sufficient. Do not change actual rewards, rating availability or composition based solely on four related fixtures.
- Isolated day-150 results warrant monitoring, but fixed-level fixtures and one connected continuation cannot establish a smoothness threshold or predict the end of real runs. Compare future player feedback on actual opponents and retreat options before changing the late curve.
- No production difficulty tuning was made in this review.

## Preserved synthetic evidence

- Broad ordinary / shield: `Logs/balance34f-c5c389a6997c4f2f9c8b87e397b861bc/report.json`, `Logs/balance34f-9ac44f0e73cd4df39fec60a2aa7a26c1/report.json`.
- Focused ordinary / shield: `Logs/balance34f-01f7055763a84c7a8674652f83f2b64e/report.json`, `Logs/balance34f-93e52e4a157240e8a515dc7ea025fa83/report.json`.
- Intermediate day ordinary / shield: `Logs/balance34f-a79c6b375efd4ba3bc121d17993d00fd/report.json`, `Logs/balance34f-5c0700684d7e4558b3b4fc9f8ae0d58e/report.json`.
- Forced early ratings ordinary / shield: `Logs/balance34f-216d813abe1046539f9f1a38cfc6b99a/report.json`, `Logs/balance34f-03ec12d008de4d0d9d3453f8729153c3/report.json`.
- Campaign ordinary / shield: `Logs/balance34f-09d1390a1aeb4ece98957713a9e92f2e/economy-campaigns.json`, `Logs/balance34f-5ddb541b1f7a491dac36386620ffb56f/economy-campaigns.json`.
- Day-30 to 90 / day-90 to 104 / last-fight replay: `Logs/balance34f-d96b44d744a64fe5b6982f1d4be1e7df/economy-campaigns.json`, `Logs/balance34f-0fbc656eaff24c699f4426a0b7354ad1/economy-campaigns.json`, `Logs/balance34f-357efd3974fe41a4aaa7e349ab9e6bf9/report.json`.

All reported runs completed without recorded driver errors. The one-time balance allowance and the mobile policy are editor audit tools only.

## Follow-up: unshielded difficulty calibration and restored companies

The designer set provisional average permanent-loss targets of 15%, 20% and 25% at ratings 2, 3 and 4, with a gradual rise thereafter. Rating 1 must remain unchanged. A company-ending defeat is tracked separately: the same average loss rate can conceal very different wipeout rates. These are exploratory targets for the unshielded tactical AI, not predictions of human losses.

Editor-only fixtures reset companies between isolated battles. Connected synthetic campaigns instead record losses before restoring lost company members and their pre-battle equipment; surviving members keep their actual injuries and progression. This intentionally removes replacement and gear costs and prevents lost units from poisoning later comparisons, so it is not an economic sustainability simulation. A separate editor-only test increases the enemy generation rating while leaving the contract rating and reward unchanged. Neither feature applies to the game or player saves.

Three 45-day connected histories per condition gave the following preliminary results. Restorations include the leader; wipes are counted before restoring the company. The campaigns make different decisions after their outcomes diverge, so they are not paired individual battles.

| Displayed rating | Current opponents: restored / deployed, wipes / fights | Test +3 opponent ratings: restored / deployed, wipes / fights | Test +4: restored / deployed, wipes / fights |
| --- | --- | --- | --- |
| 2 | 0 / 139, 0 / 24 | 11 / 102, 1 / 18 | 51 / 132, 8 / 24 |
| 3 | 0 / 7, 0 / 1 | 9 / 72, 1 / 12 | 25 / 78, 3 / 13 |
| 4 | 0 / 47, 0 / 8 | 2 / 29, 0 / 5 | 18 / 42, 2 / 7 |

The +3 and +4 settings are not safe production recommendations: they also increase enemy levels and equipment, produce uneven outcomes, and the weaker plausible opening company fares substantially worse. In a separate eight-seed opening fixture of three healthy level-2 company members, with one tier-I bow, forced enemy rating 4 caused one wipe and nine company digestions in 24 deployed positions; enemy rating 5 caused five wipes and 17 digestions. Opening rating 2 caused neither in this sample. Digestions include the leader and differ from permanent non-leader losses.

To distinguish numbers from individual enemy strength, separate tests constructed forces directly rather than using normal contract generation. Against a healthy three-member level-2 company, eight trials each against three level-1–3 sapients and one or two animals produced five permanent losses among 16 hired mercenary deployments and one wipe per configuration. Four sapients plus one or two animals produced nine losses and respectively three or two wipes. These formations were experimental, not validated rating-2 offers, and their power can exceed normal budgets. Eight seeds are not enough to establish stable probabilities. The more advanced four-member fixtures similarly showed non-monotonic losses when changing composition: neither increasing enemy rating nor adding animals reliably produces the desired gradual loss curve.

The 48-case small-company run completed with no case errors at `Logs/balance34f-228353a2563e49e9b9deb2929aca5ded/report.json`; an earlier run at `Logs/balance34f-83ccb629f6b84ec2aad6434682a7d05b/report.json` failed an unrelated town-treatment recovery step and is excluded. Connected current/+3/+4 results are `Logs/balance34f-b1956578b6bd449088e011e0c242341d/economy-campaigns.json`, `Logs/balance34f-81e4bd90b32b4fe69ac2dc73333406e1/economy-campaigns.json` and `Logs/balance34f-47bc670c301c4d50874269c5e5f4b11e/economy-campaigns.json`. Additional isolated and composition runs are preserved in `Logs/balance34f-9fbedf1fa7ac43f0b992862eadde1a78/report.json`, `Logs/balance34f-595754babe284c9cb56a8cbe59525c80/report.json`, `Logs/balance34f-cff3c6dfda414b0cbcd2b1c65132eb6b/report.json`, `Logs/balance34f-9023fd4dc96c4b5e9cc2add0a5f627cc/report.json` and `Logs/balance34f-cc7e34ae74ca4bc3b0bc9cb239050d77/report.json`.

No production difficulty setting was changed: the evidence does not yet identify a single tuning rule that produces the requested early targets without creating the opening cliff. The next experiment should vary force budget and enemy individual levels/equipment independently, use normal force generation, and compare plausible three- and four-member early companies. Any substantial player-roster-dependent ramp must be reconciled with the prior direction that company-size and level effects remain slight.

## 2026-11-28 — Health, relative power and adaptive difficulty exploration

The designer clarified that the loss percentages are illustrative and wants battle damage included, company and enemy strength measured by the same power system, an explored adaptive modifier, and freedom to use finer, potentially nonlinear rating steps. These are design and diagnostic directions; no adaptive player-facing rules have been installed.

Re-examined 120 completed unshielded synthetic battles from the earlier forced-rating and small-company composition fixtures. `companyPower` and `enemyPower` were both computed at battle setup using `CompanyPower.Force` on the respective deployed units, including their generated levels and equipment. Within each battle, initial and final deployed-unit snapshots permit a provisional net-health depletion: starting HP minus final HP, capped at starting HP, with digested units counted as zero. This is not total damage taken: healing during the battle hides damage, downed-but-not-digested units need not be zero, and this measure is not a direct record of injury or tactical danger. Lost-power fractions below use the healthy starting power of digested company members, including the leader, divided by the healthy starting power of all deployed members. These are not the same as permanent hired-mercenary losses.

| Enemy/company starting power ratio | Battles | Mean net starting HP depleted | Mean starting power digested | Company wipes |
| --- | ---: | ---: | ---: | ---: |
| Below 0.9 | 8 | 18.7% | 3.9% | 0 |
| 0.9 to 1.1 | 24 | 55.9% | 31.0% | 4 |
| Above 1.1 to 1.3 | 49 | 76.8% | 62.0% | 25 |
| Above 1.3 | 39 | 82.6% | 73.2% | 24 |

These are pooled deliberately difficult synthetic fixtures, not representative contract frequencies. Many use manually assembled forces or forced ratings; their company sizes and experience differ, seeds are not fully independent, and the bins can be dominated by a few configurations. CompanyPower is a useful comparison, not a guarantee of equal tactical strength; do not install the table as a difficulty curve.

The four-member level-3 forced-rating fixtures illustrate the apparent gap: enemy rating 5 averaged 0.87 times company power and 17.8% net HP depleted, with no wipes in eight battles; enemy rating 6 averaged 1.11 times company power and 45.9% net HP depleted, with one wipe; rating 7 averaged 1.26 times company power and 91.9% net HP depleted, with six wipes. Ratings are enemy-generation test overrides, not the displayed or offered contract ratings. This reinforces the need to vary force budget independently of enemy level and gear and test intermediate force budgets rather than jumping enemy ratings.

Proposed research design: sample actual unshielded battles at several intermediate budgets while holding candidate enemy level and gear bands fixed, with the 3-level-2 and 4-level-3 company fixtures both represented. Record starting company and enemy power, hired mercenary losses weighted by pre-battle power, leader digestion separately, direct HP lost during the fight and ending health; preserve full losses before synthetic restoration. Record enemy composition, injuries, battle outcome and rating. Fine ratings can then be mapped to a nonlinear budget curve without treating every step as a one-level increase.

A candidate adaptive layer should adjust only the budget for newly generated future forces, leaving previously generated survivors unchanged. A clear win with low cumulative health loss nudges it upward; heavy health loss nudges it down; loss of a meaningful share of deployed pre-battle mercenary power lowers it more. Accumulated injuries and losses must not be counted twice through both casualty weight and temporary HP, and measures must distinguish health lost during battle from low starting health. Rate changes and range should be bounded, with no adjustment from Rating 1 opening fights, so the explicit rating and calendar ramp continue to matter and a single unlucky turn cannot cause a spike. Those bounds and health thresholds are provisional research parameters, not approved final values. Retreated battles and unsuccessful boss attempts need explicit classification in any candidate; the existing rule preserving generated contract enemies on retry must remain intact. No causal dynamic-difficulty simulation has been run yet: replaying recorded outcomes under a hypothetical modifier cannot show how those outcomes would change when opponents change.

## 2026-11-28 — Independent force budgets and adaptive pilots

Ran 80 unshielded generated-force battles with four seeds each against a three-member level-2 and four-member level-3 company, each with one upgraded bow. Force budget varied independently across 95, 115, 135, 155 and 175; enemy candidate-generation rating was 2 or 3 independently. The production force generator and its eight-unit limit selected the rosters. Editor-only overrides were reset after each formation, and do not run in player builds. All 80 cases completed with no recorded errors (`Logs/balance34f-632ccdf8aa0d47db8421fdf3275fec70/report.json`). These are small samples, not calibrated loss rates. Examples: against the small company, enemy-generation rating 2 gave 0/4 wipes and 2 hired mercenaries lost at budget 135, versus 2/4 wipes and 4 hired mercenaries lost at budget 175; with the larger company, all four won at budget 175 without hired losses. Thus a finer budget produces intermediate formations, but the same force is not equally dangerous to differently progressed companies.

For connected experiments, recorded per-fight accumulated `CompanyBattleEvidence.DamageReceived` divided by deployed starting maximum HP; this includes temporary-HP damage and may include overkill, so is not the same as net lasting HP lost. For lost hire power, the editor audit sums each lost hired member's individually calculated pre-battle power and divides by the same sum for all hired members; the leader is excluded. Actual results are recorded before synthetic restoration. Restoring members and equipment removes replacement costs and makes these artificial histories unsuitable for economic or survival forecasts.

Test-only adaptive rule: start at 1.20 times the enemy budget; +0.05 after less than 20% of starting max HP was recorded as damage; -0.05 after at least 75% damage or any hired loss; -0.15 if at least 30% of hired power was lost; otherwise no adjustment. Bound to 0.80 and the specified upper cap. Opening rating-1 contract outcomes and road battles did not adjust the multiplier in these pilots; existing generated enemies were not regenerated. These values are research parameters, not production decisions. A separate experiment used a 60%-of-active-company-power budget floor before applying the multiplier, explicitly a substantially stronger company-power dependence than the earlier slight roster effect.

| Simulation | Campaigns / horizon | Non-opening contract fights | AI wins | Hired losses | Wipes | Mean damage / starting max HP |
| --- | --- | ---: | ---: | ---: | ---: | ---: |
| Current, restored controls | 2 / 30 days | 14 | 14 | 0 | 0 | 10% |
| Adaptive budget only, cap 1.30 | 2 / 30 days | 14 | 14 | 1 | 0 | 13% |
| Adaptive budget only, cap 1.60 | 4 / 35 days | 40 | 40 | 5 | 0 | 17% |
| Adaptive plus 60% relative floor, cap 1.60 | 4 / 35 days | 34 | 34 | 8 | 0 | 43% |

Values in the last column average fight ratios, not total raw damage divided by total HP. Company trajectories diverge following different fights; sample sizes are small; results do not validate behavior for larger squads, later ratings, bosses, varied player strategies or a human opponent. The relative-floor pilot is more promising than budget-only in these samples, but may undermine fixed-rating semantics and the desired gradual difficulty by making an old contract much harder for a stronger company. It has not been implemented in the game. The results do not establish that later difficulty, the rating progression, or a proposed adaptation is safe or appropriately rewarding.

Sources: control `Logs/balance34f-ff9d8a4b7f4c4bde910c223061179920/economy-campaigns.json`, cap 1.30 `Logs/balance34f-14a4758e790e4acb96eaf9574f283e0c/economy-campaigns.json`, cap 1.60 `Logs/balance34f-3871c986557444e9b71a1ca8c48da013/economy-campaigns.json`, relative-floor `Logs/balance34f-d0c125248cc342f693620d01db2189d8/economy-campaigns.json`. Each completed with no history error. The initial attempted run `Logs/balance34f-cc26d9a9457a4704837ca980ff6d4006/report.json` failed an unrelated legacy wage expectation; subsequent pilot runs skipped that stale check, and did not validate wages.

Additional feasibility sweep: 36 isolated normally generated forces targeted 60%, 75%, or 90% of healthy company power for a three-member level-2, four-member level-3, and sponsored eight-member level-10 company (four seeds each; enemy candidate-generation rating matched the company level). Thirty-four battles completed; two of four level-10/90% cases failed before combat because the available candidate pool could not fill the required power band within the unit cap. This is an experimental target, not a demonstrated failure at an existing live contract rating. The 75% late fixture won four fights with four hired losses; the six early configurations had no hired losses in four trials each. These tiny samples underline that the same relative-power target does not establish equal tactical pressure. The entire batch is formally incomplete due to its two case errors; preserve and inspect case-level successes and failures rather than calling it passed: `Logs/balance34f-8a9988229b9d4d3f93f2fbd370bcba35/report.json`.

## 2026-11-28 — Curated animal power and force generation

Created official balance revision `balance-20261128-2bbbf3a79b2a4a8a88794dec38e23320`; retained earlier profile files and activated the new checked revision. The existing official profile was overriding the recently edited racial defaults, including AP and traits; the new revision carries the user's approved settings for all five new animals. Only Spring Slug and Feral Wolf starting stat ranges were reduced to match their requested light and low-to-mid niches. All six enabled animals remain available to the summon system. Starting-sample mean healthy power (20 seeded units per species) was Spitter Slug 15.58, Spring Slug 23.48, Coral Slug 28.44, Feral Wolf 32.60, Mantis 39.23 and Rock Slug 42.38. These are estimates, not equivalences of tactical threat. Generated level-4 variants averaged 25.96, 34.04, 38.31, 42.40, 49.01 and 52.91 respectively. `Logs/balance34f-9c924701895b44cbaf00e0747492c20c/animal-power.csv` and accompanying report contain the samples.

The force generator keeps its initial preference for four sapients and two animals where feasible, but can swap between categories, generate additional levels and allowed equipment variants when needed, and upgrade members again after filling the eight-unit limit. Regular sapients stay within two levels; boss candidates remain below the boss. Exploration is deliberately bounded for responsiveness, not an exhaustive or literally unlimited search. Rating 1 retains the original low-power animal selection; contract forces remain generated upon arrival and are not regenerated after a retreat. Animal level variants receive baseline and VOR-focused progression. Failure remains possible when no force satisfying a requested strict band is found; no guarantee of mathematical feasibility is asserted.

Final-generator benchmark: 88 ordinary/boss formations across ratings 1, 2, 4, 8, 12 and 20 generated without recorded errors, all within the 8% power band and eight-member limit, and regular sapient level differences at most two (`Logs/balance34f-61b49fdff80045e28bbf83d866013062/generation-benchmark.csv`). In the Unity Editor on this machine, timings were median 34 ms and maximum 106 ms; these are not player-build frame timings. Eight synthetic strong-budget generation cases completed within band, with timings 31–121 ms (`Logs/balance34f-5da5fdbf1a50400c8ada05c3839b473a/generation-stress.csv`). Results do not prove all seeds or settings work, or that the observed work is imperceptible to players.

Eight synthetic opening battles finished without driver errors (`Logs/balance34f-8dc5741c41c647b3a186536b3586cfb2/report.json`); four rating-1 examples were AI wins with no hired losses. In four synthetic boss battles with four level-3 company members against offered rating-dependent enemies, three ended in AI company wipes (`Logs/balance34f-c6647865862e49ec994e9cf684b7db7b/report.json`). The sample is small and AI performance differs from a human's, but boss difficulty remains a real point for review; this change does not claim it has been calibrated. These battle samples were run before the final on-demand equipment/animal-level expansion; final generation-only checks were run after. No player build or human playtest was performed.

Final follow-up: after adding an explicit lighter-member substitution to make room for another enemy, the completed 88-case normal/boss benchmark had zero errors, all powers within the 8% bands, all formations within eight members, and ordinary sapient levels within two; median generation time was 32.5 ms and maximum 122 ms in the Unity Editor (`Logs/balance34f-a2f524c3d8f840d39d3ce1c0c27b71b8/generation-benchmark.csv`). Eight additional high-budget generations succeeded (32–119 ms; `Logs/balance34f-bd121476fa2142d9b8faf9d84fa9136f/generation-stress.csv`). The final generator can make leveled animal candidates; all six species were directly verified to reach level 4 in the animal profile above. The earlier completed battle samples precede the final lighter-member substitution, so they are not a playtest of every final change.
