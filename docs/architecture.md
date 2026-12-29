# Architecture and limits

One ASP.NET Core process serves the Angular production build and two POST endpoints. The diagram shows the implemented system. The [planning schema](plan/data.md) describes a more extensive design.

```mermaid
flowchart LR
  subgraph Browser
    UI["Angular PWA"]
    SW["Service worker"] -->|Static shell| UI
    UI -->|Explicit copy| Report["Redacted text"]
  end
  subgraph Server
    API["ASP.NET Core API"] -->|Validate command| T["Timeline"]
    T -->|Events and clock| P["Pure C# planner"]
    P -->|Ranking and next step| T
    API --> EF["EF Core"]
  end
  UI -->|Cookie and headers| API
  API -->|Private case view| UI
  EF --> DB[("SQL Server")]
```

## Follow a check

1. The [client](../web/src/app/app.ts) bootstraps an anonymous session. The server stores the token digest, sets an HttpOnly cookie and returns an antiforgery token in a header.
2. The [API](../src/Api/Program.cs) resolves ownership from the cookie. The database key combines owner and case ID. A version precondition and EF concurrency token guard writes from stale tabs.
3. [Timeline](../src/Api/Timeline.cs) validates safety and allowed transitions. Each versioned case holds a JSON timeline with checks, changes, reversals and time corrections. Confirmed history for the same name and category influences new cases. Demo history is excluded.
4. The [planner](../src/Engine/Planner.cs) orders checks by time, bounds the suspect window and normalizes noisy evidence in log space. It scores groups of up to three among the twelve highest-ranked eligible changes. A reported reversal is distinct from a proposed one.
5. The API returns updated evidence. The browser assembles a report locally. No public report link is created.

## Known limits

- A cause that started before the last good check can fall outside the window. The model assumes a single cause or an unlogged fault. Two successes cannot separate cumulative reversals. The ranking still assumes one cause.
- The five-minute independence window, 30-minute delay option and noise rates are modeling choices. Repeating the same check under different conditions can mislead the planner.
- A case has one timeline. There is no account recovery, cross-device sync, offline write queue or full event revision ledger. Expired data is purged on session bootstrap.
- Database creation uses EnsureCreated. Schema migrations, proxy configuration and deployment checks remain pending. Automated accessibility scans cover selected views. Manual screen-reader verification is pending.

See [Stage 5 findings](evidence/STAGE_5.md) for regression cases and remaining risks.
