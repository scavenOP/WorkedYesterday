# Stage 8 · Automate

The owner confirmed GPT-6.3 Astra Medium and Plan mode. The plan covered weekly checks without deployment, a fixed-seed regression gate and opt-in reminders in the open case. [Runbook](../operations.md#automated-checks) · [Actions history](https://github.com/scavenOP/WorkedYesterday/actions/workflows/ship.yml)

| Date | Stage | Capability | Model | Effort | Reason | Task | Commit | Verification | Result | Change |
|---|---|---|---|---|---|---|---|---|---|---|
| 2026-12-30 | 8 | GitHub Actions | GPT-6.3 Astra | Medium | Check release conditions | Schedule independent dependency and test jobs | cb95749 | Ran the restore audit and both npm audits | NuGet passed. Both npm audits reported zero vulnerabilities. Monday 08:47 IST was selected for the schedule. The first scheduled occurrence is pending. | None |
| 2026-12-30 | 8 | .NET replay and JS verifier | GPT-6.3 Astra | Medium | Catch quality and cost regressions | Gate the reviewed seed | cb95749 | Replayed 1,200 cases and verified 3,600 traces. Changed one correct leader to null in a disposable copy. | Original passed. Modified copy exited 1 at 391 against a floor of 392. | None |
| 2026-12-30 | 8 | Non-interactive Codex CLI | CLI model unconfirmed | Medium | Independently inspect deployment and gate logic | Read-only ephemeral review of workflow and verifier | cb95749 | ChatGPT login confirmed after sandbox home lookup failed. Ran codex exec with read-only sandbox. | No findings. Exit 0 with local MCP and notification hook errors during shutdown. No API key was configured for the job. | None |
| 2026-12-30 | 8 | Angular and Playwright | GPT-6.3 Astra | Medium | Keep reminders private | Arm, cancel and display a case reminder | 18f18b0 | Retried npm ci after Windows EBUSY. Built Angular and .NET. Ran SQL container tests and browser tests at 360 and 1280 pixels. | 33 .NET and 14 browser tests passed. Browser clock advanced through a 30-minute delay and a safety stop. | None |

Reminders use an in-memory timer and the interval supplied by the server. A suspended tab may deliver the message late. No notification subscription, background delivery or timeline storage was added. The reminder asks the user to refresh before continuing.
