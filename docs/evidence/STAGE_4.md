# Stage 4 · Test

**Docker verification passed on 28 December 2026.** The Release suite passed 23 of 23 tests with WY_SQL set to container. All 10 API integration tests used a disposable SQL Server 2022 instance. The other 13 tests covered the planner and timeline. This follow-up closes the container verification gap from the initial LocalDB run.

**The planner used fewer checks but identified fewer causes.** In [the benchmark](BENCHMARK.md), it ranked the true change first in 391 of 800 single-cause cases (48.9%). Newest-first reached 52.8% and seeded random order reached 56.5%. Mean observations were 5.31, 5.67 and 5.66 respectively. The planner reversed 5,628 changes across all cases, more than either baseline.

The planner made 178 named predictions in 1,200 cases. Of those, 90 were correct under strict scoring, 88 were false and 1,022 cases had no verdict. These simulations do not establish accuracy in households.

## What to investigate in review

- **Two causes.** The planner flagged conflict once in 200 cases and issued 66 single-cause verdicts. Undoing the second culprit can look like a single fix. The single-cause model cannot reliably distinguish this pattern.
- **Delayed effects.** Sharing a wait across a group reduced mean checks to 3.44, but 189 of 200 cases ended without a verdict. Group recovery cannot tell which member caused the fault.
- **Intermittency.** All strategies abstained in all 200 intermittent cases. They share the same stopping rule. Review whether stopping after two successful checks without sufficient confidence cuts off useful evidence.
- **Example 1.** The planner reversed change 1 at the second experiment. A noisy third observation obscured recovery. The planner eventually ranked 1 first and abstained. Newest-first reached 1 later and issued a correct verdict. No thresholds were tuned against these results.

## Evidence log

The owner confirmed GPT-6.3 at Medium. The Windows sandbox failed to start, so local commands ran through approved retries. The solution CLI rejected duplicate project references and an unsupported option. The solution file was edited directly. npm failed to resolve a relative prefix, then succeeded inside the browser folder.

| Date | Stage | Capability | Model | Effort | Reason | Task | Commit | Verification | Result | Change |
|---|---|---|---|---|---|---|---|---|---|---|
| 2026-12-28 | 4 Test | add-bisect-scenario and xUnit | GPT-6.3 | Medium | Check deterministic replay | Simulated upload and seeded properties | d5c005d | Initial 8/9. Repeated an opposite check inside five minutes. | Ignored check changed the action. Fixed last accepted outcome. 9/9 including 500 generated histories. | None |
| 2026-12-28 | 4 Test | SQL integration | GPT-6.3 | Medium | Check actual persistence | Isolation, stale writes, hazard stops | 900fa3d | 10 tests on a fresh LocalDB database | Passed. Docker and Podman unavailable. Testcontainers compiled, execution not done. | None |
| 2026-12-28 | 4 Test | xUnit | GPT-6.3 | Medium | Check application transitions | Corrections, partial groups, priors and handoff | d0f9a98 | Four additional tests and full Release suite | 23 passed, 0 skipped. Build clean. | None |
| 2026-12-28 | 4 Test | Playwright | GPT-6.3 | Medium | Verify responsive workflows | Demo, safety, persistence and offline recovery | 47478b0 | Chrome at 360 and 1280 CSS pixels | 6/6 passed. Demo tests took 2.8 and 1.3 seconds in automation. Human timing not done. | None |
| 2026-12-28 | 4 Test | C# simulator and independent JS verifier | GPT-6.3 | Medium | Compare policies fairly | Run paired benchmark twice | 99bbf4b | Case 12 showed 59 minutes vs 54 in the trace. Excluded trailing unused waits and repeated both runs. | Identical final files. Verified 3,600 traces. Accuracy trailed both baselines. | None |
| 2026-12-28 | 4 Test | Testcontainers follow-up | GPT-6.3 (last reported) | Medium (last reported) | Verify the SQL Server container path | Rerun after Docker installation | 845e03e tested | Checked the TRX counts, SQL readiness and cleanup | 10 API, 9 planner and 4 timeline tests passed. No skips. Both temporary containers removed. | None reported |

## Docker follow-up

The Windows sandbox failed to start. An approved shell retry initially lacked the newly installed Docker CLI on PATH. Refreshing PATH for that process resolved it. Docker Desktop 4.103.0 reported Engine 29.10.2 on Linux amd64. Testcontainers started mcr.microsoft.com/mssql/server:2022-CU14-ubuntu-22.04, passed its SQL readiness query and created a fresh test database. The first run took about 6 minutes 24 seconds including the image download.

Run from the repository root after restoring dependencies. The raw TRX stays in ignored local storage.

~~~powershell
$env:WY_SQL = 'container'
dotnet test WorkedYesterday.slnx -c Release --no-restore --logger "console;verbosity=normal" --logger "trx;LogFileName=stage4-docker.trx" --results-directory .artifacts/docker-tests
~~~

## Protocol

Each stratum has 200 cases. Seed 28122026 plus the case ID determines the shuffled changes, true cause IDs, random permutation and 10 noise flags. Ages range from 31 minutes to a week. All delayed cases use 30 minutes. The initial success and failure are fixed. Noise flips later outcomes with probability 0.25 for intermittent cases and 0.10 otherwise. The simulator keeps an unlogged fault broken and requires both culprits to be reversed in two-cause cases before applying noise.

Each policy starts from the same observations. Newest and random replace only the order of eligible reversals with single changes. All three share the planner's eligibility, stop, wait and confirmation logic, including its minimum gain cutoff. Rechecks count toward the ten-observation cap. A group counts as one experiment and each member contributes its own undo time. Minutes include one minute per check and waits before checks. Budget used counts cases reaching observation ten. H0 first means the unlogged explanation ranked highest.

The [independent verifier](../../tests/Benchmark/verify.mjs) checks the strata, paired IDs, baseline orders, eligibility, event times, noisy outcomes and correctness labels. It does not independently calculate Bayesian probabilities. Inputs and raw traces remain in ignored local output under .artifacts/first and .artifacts/second. Regenerate them below.

## Reproduce from the repository root

Use the [Stage 3 prerequisites](STAGE_3.md) with Chrome installed. The browser tests start a separate API on loopback port 5187. They use a dedicated LocalDB catalog by default and erase only their own sessions. For a different SQL Server test instance set WY_BROWSER_SQL to a dedicated test connection outside Git.

~~~powershell
dotnet build WorkedYesterday.slnx -c Release
$env:WY_SQL = 'localdb'
dotnet test WorkedYesterday.slnx -c Release --no-build
Push-Location web
npm.cmd ci
npm.cmd run build
Pop-Location
Push-Location tests/browser
npm.cmd ci
npm.cmd test
Pop-Location
dotnet run --project tests/Benchmark -c Release --no-build -- .artifacts/benchmark
node tests/Benchmark/verify.mjs .artifacts/benchmark
~~~

With a Docker-compatible runtime, set WY_SQL to container before running dotnet test to use the [Testcontainers SQL Server module](https://dotnet.testcontainers.org/modules/mssql/). The [Playwright server configuration](https://playwright.dev/docs/test-webserver) is independent of that setting. Security and accessibility review, public commit links and Stage 4 screenshots remain pending.
