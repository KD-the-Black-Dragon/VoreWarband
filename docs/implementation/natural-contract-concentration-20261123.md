# Naturally generated contracts and concentration — 2026-11-23

## Scope and method

This is an isolated diagnostic review. No production enemy-generation or balance rule was changed. Companies are synthetic fixtures with sponsored funds and, where stated, equipment. Their day, reputation and completed-contract totals are set directly; these are not organically played campaign histories. The actual town offer generator, contract acceptance and deferred enemy generation were used. Battlefields use the normal automatic sizing and the target tile's generated terrain. Both sides use the AI; it cannot be treated as a forecast of a player who protects wounded units, buys equipment and maintains reserves.

The candidate ratio is enemy concentration divided by company concentration, where concentration is `sqrt(sum(healthy unit power squared))`. The existing ratio is enemy `CompanyPower.Force` divided by company `CompanyPower.Force`. For a directional comparison only, above 1 is taken as an enemy advantage. This threshold does not represent an established difficulty, probability, or safety boundary.

Five seeds were run on each of eight primary fixtures: the opening with three level-one units; a day-15, five-unit level-three company on its lowest and highest available non-boss offers; a day-35, six-unit level-five company with tier-I gear on its lowest, highest and boss offers; and a day-70, eight-unit level-ten company with tier-II gear on its lowest and highest non-boss offers. The boss offer is selected from that town's actual offers; its rating can differ from the hardest non-boss offer.

A second set of five seeds for each of four deliberately less-developed companies tested a day-15 three-unit level-one company, a day-35 four-unit level-three company against the highest non-boss and boss offers, and a day-70 six-unit level-five company with tier-I gear against the highest non-boss offer. These are stress cases, not assumptions about normal progression.

## Observations

All 40 primary fixtures completed their contracts. In five opening battles, two wins cost one mercenary each. Each of five mid-campaign boss wins cost one or two mercenaries. The remaining primary fixtures had no losses except one late easy and one late hard fixture that each lost one. These are small correlated samples, not estimated casualty rates. Winning is not necessarily a safe or affordable result. Boss objectives can be completed by routing the boss and need not be equivalent to eliminating the whole enemy force.

In the 20 stressed fixtures, five early cases won without permanent losses; four of five day-35 non-boss cases ended the company, and all five corresponding boss cases ended the company. Three of five day-70 cases ended the company. At the simple above-one comparison, both power measures were above one in all 12 company-ending cases. Among all 48 wins, the concentration ratio was above one three times and the total-force ratio eight times. The extra five total-force warnings all came from the outnumbered, level-one early stress group, which the AI won. Both measures were above one in the other three wins. These figures are not probabilities or proof that either metric is generally superior.

The mid-campaign boss fixtures illustrate what the diagnostic adds: the higher concentration ratio recognizes the boss's disproportionate share of the enemy's power. In these five examples the AI won but lost mercenaries despite the concentration ratio remaining below one, so the ratio cannot itself measure casualties or safety.

The synthetic fixture selection is deliberately narrow. In the day-15 primary fixtures the lowest and highest non-boss offer have the same rating and, for each seed, result in the same generated force: those pairs do not constitute independent difficulty comparisons. Some adjacent seeds also generated identical company and enemy power distributions. Force makeup, starting positions, spells and battle decisions can shift results, and the sample does not establish actual contract difficulty for humans. The previously observed 0.98-ratio company loss and 1.09-ratio win in constructed battles remain relevant counterexamples.

## Conclusion

Keep concentration as a developer-facing companion to total force, not a replacement or a production threshold. It highlights high-power individuals and may help identify encounters worth examining, but this sample does not justify a change to contract power, the encounter budget, or the accepted opening. Future work should begin with a specific design goal and compare outcomes and losses across actual player playtests, rather than treating any single power ratio as a guarantee.

## Preserved reports

- Primary: `Logs/balance34f-e211457f2fa84312a59d167d3dea5436/report.json`.
- Less-developed stress fixtures: `Logs/balance34f-848218ab523140998ca6b43d29921ba7/report.json`.
- Initial tooling scout (fixed-size maps; excluded above): `Logs/balance34f-17d62bc7c1d74967b5aa948fb29ba2d0/report.json`.

All 60 main battles completed without recorded errors. Files contain synthetic companies only.
