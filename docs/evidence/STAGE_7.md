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

Check the [Actions history](https://github.com/scavenOP/WorkedYesterday/actions/workflows/ship.yml) for the deployed commit and latest verification result. A rollback drill and Stage 7 screenshots remain pending.
