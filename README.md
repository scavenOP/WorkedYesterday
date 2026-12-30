# WorkedYesterday

**What changed between the last time it worked and the first time it failed?**

Your Wi-Fi drops after someone moves the router and a laptop starts backing up photos. If you move the router back and pause the upload together, recovery tells you little about which change mattered. WorkedYesterday records the timeline, ranks possible causes and suggests a reversible check. You decide what to do. The app never controls a device.

When a real case needs time before another check, choose **Remind me in this tab**. Keep that case open and online. The reminder appears in the app and asks you to refresh. Leaving the case, reloading or recording another event clears it.

[Weekly dependency checks and benchmark limits](docs/operations.md#automated-checks)

## Try the Wi-Fi demo

[Open WorkedYesterday on Azure](https://workedyesterday-scavenop.azurewebsites.net) · [Service readiness](https://workedyesterday-scavenop.azurewebsites.net/health/ready)

After starting the app, select **Try the demo → Simulate pause → Simulate website check**. Repeat the website check once, then select **View report**. The virtual clock advances five minutes per check. Two successes point to the backup upload. The editable report includes the timeline and the remaining uncertainty.

![The simulated Wi-Fi case moves from two possible changes through a paused backup and two successful checks to a technician report.](docs/demo.gif)

## Run locally

The verified setup used Windows, .NET SDK 11 targeting .NET 10, ASP.NET Core runtime 10, Node 24.18, npm 11 and SQL Server LocalDB with the MSSQLLocalDB instance. Docker is optional for running the app. From the repository root in PowerShell, run

```powershell
Push-Location web
npm.cmd ci
npm.cmd run build
Pop-Location
dotnet build WorkedYesterday.slnx
dotnet run --project src/Api --launch-profile http
```

Open [localhost:5163](http://localhost:5163). On first start EF Core creates the WorkedYesterday_Stage3 database. For another SQL Server instance, set the **ConnectionStrings__Journal** environment variable to a connection string for a dedicated empty database. Keep credentials outside Git. Rebuild the web bundle after UI changes and reload the page to pick up service worker updates.

## What the results mean

The pure C# planner weighs likely information gain against effort and waiting time. It includes an unlogged cause and can decline to name a culprit. If several changes remain reversed, a recovery may depend on the combination.

On the [1,200-case replay](docs/evidence/REVIEW_BENCHMARK.md), the planner averaged 5.38 checks versus 5.76 for both baselines. It ranked the culprit first in 392 of 800 single-cause cases, behind newest-first (426) and random order (454). It issued just 57 verdicts across all cases, with 46 correct and 11 false. **The estimates are uncalibrated.** See the [separate seed](docs/evidence/REVIEW_HOLDOUT.md) and [review trade-offs](docs/evidence/STAGE_5.md).

## Safety and privacy

Stop and contact a qualified professional for gas smells, sparks, burning, tripping breakers, brake or steering trouble, medical symptoms or uncertain safety. The English keyword screen can miss hazards. Only selected Wi-Fi and printer presets support suggestions. Other cases support history and handoff.

Cases live on the server and are accessible to anyone using the same browser profile. The session expires 30 days after creation. Losing the cookie loses access. Review and redact the report before copying it. Only the application shell works offline.

## Explore the project

- [Architecture, data flow and limitations](docs/architecture.md) · [HTTP API and runnable demo](docs/api.md)
- [Problem and alternatives](docs/problem.md) · [Planner mathematics](docs/plan/engine.md)
- [Run xUnit, SQL Server, Playwright and benchmark checks](docs/evidence/STAGE_4.md) · [Trace verifier](tests/Benchmark/verify.mjs)
- [Codex evidence pack](docs/evidence/EVIDENCE_PACK.md) · [Stage 5 pull request](https://github.com/scavenOP/WorkedYesterday/pull/1)

The public demo uses free Azure resources. Cold starts and quota pauses can interrupt access. See the [operations and rollback guide](docs/operations.md) for deployment checks and recovery.
