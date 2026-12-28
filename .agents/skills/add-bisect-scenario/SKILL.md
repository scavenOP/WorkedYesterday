---
name: add-bisect-scenario
description: Add a deterministic simulated troubleshooting case and executable regression checks for the WorkedYesterday C# planner.
---

Read src/Engine/AGENTS.md and docs/plan/engine.md. Inspect the existing scenario tests. If none exist, create an xUnit project referencing src/Engine and add it to the solution.

Give the case a fixed UTC clock, a last success and an opening failure. Use unique positive change IDs. Keep hidden truth in the fixture. Pass only public observations and actual reversals into Planner.Analyze. For a noise scenario, fix and record the seed.

Assert the expected suggestion or abstention, normalized probability mass including ID zero, exclusion of irreversible changes and the updated ranking after the next check. Include an unsafe variant that yields no suggestion. Mark the case simulated and keep it separate from participant evidence.

Run dotnet test for the affected project. Report the seed, expected versus actual behavior and failures. Leave the benchmark distribution unchanged unless the user asks to change it.
