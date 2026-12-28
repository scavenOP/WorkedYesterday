# Stage 3 · Build

The owner confirmed GPT-6.3 Astra at Medium and chose to use the [Stage 2 plan](../plan/README.md) directly. Plan mode was not used. No effort change. All checks below ran locally on 28 December 2026. Public links and Stage 3 screenshots for submission are pending.

| Date | Stage | Capability | Model | Effort | Why | Task | Commit | Verification | Result | Change |
|---|---|---|---|---|---|---|---|---|---|---|
| 2026-12-28 | 3 | Repository instructions | GPT-6.3 Astra | Medium | Separate engine rules | Write AGENTS.md first | 68424a1 | Checked commit order | Root and engine instructions committed first | None |
| 2026-12-28 | 3 | Shell and web | GPT-6.3 Astra | Medium | Check compatibility | Scaffold solution and PWA | 42c2789 | Checked registries, runtime and official pages below | Sandbox launch and template deletion failed. Approved shell retry succeeded. npm reported a transitive dts-resolver deprecation. | None |
| 2026-12-28 | 3 | C# editing | GPT-6.3 Astra | Medium | Implement the planned equations | Replay and score groups | 65e00e5, 6fda34a | Built library and exercised demo | Zero build warnings. Updated log-space normalization and group abstention. Numerical suite pending. | None |
| 2026-12-28 | 3 | EF Core and local HTTP | GPT-6.3 Astra | Medium | Verify real persistence | Isolate sessions and implement demo | 58a7133, f7c74fb | LocalDB and two cookie jars | Foreign read returned 404. Demo selected backup upload and reached verdict after two checks. Cleaned API test sessions. | None |
| 2026-12-28 | 3 | Angular editing | GPT-6.3 Astra | Medium | Exercise full workflow | Build journal, demo and report | b998bb5 | Production bundle and service worker generated | Final estimated initial transfer 60.99 kB | None |
| 2026-12-28 | 3 | Skill creator | GPT-6.3 Astra | Medium | Make future simulations repeatable | Add scenario skill | c3849df | quick_validate.py | Missing PyYAML on first run. Installed into ignored folder and validation passed. Behavioral evaluation pending. | None |
| 2026-12-28 | 3 | Local API checks | GPT-6.3 Astra | Medium | Verify hazard stops | Reject explicit danger labels | b5383c6 | Created seven flagged cases and stopped a live demo | Seven blocked, no next action on stopped case | None |
| 2026-12-28 | 3 | Browser smoke check | GPT-6.3 Astra | Medium | Verify mobile and desktop flow | Check UI and offline recovery | 1083cd5 | Browser plugin failed to initialize. Used local Playwright and isolated headless Chrome at 360 and 1280 px. | Saw offline 504 and a connection refusal during rebuild. After restart both widths passed demo report, manual entry, safety stop, reload, shell offline and reconnection. | None |

## Reproduce locally

On Windows with SQL Server LocalDB, Node 24.18, npm 11 and a .NET SDK supporting net10.0, run from the root in PowerShell.

```powershell
npm.cmd ci --prefix web
npm.cmd run build --prefix web
dotnet build
dotnet run --project src/Api --launch-profile http
```

Open [WorkedYesterday locally](http://localhost:5163). Choose **Try the demo**, **Simulate pause**, then **Simulate website check** twice. Review the evidence. The demo uses a virtual clock. It never pauses an actual upload.

Versions checked against the [.NET support table](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core), [EF SQL Server package](https://www.nuget.org/packages/Microsoft.EntityFrameworkCore.SqlServer/10.0.16) and [Angular compatibility table](https://angular.dev/reference/versions). The local SDK was 11.0.101 targeting .NET 10 with runtime 10.0.16. Angular core 22.3.4 and CLI 22.3.2 were returned by npm.

## Differences from the plan

- LocalDB holds a device table and versioned JSON cases. Each case has one timeline. Matching name and category within a device session links confirmed history. Separate Thing IDs, normalized event tables, migrations and a full revision ledger are pending.
- Two POST endpoints handle bootstrap and case commands. Version checks reject stale mutations. Persistent request receipts, a full REST surface and anti-forgery token issuance are pending. The local build uses a required custom header, same-site cookie and fetch metadata check. HTTP is for localhost development.
- The session expires after 30 days from creation. Cleanup runs on session bootstrap. Offline support covers the shell only. No remote deployment or production security review.
- Only reviewed preset names can be proposed. The safety screen and a limited English keyword block cannot detect all hazards. The user must identify unsafe situations. Statistical defaults are uncalibrated. The smoke checks do not establish benchmark accuracy or full acceptance coverage.
- Stage 4 automated suites, benchmark and accessibility review are not done. The exploratory browser script and diagnostic screenshots stayed in ignored local storage.
