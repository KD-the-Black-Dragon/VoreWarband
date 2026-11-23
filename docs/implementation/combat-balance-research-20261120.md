# Combat balance research — opening battles and map dimensions

Date: 2026-11-20

## Scope

Planning and research only: production combat, maps, stats, equipment and economy have not been retuned. The user wants an opening 3v3 battle to reach all opposing units downed or swallowed in roughly 15–20 turns, excluding absorption; lower ranges, tighter formations, role specialization, bell-shaped species stats, criticals, mana and fractional damage will be evaluated together. Player feedback that opening battles feel slow and low-impact remains primary evidence. The user clarified that this concern is entirely about combat before one side is all downed or swallowed; post-combat cleanup is not a balancing problem to solve. The user selected 18 x 18 for 3v3 battles.

## Existing mechanics and constraints

- Autoscaled tactical dimensions are `16 + floor(2 * sqrt(total units))` per side: 20 x 20 for 3v3 and 24 x 24 for 8v8.
- In RandomActorPosition, the narrow central x assignment for attempts below 40 is immediately overwritten by the next independent if. Initial placement therefore uses the wider 75%-of-map band, not the intended central half. If all placement attempts fail, the function returns the last sampled position without proving it was valid. Both issues need safe correction when implementing formation changes, including blocked and crowded maps.
- Starter melee/ranged weapon power is 4/3; normal hit damage uses the relevant stat with `(60 + stat) / 60` and integer truncation. Crit chance is 5% + 0.25 percentage points per attacker INT, rolled after a normal hit. Crits multiply damage by 1.5, grazes by 0.3 before further effects.
- Level-up normally adds 1 to every stat and 4 more to the chosen stat. Base max HP is about 3 x base STR before other modifiers. Thus selecting STR adds roughly 15 max HP per level before modifiers; the redesign must coordinate HP and damage.
- Natural Caster's current pool contains Power Bolt, Fireball, Lightning Bolt and (from tier 2) Poison; Lightning Bolt has range 40. Standard bows have range 6, Spitter Slug ranged attack range 5. The user has specified a maximum spell range of 5 and bow/slug range 4.
- Base mana regeneration is zero unless a trait or effect adds it; the user has specified 1 per turn for non-mages and max(3, 3% of maximum mana) for mages, with fractions tracked.

## Baseline experiment

Native combat, current production game rules, synthetic seeded company and enemies; 8 matching seeds per square map size, 3v3 mixed Gnoll/Avian/Lizard company versus generated rating-1 forces. The two rosters, stats and equipment matched for a given seed across map sizes; terrain/deployment and subsequent random draws diverge. Current weapon ranges, spell range, traits and AI are unchanged. The company leader and two hired characters are AI-controlled, which is not an optimal-player or human-feel model. Simulations wrote only synthetic output; recovery and economy branches were excluded.

The reported incapacitation metric is the first sampled displayed round in which every initial enemy is downed, swallowed, or already digested; if an enemy flees instead, that exact metric is not recorded. In these trials the company won every case, so the relevant side was always the enemy. The audit now also records the same endpoint when the company is the first side incapacitated. A swallowed unit can potentially escape later; the metric is the first occurrence, not a guarantee the battle is permanently decided. The user is concerned with combat up to this endpoint, not cleanup.

| Square map | First all downed/swallowed, mean (range) | Mean closest starting distance, Manhattan tiles | Mean company formation width, tiles |
| --- | --- | --- | --- |
| 20 x 20 | 17.0 (11–24) | 9.0 | 9.9 |
| 18 x 18 (selected) | 15.5 (10–23) | 8.6 | 8.0 |
| 14 x 14 | 13.4 (9–19) | 6.6 | 5.9 |
| 10 x 10 | 10.6 (9–14) | 4.5 | 4.9 |

All 32 trials completed without audit errors and won the contract; no company member was permanently lost in this small sample. No inference about general difficulty or skilled human outcomes should be made. A 14 x 14 map has about half the 20 x 20 area; 10 x 10 halves each dimension and has one quarter of the area. Size, starting spacing, damage, accuracy, spell range and AI must be remeasured together after changes. The first-round marker is sampled around AI steps, not a microsecond-exact history of every possible opportunity reaction.

Reports (synthetic data retained):
- 20 x 20: `Logs/balance34f-7b36c9b5bbb242e6b38edbdaf859f435/report.json`
- 18 x 18: `Logs/balance34f-e9137c908973489faba93e7fa639da65/report.json`
- 14 x 14: `Logs/balance34f-0affc91d182447bb950c8589e097e0b8/report.json`
- 10 x 10: `Logs/balance34f-cfd1715672254caabda619a38486da17/report.json`

The audit's older reflected character and enemy-generation signatures were repaired, staged audio readiness added, and explicit seed/map-size and combat-only switches added. The existing optional town-treatment recovery branch still failed its current treatment preconditions in the pilot; it was excluded, not validated or repaired. Failed intermediate runs were retained under Logs. No personal saves were used; the game read its existing user-owned narrative catalogs normally but did not modify them.

## Implementation and review sequence

1. Specify a bounded stat-generation model with uncommon extremes and editable species defaults, role specialization, a leader role, random persisted two-stat choices, and effective 15% critical chance on normal hits for equal INT. Reassess base HP versus STR growth and the 10–15% representative level-up effectiveness target together.
2. Model hidden damage fractions per target, after mitigation with the one-damage minimum, and preserve them across mid-battle saves; reset at battle end. Design non-mage mana regeneration at 1 per turn and mage/leader regeneration at max(3, 3% of maximum), carrying fractions without banking beyond max. Verify HP/temp HP, injury thresholds, UI integers, previews and save/load.
3. Rework Featherweight and counterpart melee/mage specialization, equip new mages with innate spell plus a low-level buff book and no melee weapon, include innate spell value in recruitment, and retain meaningful trait/equipment modifiers. Preserve weak Spitter Slugs and cap their range at 4.
4. Cap maximum spell range at 5 without increasing shorter ranges; handle any minimum range conflicts, area targeting, AI and spell descriptions. Revisit all tiered bow/melee weapon damage and armor breakpoints together.
5. Design and test compact, tighter deployment with valid unoccupied connected tiles and clear handling for crowded or heavily blocked terrain; vary sizes by force counts up to 8 per side. Preserve single-battle explicit size controls as appropriate and existing mid-battle saved maps.
6. Recalibrate CompanyPower, force generation, difficulty, XP, wages and costs as necessary; compare 4 melee/2 ranged/2 mage against ranged-heavy and other squads across seeds, maps, levels and resource budgets. Run native tactical and full-campaign checks, then conduct one grouped player review. Revisit recovery/economy audit treatment before using that branch as evidence.
