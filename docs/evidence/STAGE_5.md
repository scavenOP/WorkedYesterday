# Stage 5 · Review

**Decision** — Keep the conservative stop for cumulative changes. The app can help plan the next check and record recovery. Do not claim that its rankings outperform either baseline or that the displayed probabilities are calibrated.

## Scope and review status

The starting point was [d357bdc](https://github.com/scavenOP/WorkedYesterday/commit/d357bdc266792ce9f55ab9f3e10d81e2518165da). Two independent read-only subagents reviewed security and test validity. The primary session checked their findings against the source, wrote regression tests, fixed the issues below and ran a separate accessibility pass.

During the initial local pass there was no remote. Automatic approval review rejected the local Codex review command against 44d3845 because sending private source to the signed-in Codex service lacked specific approval. That command did not run. The Windows sandbox also failed to start. Approved shell retries were used for local checks. The owner's pre-existing evidence index edit was excluded from the commits.

After the owner authorized publication, [PR #1](https://github.com/scavenOP/WorkedYesterday/pull/1) opened with six commits through [d26953b](https://github.com/scavenOP/WorkedYesterday/commit/d26953b827153ff2015797d333a7ab45924d4b63). The [first request](https://github.com/scavenOP/WorkedYesterday/pull/1#issuecomment-8156028155) received no response before setup. After the owner connected GitHub, the connector acknowledged the [second request](https://github.com/scavenOP/WorkedYesterday/pull/1#issuecomment-8156266131) and posted a [review summary](https://github.com/scavenOP/WorkedYesterday/pull/1#issuecomment-8156273307).

**GitHub result** — Codex completed its code review of d26953b on 28 December 2026 with no findings. The connector reported no unresolved items. This was a code review. The security and accessibility work below was performed separately.

## Findings and fixes

| ID | Priority | Finding and response | Verification | Commit |
|---|---|---|---|---|
| E1 | High | An early failed observation could trigger another reversal after the delay expired without a settled observation. Require a mature check first. | EarlyFailureCannotAuthorizeAnotherReversal reproduced the premature action before the fix. | c8b3cac |
| E2 | High | Separate timestamps could turn two reversals into a confident single-cause verdict even without an intervening check. A later success cannot rule out a combination while earlier changes remain reversed. Withhold the named verdict and retain the ranking. | SeparateUndoTimesDoNotProveWhichActionHelped failed initially. CumulativeReversalsCannotDistinguishLastCauseFromCombination covers a check between reversals. | c8b3cac |
| E3 | Medium | Two successes always ended the case, even when another check could support a verdict. Allow confirmation while the isolated lead can still reach the threshold. | NoisyCaseCanRequestExtraConfirmationWhenItWouldResolveUncertainty plus 500 seeded histories with replay after actions. | c8b3cac |
| T1 | Medium | The simulator depended on English status text. The verifier accepted empty traces and did not check hidden cause counts or verdict eligibility. Use structured flags and strengthen the verifier. | Both seeds passed independent trace checks. The browser test also waits for the first simulated result before checking absence of a verdict. | c8b3cac, c027fe2, 89ce684 |
| S1 | High | A custom label matching a preset could authorize a suggestion. Require a matching server-defined preset ID, kind and label. Start with the safe-to-reverse box unchecked. | CustomLabelCannotActivatePreset reproduced the bug. Preset validation and manual Playwright flow passed. | 8151a51 |
| S2 | High | A stale tab could retain a report after erasure. Clear private state on invalid sessions, stale responses and cross-tab deletion. Warn that a browser profile is shared. | Two-tab erasure test passed at both widths. | 55a28f2 |
| S3 | Medium | Prior revisions escaped the history cap. Count them and reject oversized or duplicate action sets. Keep stop available at the limit. | RevisionsCountTowardLimitButCannotPreventStop passed. | 8151a51 |
| S4 | Medium | The static shell lacked framing and script restrictions. Apply CSP before static files and disable inline critical CSS loading. | Checked localhost response headers and compiled bundle. Service worker and offline recovery passed. | 89ce684 |
| S5 | Medium | The API relied on a custom header without the planned token. Check supplied Origin and validate ASP.NET Core antiforgery tokens for case operations. | BrowserRequestsRequireSameOriginAndSessionAntiforgeryToken and SQL-backed browser flows passed. | 89ce684 |
| A1 | Medium | Keyboard users stayed behind the report preview. Move focus into the textarea, describe its purpose, support Escape and return focus to the opener. | First mobile run failed the focus assertion. Both widths passed after the fix. | 55a28f2 |
| A2 | Medium | Repeated edit controls lacked context and focus was difficult to see on the dark panel. Add event-specific accessible names, contrasting focus rings and larger checkboxes. | Keyboard flow and axe checks passed. Manual screen-reader validation remains open. | 55a28f2 |

The [planner regression cases](../../tests/WorkedYesterday.Tests/PlannerTests.cs), [timeline tests](../../tests/WorkedYesterday.Tests/TimelineTests.cs), [API tests](../../tests/WorkedYesterday.Tests/ApiTests.cs) and [browser tests](../../tests/browser) are executable evidence.

## Benchmark trade-off

All values are simulated. Original seed 28122026 used the same input hash recorded during Stage 4 verification. The review did not change the case distribution. The extra seed 730199 is a separate check under the same simulation assumptions.

| Planner result | [Stage 4](BENCHMARK.md) | [Stage 5 replay](REVIEW_BENCHMARK.md) | [New seed](REVIEW_HOLDOUT.md) |
|---|---:|---:|---:|
| Top-ranked culprit among 800 single-cause cases | 391 | 392 | 378 |
| Named verdicts among 1,200 cases | 178 | 57 | 52 |
| Correct verdicts | 90 | 46 | 46 |
| False verdicts | 88 | 11 | 6 |
| Abstentions | 1,022 | 1,143 | 1,148 |
| False verdicts among 200 two-cause cases | 66 | 3 | 0 |
| Mean checks | 5.31 | 5.38 | 5.52 |

An intermediate confirmation-only revision increased false verdicts on two-cause cases from 66 to 87. Adding the cumulative-action stop reduced them to 3. This improvement comes from withholding more verdicts. It does not mean the engine detects multi-cause faults reliably. On the original seed the revised planner flagged conflict in only one of 200 two-cause cases. Its 392 correct first rankings still trailed newest-first (426) and random order (454). Those policies share the revised stopping rules. The same ranking disadvantage appeared on the new seed.

## Verification and remaining work

- Release xUnit with WY_SQL set to container passed 31/31. The TRX recorded 13 planner, 7 timeline and 11 API tests. SQL Server ran through Testcontainers. The local debug solution also built with zero warnings and errors.
- The production Angular build and 12 Playwright tests passed in Chrome. The [accessibility suite](../../tests/browser/accessibility.spec.js) scanned home, demo, report, new case, safety and blocked views at 360 and 1280 CSS pixels using axe WCAG A/AA tags through 2.2. No violations were reported in those scans. Keyboard testing included Tab, Enter and Escape. This is partial coverage. A screen-reader walkthrough, full WCAG audit and other browsers are unverified.
- Follow the [Stage 4 setup](STAGE_4.md) with a fresh npm ci inside tests/browser. Browser clients must bootstrap via POST /api/session with X-Journal set to 1 and return the X-WY-CSRF response header on /api/case requests. The browser app handles this automatically.
- Before shipping, verify origin handling behind the deployment proxy, session expiry and scheduled data cleanup. Keyword screening remains limited. Revisit cumulative-action evidence and ranking accuracy using independent observations. Stage 5 screenshots remain pending.

~~~powershell
dotnet run --project tests/Benchmark -c Release -- .artifacts/review5
node tests/Benchmark/verify.mjs .artifacts/review5
dotnet run --project tests/Benchmark -c Release -- .artifacts/holdout5 730199
node tests/Benchmark/verify.mjs .artifacts/holdout5
~~~

Review references include the [Codex CLI review workflow](https://developers.openai.com/codex/cli/features/), [Playwright accessibility testing](https://playwright.dev/docs/accessibility-testing/), and OWASP guidance for [CSP](https://cheatsheetseries.owasp.org/cheatsheets/Content_Security_Policy_Cheat_Sheet.html) and [CSRF prevention](https://cheatsheetseries.owasp.org/cheatsheets/Cross-Site_Request_Forgery_Prevention_Cheat_Sheet.html).

## Evidence log

The owner reported “GRP 6.3 high”, interpreted as GPT-6.3 High based on prior selections. The escalation followed recorded Stage 4 accuracy failures. Subagent model settings were not independently verified.

| Date | Stage | Capability | Model | Effort | Reason | Task | Commit | Verification | Result | Effort change |
|---|---|---|---|---|---|---|---|---|---|---|
| 2026-12-28 | 5 Review | Local code review and independent test subagent | GPT-6.3 | High | Investigate wrong verdicts | Review replay and evidence quality | d357bdc reviewed | Compared plan with code and reproduced findings | CLI blocked, independent review completed | Medium to High |
| 2026-12-28 | 5 Review | Scenario skill and xUnit | GPT-6.3 | High | Resolve E1–E3 | Fix evidence handling | c8b3cac | Failing regressions then 13 planner tests passed | Cumulative outcomes abstain | Held |
| 2026-12-28 | 5 Review | C# and Node | GPT-6.3 | High | Check T1 and generalization | Replay and independent seed | c027fe2 | 7,200 final traces verified | Fewer errors and reduced coverage | Held |
| 2026-12-28 | 5 Review | Security subagent and Testcontainers | GPT-6.3 | High | Protect people and private cases | S1, S3–S5 | 8151a51, 89ce684 | Custom-label test failed before fix. Final 31/31 passed. | Server protections verified locally | Held |
| 2026-12-28 | 5 Review | Playwright and axe | GPT-6.3 | High | Check S2, A1–A2 | Cross-tab erasure and accessibility | 55a28f2 | Initial mobile 4/5, final 12/12 | Focus bug fixed. Screen reader not done. | Held |
| 2026-12-28 | 5 Review | GitHub Codex connector | Not reported by connector | Not reported | Independently check the published diff | Review [PR #1](https://github.com/scavenOP/WorkedYesterday/pull/1) | [d26953b](https://github.com/scavenOP/WorkedYesterday/commit/d26953b827153ff2015797d333a7ab45924d4b63) | Checked the [completed review summary](https://github.com/scavenOP/WorkedYesterday/pull/1#issuecomment-8156273307) and commit SHA after reconnecting | No findings or unresolved items | No local effort change reported |
