# Simulated troubleshooting benchmark

Seed 28122026. 1200 cases per strategy. Budget 10 observations after the opening failure.

Counts use all cases in each row unless a denominator is shown. Top 1 covers the four single-cause strata. Correct counts only single-cause verdicts. A named verdict on an unlogged or dual fault is false.

| Stratum | Policy | N | Mean checks | Median checks | Mean experiments | Median experiments | Changes undone | Rechecks | Mean minutes | Median minutes | Top 1 | Verdicts | Correct / issued | False | Abstain | Budget used | H0 first | Conflicts |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| Immediate | Planner | 200 | 4.73 | 4 | 3.48 | 3 | 715 | 250 | 38.60 | 34.5 | 159/200 | 88 | 80/88 | 8 | 112 | 6 | 8 | 1 |
| Immediate | Newest | 200 | 5.21 | 5 | 3.92 | 3 | 784 | 257 | 47.73 | 44 | 151/200 | 94 | 83/94 | 11 | 106 | 14 | 5 | 0 |
| Immediate | Random | 200 | 4.89 | 5 | 3.61 | 3 | 722 | 256 | 44.24 | 41 | 173/200 | 95 | 91/95 | 4 | 105 | 10 | 6 | 0 |
| Intermittent | Planner | 200 | 5.25 | 5 | 3.70 | 3 | 762 | 311 | 43.76 | 39 | 88/200 | 0 | — | 0 | 200 | 25 | 26 | 0 |
| Intermittent | Newest | 200 | 5.10 | 5 | 3.63 | 3 | 727 | 293 | 46.02 | 41 | 76/200 | 0 | — | 0 | 200 | 16 | 23 | 0 |
| Intermittent | Random | 200 | 5.25 | 5 | 3.71 | 3 | 742 | 308 | 47.88 | 42 | 81/200 | 0 | — | 0 | 200 | 19 | 12 | 0 |
| Delayed | Planner | 200 | 3.44 | 3 | 2.32 | 2 | 885 | 223 | 105.44 | 92 | 105/200 | 11 | 10/11 | 1 | 189 | 0 | 10 | 0 |
| Delayed | Newest | 200 | 5.00 | 5 | 3.79 | 3 | 758 | 243 | 159.52 | 135 | 156/200 | 102 | 90/102 | 12 | 98 | 15 | 11 | 1 |
| Delayed | Random | 200 | 5.00 | 5 | 3.79 | 3 | 758 | 242 | 159.05 | 133 | 159/200 | 101 | 87/101 | 14 | 99 | 18 | 5 | 0 |
| Irreversible | Planner | 200 | 5.75 | 6 | 5.25 | 5 | 1063 | 100 | 58.39 | 56.5 | 39/200 | 6 | 0/6 | 6 | 194 | 12 | 148 | 1 |
| Irreversible | Newest | 200 | 5.81 | 6 | 5.31 | 5 | 1062 | 100 | 58.97 | 56.5 | 39/200 | 8 | 0/8 | 8 | 192 | 14 | 149 | 1 |
| Irreversible | Random | 200 | 5.81 | 6 | 5.31 | 5 | 1062 | 100 | 58.90 | 56.5 | 39/200 | 10 | 0/10 | 10 | 190 | 14 | 147 | 1 |
| Unlogged | Planner | 200 | 6.66 | 7 | 6.07 | 6 | 1236 | 119 | 68.18 | 68.5 | — | 7 | 0/7 | 7 | 193 | 30 | 182 | 0 |
| Unlogged | Newest | 200 | 6.75 | 7 | 6.14 | 6 | 1229 | 120 | 69.02 | 69 | — | 8 | 0/8 | 8 | 192 | 38 | 183 | 0 |
| Unlogged | Random | 200 | 6.75 | 7 | 6.14 | 6 | 1229 | 120 | 68.93 | 69 | — | 6 | 0/6 | 6 | 194 | 38 | 180 | 0 |
| Two causes | Planner | 200 | 6.06 | 6 | 4.76 | 5 | 967 | 260 | 54.51 | 52.5 | — | 66 | 0/66 | 66 | 134 | 21 | 18 | 1 |
| Two causes | Newest | 200 | 6.14 | 6 | 4.80 | 4 | 960 | 268 | 57.93 | 52.5 | — | 63 | 0/63 | 63 | 137 | 29 | 19 | 1 |
| Two causes | Random | 200 | 6.25 | 6 | 4.89 | 4 | 979 | 270 | 59.26 | 55.5 | — | 74 | 0/74 | 74 | 126 | 28 | 15 | 2 |
| All | Planner | 1200 | 5.31 | 5 | 4.26 | 4 | 5628 | 1263 | 61.48 | 52 | 391/800 | 178 | 90/178 | 88 | 1022 | 94 | 392 | 3 |
| All | Newest | 1200 | 5.67 | 5 | 4.60 | 4 | 5520 | 1281 | 73.20 | 57 | 422/800 | 275 | 173/275 | 102 | 925 | 126 | 390 | 3 |
| All | Random | 1200 | 5.66 | 5 | 4.58 | 4 | 5492 | 1296 | 73.04 | 58 | 452/800 | 286 | 178/286 | 108 | 914 | 127 | 365 | 3 |

## Examples where the planner lost

Each pair uses the same input and observation noise. The other strategy issued a correct verdict while the planner did not.

- Newest won this comparison in 109 cases. Example IDs include 1, 9, 18, 20, 29.
- Random won this comparison in 107 cases. Example IDs include 9, 10, 18, 20, 26.
