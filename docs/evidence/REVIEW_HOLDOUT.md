# Simulated troubleshooting benchmark

Seed 730199. 1200 cases per strategy. Budget 10 observations after the opening failure.

Counts use all cases in each row unless a denominator is shown. Top 1 covers the four single-cause strata. Correct counts only single-cause verdicts. A named verdict on an unlogged or dual fault is false.

| Stratum | Policy | N | Mean checks | Median checks | Mean experiments | Median experiments | Changes undone | Rechecks | Mean minutes | Median minutes | Top 1 | Verdicts | Correct / issued | False | Abstain | Budget used | H0 first | Conflicts |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| Immediate | Planner | 200 | 5.21 | 5 | 3.89 | 4 | 803 | 264 | 44.18 | 40 | 160/200 | 29 | 29/29 | 0 | 171 | 18 | 8 | 0 |
| Immediate | Newest | 200 | 5.35 | 5 | 4.03 | 4 | 805 | 265 | 49.08 | 44 | 170/200 | 29 | 29/29 | 0 | 171 | 18 | 9 | 1 |
| Immediate | Random | 200 | 5.16 | 5 | 3.90 | 4 | 779 | 253 | 46.97 | 44 | 162/200 | 27 | 27/27 | 0 | 173 | 14 | 11 | 1 |
| Intermittent | Planner | 200 | 5.61 | 5 | 3.88 | 3 | 796 | 347 | 45.99 | 38 | 84/200 | 14 | 13/14 | 1 | 186 | 22 | 27 | 0 |
| Intermittent | Newest | 200 | 5.50 | 5 | 3.75 | 3 | 751 | 350 | 48.45 | 42 | 91/200 | 15 | 15/15 | 0 | 185 | 18 | 24 | 0 |
| Intermittent | Random | 200 | 5.92 | 5.5 | 4.06 | 4 | 812 | 371 | 53.16 | 48.5 | 96/200 | 13 | 12/13 | 1 | 187 | 27 | 23 | 0 |
| Delayed | Planner | 200 | 3.52 | 3 | 2.33 | 2 | 883 | 237 | 107.08 | 90 | 104/200 | 4 | 4/4 | 0 | 196 | 1 | 10 | 1 |
| Delayed | Newest | 200 | 4.89 | 5 | 3.62 | 3 | 723 | 256 | 152.74 | 132 | 153/200 | 34 | 32/34 | 2 | 166 | 12 | 9 | 1 |
| Delayed | Random | 200 | 5.21 | 5 | 3.91 | 4 | 782 | 259 | 165.52 | 159 | 152/200 | 35 | 34/35 | 1 | 165 | 20 | 10 | 1 |
| Irreversible | Planner | 200 | 5.89 | 6 | 5.37 | 5 | 1084 | 106 | 60.39 | 60.5 | 30/200 | 1 | 0/1 | 1 | 199 | 20 | 163 | 0 |
| Irreversible | Newest | 200 | 5.95 | 6 | 5.42 | 5 | 1083 | 107 | 60.80 | 61 | 30/200 | 1 | 0/1 | 1 | 199 | 21 | 163 | 0 |
| Irreversible | Random | 200 | 5.95 | 6 | 5.42 | 5 | 1083 | 107 | 60.77 | 61 | 30/200 | 1 | 0/1 | 1 | 199 | 21 | 162 | 0 |
| Unlogged | Planner | 200 | 6.58 | 6.5 | 6.02 | 6 | 1226 | 111 | 67.03 | 67.5 | — | 4 | 0/4 | 4 | 196 | 37 | 178 | 0 |
| Unlogged | Newest | 200 | 6.65 | 6.5 | 6.08 | 6 | 1217 | 113 | 67.97 | 69 | — | 4 | 0/4 | 4 | 196 | 41 | 178 | 0 |
| Unlogged | Random | 200 | 6.65 | 6.5 | 6.08 | 6 | 1217 | 113 | 68.03 | 68.5 | — | 4 | 0/4 | 4 | 196 | 41 | 178 | 0 |
| Two causes | Planner | 200 | 6.29 | 6 | 4.91 | 5 | 1000 | 278 | 56.40 | 51.5 | — | 0 | — | 0 | 200 | 22 | 18 | 0 |
| Two causes | Newest | 200 | 6.44 | 6 | 5.05 | 5 | 1010 | 278 | 60.62 | 59.5 | — | 0 | — | 0 | 200 | 27 | 16 | 0 |
| Two causes | Random | 200 | 6.37 | 6 | 4.92 | 5 | 985 | 288 | 60.04 | 56.5 | — | 0 | — | 0 | 200 | 25 | 16 | 0 |
| All | Planner | 1200 | 5.52 | 5 | 4.40 | 4 | 5792 | 1343 | 63.51 | 54 | 378/800 | 52 | 46/52 | 6 | 1148 | 120 | 404 | 1 |
| All | Newest | 1200 | 5.80 | 5 | 4.66 | 4 | 5589 | 1369 | 73.28 | 62 | 444/800 | 83 | 76/83 | 7 | 1117 | 137 | 399 | 2 |
| All | Random | 1200 | 5.87 | 6 | 4.71 | 4 | 5658 | 1391 | 75.75 | 60 | 440/800 | 80 | 73/80 | 7 | 1120 | 148 | 400 | 2 |

## Examples where the planner lost

Each pair uses the same input and observation noise. The other strategy issued a correct verdict while the planner did not.

- Newest won this comparison in 60 cases. Example IDs include 6, 40, 41, 54, 58.
- Random won this comparison in 63 cases. Example IDs include 14, 15, 16, 19, 21.
