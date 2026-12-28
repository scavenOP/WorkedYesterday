# Decision records

Proposed on 28 December 2026. Revisit before implementation if the workshop requirements or field evidence change.

## D01 · One deployable application

Serve an Angular standalone PWA and ASP.NET Core API on one origin. Keep inference in a pure C# library without storage, network or AI dependencies. One deployment simplifies cookie scope and replay testing. The UI and API ship together.

[Microsoft's support table](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core) lists .NET 10 as active LTS. Pair it with [EF Core 10](https://learn.microsoft.com/en-us/ef/core/what-is-new/) and the SQL Server provider. Target [SQL Server 2025](https://learn.microsoft.com/en-us/sql/sql-server/what-s-new-in-sql-server-2025?view=sql-server-ver17) locally and Azure SQL for deployment. The [Angular support table](https://angular.dev/reference/releases) returned 22 as active and the [release feed](https://github.com/angular/angular/releases) showed 22.3.4 marked latest. Recheck the stable release and compatible Node and TypeScript versions before scaffolding because retrieved pages may lag. No dependencies pinned or hosting tier selected. Verify hosting quotas and costs before deployment.

## D02 · Preserve observations for replay

Use relational events plus versioned verdicts in one database transaction. A mutable current status would lose the evidence behind a report. Replaying a short timeline adds computation and makes historical corrections explainable. Reassess if replay latency becomes visible.

## D03 · Bound the search and allow uncertainty

Score small undo sets by information per minute. Exhaustive search over every subset grows exponentially. The cap trades global optimality for predictable work. Track group size in the benchmark so grouping cannot hide extra effort. Use the unlogged hypothesis and abstention to expose uncertainty.

## D04 · Private by default

Use expiring anonymous device sessions, isolated demo copies and explicit text export. This avoids account setup and shared server links. Losing the cookie loses access. A shared browser shares access. Offline editing and recovery are deferred.

## D05 · Restrict real experiments

Start with reviewed Wi-Fi and printer presets. Other Things support safe historical logging and handoff only. Automated text interpretation cannot reliably clear a hazard. Require structured screening and explicit confirmation. Expand the allowlist only after review. This proposed scope reflects the hazards in M03 and uncertainty in M05.
