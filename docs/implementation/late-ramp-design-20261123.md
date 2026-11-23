# Late difficulty ramp design — 2026-11-23

The provisional curve described below was implemented on 2026-11-23 after the user approved proceeding; its balance remains subject to playtesting. The goal is a continuous increase in pressure after day 21 and a progressively steeper ramp after day 100, without a day-100 jump. The earliest contracts and accepted offers retain their existing rules. Strong bosses remain distinct encounters.

## Proposed provisional curve

Retain the existing calendar-pressure curve through enrolled day 100. After day 100, add `0.0015 × (day − 100)²`. This additive term is zero at day 100 and has zero initial slope, so it creates neither a discontinuity nor an immediate jump in growth rate. The normal stochastic whole-rating rounding still applies to new offers. The easier-offer minimum would continue to use half of total pressure, rounded down, on top of its company-based minimum and bounded by the maximum.

| Enrolled day | Existing pressure | Proposed pressure | Added minimum before company base and cap |
| ---: | ---: | ---: | ---: |
| 21 | 0.00 | 0.00 | 0 |
| 75 | 3.14 | 3.14 | 1 |
| 100 | 4.89 | 4.89 | 2 |
| 125 | 6.82 | 7.76 | 3 |
| 150 | 8.95 | 12.70 | 6 |
| 200 | 13.76 | 28.76 | 14 |

These values are extra rating pressure, not final contract ratings or expected battle outcomes. Maximum offers also include the reputation ceiling; the minimum includes company strength. Offers are refreshed periodically, rounded to whole ratings, and held fixed once offered, so actual offers do not change continuously. Unit traits, equipment and spells have discrete tier thresholds, so a smooth input alone cannot guarantee smooth combat difficulty. The shared pressure value also affects random-road-encounter strength through its existing capped multiplier; preserving that relationship is part of this proposal and needs consideration when testing.

## Economic uncertainty

Contract rewards are currently approximately 240 gold per rating, with up to 10% variation. A stronger minimum rating can therefore increase a low-end offer's payout as well as its difficulty. Wages grow with earned level and company upkeep rises weekly, but their relationship to a given offer depends on roster, level, travel and recovery time. It is not established that an easy contract will stop covering the cost of a three-day trip. Do not claim that this proposal ensures the desired economic pressure; evaluate it separately using actual wages, the range of possible ratings, travel and recovery.

## Evidence and next step

Prior synthetic comparisons of faster post-day-100 curves ended before reaching day 100, so they do not validate late difficulty or player survival. The candidate coefficient is a starting design choice, not a measured optimum. Obtain approval of the provisional curve, then implement as a focused change and check both generated contracts and road encounters without changing the accepted opening or rewriting existing contracts. Revisit with actual play feedback. A separate anti-boss perk is outside this curve proposal.

## Implemented review

Calendar-only Unity checks passed (23), including the day-100 transition, new minimum rating and road multiplier. Twelve synthetic native AI battles compared naturally offered day-100 and day-150 contracts for sponsored level-ten, eight-member companies across three seeds. All six day-100 and five of six day-150 contracts were completed; the remaining day-150 hard contract ended the company. Some victories involved mercenary losses. These are correlated stress fixtures, not a player survival forecast. Synthetic report: `Logs/balance34f-14a9d48e66924ba5beb68f6204a198db/report.json`.

Economic illustration: a company with seven level-ten mercenaries earning 639–643 gold each per week plus about 180 gold upkeep per week around day 100 has approximately 1,994–2,006 gold in prorated wages and upkeep over three days, excluding equipment, injury treatment, recruitment, reserves and unpaid debt. The synthetic day-100 easiest offers were rating 15 and the realized payouts shown in their battle results were 3,240–3,780 gold; these examples exceed prorated wages and upkeep by about 1,234–1,786 gold before the excluded costs. By day 150, the sample's easiest offers were rating 19 and paid 4,100–4,790 gold. This narrow illustration does not establish the profit of a real contract, but it demonstrates that the intended economic pressure is not guaranteed by the current reward formula. No wage, payout or equipment costs were changed.

## Fixed-cost break-even review

Using the current wage formula, a representative mercenary with a 20-gold base wage costs 66, 267, 641 or 1,319 gold weekly at earned level 5, 8, 10 or 12 respectively. At around day 100, 180 gold weekly upkeep and seven level-10 mercenaries produce about 4,667 gold weekly, or 2,000 prorated for three days. This includes seven hired members in addition to the leader and assumes no reserve wages, grudge surcharge, wage debt, casualties, recruitment, gear or healing costs. The weekly bill may differ according to exact payday.

For the three day-100 synthetic easiest offers, payouts were 3,240–3,780; at the stated weekly cost they cover approximately 4.86–5.67 days of wages and upkeep. At day 150, the three example easiest payouts of 4,100–4,790 cover approximately 6.06–7.08 days with unchanged level-10 wages and approximately 250 gold weekly upkeep. These are fixed-cost break-even comparisons, not total net profit or a forecast; equipment loss and recruitment can materially change them.

Raising a mercenary from earned level 10 to level 12 more than doubles the illustrative wage, but the resulting change in company power can raise minimum contract rating and reward too. It would be misleading to hold the exact same offer and imply it necessarily exists for a different company. Consequently neither a generic payout reduction nor higher wages has been justified without observing the player's actual campaign and accounting for time, actual offers, wages, reserves, equipment and losses.
