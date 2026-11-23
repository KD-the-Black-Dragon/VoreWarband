# Concentration diagnostic validation — 2026-11-23

This evaluates an editor-only diagnostic. It does not change enemy generation or production balance. The candidate is the enemy-to-company ratio of the square root of the sum of each unit's squared `CompanyPower.Healthy` score. A ratio above one is treated here only as a candidate direction, not a calibrated probability or a safe threshold.

## Method

Ran 56 completed synthetic AI-versus-AI battles using the current combat rules, including the two-casts-per-side Summon limit. The first 40 used ten deliberately constructed matchups, each with two seeds on grass and two different seeds on forest. These included 3v3, 3v6, 6v3, 6v6, 8v4 and 4v8 at level one; six level-one company members against three level 5–7 enemies; three or four level-five company members against six or eight level-one opponents; and six level-five company members against six opponents at levels 3–5. Enemy formations were explicitly constructed, not generated as normal contract offers. The level-five company was given sponsored tier-one gear; enemy sapients used their normal generation. Most forces included one level-one Spitter Slug. The company includes a versatile leader and its role and species are coupled.

The additional 16 grass battles used four seeds for each of four intermediate comparisons: four level-three company members against six level 1–2 enemies; six level-one members against four level 1–3 enemies; and melee-heavy or ranged-heavy six-member level-three companies against six level 1–3 enemies. Seeded battles share the same scenario design and should not be treated as independent estimates of real-player experience. Enemy composition, the leader, equipment, terrain and spells can all affect outcomes. AI-controlled company members do not reproduce a human's tactical retreat, reserves, equipment decisions or planning.

## Findings

Across these 56 battles, the candidate direction matched the eventual contract outcome in 54 cases: 40 company wins with a ratio below one and 14 company endings with a ratio above one. One forest 3v3 ended the company at a ratio of 0.98; one 6v4 ended in a company win at 1.09. Two other seeds in the same 6v4 setup ended the company at 1.08, even though the enemy-to-company total-force ratio was only 0.78. Thus a single cutoff is not a reliable safety rule, especially for close fights.

In the six-versus-three elite-enemy comparisons, all four companies were wiped out: the concentration ratios were 1.57–2.02, while ordinary total-force ratios ranged from 0.98–1.24. In the reverse comparisons, the level-five company beat six or eight level-one opponents in all eight trials. Ordinary total power also distinguished many numerical mismatches, and this small purpose-built sample does not establish whether concentration improves prediction on actual contract populations.

The 40 broad cases used two different seeds per terrain, so they do not isolate a terrain effect. A win can still involve permanent losses: one six-versus-six win lost two mercenaries. No prediction of human survival rate follows from these figures. Unit health, equipment, spell selection, opposing abilities, loss aversion and map interactions remain additional limitations. The metric has no directly validated treatment of effective synergy or summons.

## Recommendation

Keep the calculation in developer analysis only. Continue to inspect total force, individual power distribution, composition and actual outcomes together; do not substitute this metric for the production power formula or a hard win/loss threshold. A future proposal to use it in generation should first examine naturally generated offers, compare against matched baseline forces and preserve the accepted opening battles, then obtain design approval for the intended difficulty effect.

## Preserved synthetic reports

- Grass broad set: `Logs/balance34f-ce2e8f7b4bd64715beafb8df238a8759/report.json`
- Forest broad set: `Logs/balance34f-0814734e90884f88831515db60ff1e4e/report.json`
- Intermediate set: `Logs/balance34f-92e32ec43c694cfca41c222f7780abcb/report.json`

All reports recorded completion with no battle errors. These reports and fixtures contain synthetic companies only.
