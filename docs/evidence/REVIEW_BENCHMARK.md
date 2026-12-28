# Simulated troubleshooting benchmark

Seed 28122026. 1200 cases per strategy. Budget 10 observations after the opening failure.

Counts use all cases in each row unless a denominator is shown. Top 1 covers the four single-cause strata. Correct counts only single-cause verdicts. A named verdict on an unlogged or dual fault is false.

| Stratum | Policy | N | Mean checks | Median checks | Mean experiments | Median experiments | Changes undone | Rechecks | Mean minutes | Median minutes | Top 1 | Verdicts | Correct / issued | False | Abstain | Budget used | H0 first | Conflicts |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| Immediate | Planner | 200 | 4.75 | 4 | 3.48 | 3 | 716 | 252 | 38.71 | 34.5 | 159/200 | 28 | 27/28 | 1 | 172 | 6 | 8 | 1 |
| Immediate | Newest | 200 | 5.21 | 5 | 3.92 | 3 | 784 | 257 | 47.73 | 44 | 151/200 | 22 | 21/22 | 1 | 178 | 14 | 5 | 0 |
| Immediate | Random | 200 | 4.93 | 5 | 3.62 | 3 | 724 | 263 | 44.57 | 41 | 173/200 | 38 | 36/38 | 2 | 162 | 10 | 6 | 0 |
| Intermittent | Planner | 200 | 5.64 | 5 | 3.83 | 3 | 787 | 364 | 46.60 | 40 | 89/200 | 17 | 16/17 | 1 | 183 | 27 | 26 | 0 |
| Intermittent | Newest | 200 | 5.67 | 5 | 3.90 | 3 | 780 | 355 | 50.83 | 45 | 80/200 | 11 | 10/11 | 1 | 189 | 22 | 23 | 0 |
| Intermittent | Random | 200 | 5.75 | 5 | 3.92 | 3.5 | 784 | 367 | 51.98 | 47 | 82/200 | 12 | 11/12 | 1 | 188 | 22 | 12 | 0 |
| Delayed | Planner | 200 | 3.44 | 3 | 2.32 | 2 | 885 | 223 | 105.44 | 92 | 105/200 | 3 | 3/3 | 0 | 197 | 0 | 10 | 0 |
| Delayed | Newest | 200 | 5.00 | 5 | 3.79 | 3 | 758 | 243 | 159.52 | 135 | 156/200 | 34 | 29/34 | 5 | 166 | 15 | 11 | 1 |
| Delayed | Random | 200 | 5.05 | 5 | 3.81 | 3 | 762 | 248 | 160.07 | 134.5 | 160/200 | 33 | 31/33 | 2 | 167 | 18 | 6 | 1 |
| Irreversible | Planner | 200 | 5.75 | 6 | 5.25 | 5 | 1063 | 100 | 58.39 | 56.5 | 39/200 | 3 | 0/3 | 3 | 197 | 12 | 148 | 1 |
| Irreversible | Newest | 200 | 5.81 | 6 | 5.31 | 5 | 1062 | 100 | 58.97 | 56.5 | 39/200 | 3 | 0/3 | 3 | 197 | 14 | 149 | 1 |
| Irreversible | Random | 200 | 5.81 | 6 | 5.31 | 5 | 1062 | 100 | 58.90 | 56.5 | 39/200 | 3 | 0/3 | 3 | 197 | 14 | 147 | 1 |
| Unlogged | Planner | 200 | 6.66 | 7 | 6.07 | 6 | 1236 | 119 | 68.18 | 68.5 | — | 3 | 0/3 | 3 | 197 | 30 | 182 | 0 |
| Unlogged | Newest | 200 | 6.75 | 7 | 6.14 | 6 | 1229 | 120 | 69.02 | 69 | — | 3 | 0/3 | 3 | 197 | 38 | 183 | 0 |
| Unlogged | Random | 200 | 6.79 | 7 | 6.18 | 6 | 1236 | 122 | 69.42 | 69 | — | 2 | 0/2 | 2 | 198 | 39 | 181 | 0 |
| Two causes | Planner | 200 | 6.06 | 6 | 4.76 | 5 | 967 | 260 | 54.51 | 52.5 | — | 3 | 0/3 | 3 | 197 | 21 | 18 | 1 |
| Two causes | Newest | 200 | 6.14 | 6 | 4.80 | 4 | 960 | 268 | 57.93 | 52.5 | — | 3 | 0/3 | 3 | 197 | 29 | 19 | 1 |
| Two causes | Random | 200 | 6.25 | 6 | 4.89 | 4 | 979 | 270 | 59.26 | 55.5 | — | 3 | 0/3 | 3 | 197 | 28 | 15 | 2 |
| All | Planner | 1200 | 5.38 | 5 | 4.28 | 4 | 5654 | 1318 | 61.97 | 52.5 | 392/800 | 57 | 46/57 | 11 | 1143 | 96 | 392 | 3 |
| All | Newest | 1200 | 5.76 | 5 | 4.64 | 4 | 5573 | 1343 | 74.00 | 58 | 426/800 | 76 | 60/76 | 16 | 1124 | 132 | 390 | 3 |
| All | Random | 1200 | 5.76 | 5 | 4.62 | 4 | 5547 | 1370 | 74.03 | 59 | 454/800 | 91 | 78/91 | 13 | 1109 | 131 | 367 | 4 |

## Examples where the planner lost

Each pair uses the same input and observation noise. The other strategy issued a correct verdict while the planner did not.

- Newest won this comparison in 45 cases. Example IDs include 18, 20, 39, 46, 50.
- Random won this comparison in 64 cases. Example IDs include 3, 9, 22, 23, 26.
