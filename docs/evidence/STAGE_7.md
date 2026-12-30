# Stage 7 · Ship

The owner authorized free tiers only and approved merging [documentation PR #2](https://github.com/scavenOP/WorkedYesterday/pull/2) and [shipping PR #3](https://github.com/scavenOP/WorkedYesterday/pull/3) after verification. PR #2 was reviewed by Codex and merged as 6c81ae6. Medium effort was recommended. The actual Stage 7 selector was not independently confirmed.

## Release controls

- [Workflow](../../.github/workflows/ship.yml) · [deployment and rollback instructions](../operations.md) · [public smoke test](../../tests/browser/live-smoke.cjs)
- The Azure CLI reported F1 Free and SQL useFreeLimit enabled with AutoPause. The SQL database and web app share Central India. No paid fallback was selected.
- The main branch has a scoped federated deployment identity. Browser traffic uses HTTPS. The application uses a separate managed identity and SQL firewall rules for its outbound addresses.

## Evidence log

| Date | Stage | Capability | Model | Effort | Reason | Task | Commit or PR | Verification | Result | Change |
|---|---|---|---|---|---|---|---|---|---|---|
| 2026-12-29 | 7 Ship | Azure CLI and official documentation | Unconfirmed | Unconfirmed | Limit costs | Configure isolated F1 and free SQL resources | PR #3 | Read back SKU and exhaustion settings | Both free settings verified. Initial Windows CLI query parsing failed and was retried in PowerShell. | Unconfirmed |
| 2026-12-29 | 7 Ship | .NET publishing and ZIP deployment | Unconfirmed | Unconfirmed | Serve UI and API together | Add probes and package assets | 57731c9 | Checked DLL, browser entry point and service worker manifest | Windows ZIP separators failed, wildcard attempt produced an empty archive. Directory packaging corrected the ZIP. App returned 503 during the worker stop quota window. | Unconfirmed |
| 2026-12-29 | 7 Ship | GitHub Actions | Unconfirmed | Unconfirmed | Validate a clean Linux checkout | Build, test and gate deployment | 9c3a777, e6029d0 | [Initial run](https://github.com/scavenOP/WorkedYesterday/actions/runs/52567802731) and [retry](https://github.com/scavenOP/WorkedYesterday/actions/runs/52568273393) | Missing test web root fixed. Added tests for both health endpoints. | Unconfirmed |
| 2026-12-29 | 7 Ship | Codex review and Actions | Unconfirmed | Unconfirmed | Verify the final PR revision | Review and merge PR #3 | [Review](https://github.com/scavenOP/WorkedYesterday/pull/3#issuecomment-8193154352) | [PR checks](https://github.com/scavenOP/WorkedYesterday/actions/runs/52569378527) | No findings on d654a8a. 33 .NET and 12 browser tests passed. Merged as 4f630b5. | Unconfirmed |
| 2026-12-29 | 7 Ship | GitHub Actions and Azure CLI | Unconfirmed | Unconfirmed | Recover deployment | Diagnose the first three main attempts | [Run history](https://github.com/scavenOP/WorkedYesterday/actions/runs/52570216505) | Checked job logs and Azure deployment status | Offline reconnect assertion failed on attempt 1. Verification passed on attempt 2 but login failed. Matched the federated subject to GitHub's immutable IDs. Attempt 3 uploaded the package but the job was cancelled. | Unconfirmed |
| 2026-12-29 | 7 Ship | Docker and Azure diagnostics | Unconfirmed | Unconfirmed | Restore database access | Resolve startup failures | [4f630b5](https://github.com/scavenOP/WorkedYesterday/commit/4f630b542cbb694f6adcd78cd8d3eff6442eba07) | Local Linux readiness passed. Azure logged firewall and login failures. | Moved the app to the wy-release-free F1 plan. Allowed the observed outbound IP and corrected the SQL user mapping to the managed identity client ID. The URL stayed the same. | Unconfirmed |
| 2026-12-30 | 7 Ship | Azure CLI and GitHub Actions | Unconfirmed | Unconfirmed | Confirm delivery | Inspect main release | [Attempt 4](https://github.com/scavenOP/WorkedYesterday/actions/runs/52570216505/attempts/4) | Checked commit and both jobs | Deployment succeeded for 4f630b5 using the earlier successful verification with 33 .NET and 12 browser tests. Azure reported Running on F1 and SQL free limit enabled with AutoPause. | Unconfirmed |
| 2026-12-30 | 7 Ship | Playwright in Chrome | Unconfirmed | Unconfirmed | Verify public behavior | Run the demo and test two fresh sessions | [Release](https://github.com/scavenOP/WorkedYesterday/actions/runs/52570216505/job/163020998224) | Both probes returned 200. Completed the simulated report and removed the demo. | Safety stop hid reversal after reload. The second profile saw no first-profile case. Both cleanup requests returned 200. | Unconfirmed |

## Verification limits

On December 29, two rapid manual-case runs timed out before the reversal button appeared. Spacing the successful check and change by six seconds exposed the button on both days. The cause of the timing difference remains open. The public smoke script covers the demo. The two-profile and safety checks ran separately.

The [rollback procedure](../operations.md#rollback) is documented. A rollback drill and owner screenshots are not done.
