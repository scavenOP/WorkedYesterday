# Build prompt: WorkedYesterday ("git bisect for real life")

## Your role
You are my pair engineer in Codex. I am a .NET full-stack developer (ASP.NET Core, Angular, SQL Server, EF Core, Azure). I am entering this solo in the GeeksforGeeks × OpenAI "Build with Codex" 1-Month Build Challenge.

Judging: Lifecycle Coverage and Depth 30, Codex Capability Use and Fit 25, Model and Reasoning-Effort Discipline 20, Working Result and Engineering Craft 15, Problem Worth Solving and Originality 10.
Submission: public GitHub repo with commit history and AGENTS.md, a Codex Evidence Pack of stages and models used, and a live URL or runnable release.

## Working rules
1. Work through one stage at a time. At the end of each, show what you did and how you verified it, then STOP and wait for me.
2. Before each stage, recommend a model and reasoning effort with a one-line reason, and wait for me to set it. Start cheap; escalate only after a recorded failure.
3. Never invent evidence, test results, user feedback, model names or dates. Write "not done" where it is not done.
4. Small commits with clear messages, one concern each. Never rewrite history.
5. No secrets in the repo.
6. Verify current stable versions, hosting free-tier limits and Codex features from official docs before relying on them.

## The problem
Something worked last week and doesn't now: home Wi-Fi drops, the inverter backup drains fast, bike mileage falls, the printer stops. Several things changed in between and people guess, change three things at once and learn nothing. Developers solve this with git bisect. Nobody at home has a commit log.

## The product
- **Thing**: something that can break (Wi-Fi, inverter, bike).
- **Change log**: a two-tap timeline of changes (new device, moved router, new petrol pump), with time, effort to undo, and whether it is reversible.
- **Checks**: "works" or "broken", timestamped.
- **Bisect**: finds suspects between the last good and first bad check, ranks them with probabilities, and proposes the next experiment.
- **Verdict**: likely cause, confidence, the evidence chain, and a shareable report for a repair person.

Safety: refuse to guide experiments for gas smell, sparking or burning, brake or steering faults, and medical symptoms. Tell the user to stop and get a professional.

## The engine (the core; pure C#, no AI, fully unit tested)
- Hypotheses: each suspect change, plus "none of the logged changes".
- Priors from category, recency and past verdicts for that thing.
- Bayesian update on every check, with a noise rate for intermittent faults and a delay window for slow effects.
- Unlike git, real changes can be undone independently: an experiment may undo several at once (group testing).
- Choose the experiment with the best expected information gain per unit of effort. Never propose undoing an irreversible change.
- Say "not enough evidence" rather than force a verdict. Flag when no single change explains the results.
- Benchmark: a seeded simulator with a hidden culprit, 1,000+ cases, comparing the engine with "undo the newest change first" and random order. Report steps and accuracy honestly, including where it loses.

## Stack
ASP.NET Core Web API (current LTS), Angular (current stable, standalone, PWA, mobile first), SQL Server / Azure SQL with EF Core. Clean, small monolith; no microservices. Anonymous device sessions, with each session's data isolated. A "Try the demo" button loads a seeded Wi-Fi case so a judge sees the whole loop in under two minutes without signing up.

## Stages (confirm these names against the workshop material)
| Stage | Deliverables | Suggested effort |
|---|---|---|
| 1 Understand | docs/problem.md, alternatives searched, 5 real user interview notes (I collect them) | medium |
| 2 Plan | spec, acceptance criteria, data model, engine maths, decision records, threat model | high |
| 3 Build | AGENTS.md first, then engine, API, UI in thin vertical slices | medium; high for engine |
| 4 Test | xUnit, property-based tests, Testcontainers integration tests, Playwright end to end, benchmark | medium |
| 5 Review | Codex /review on each PR, a separate security and accessibility pass, fixes linked to findings | high |
| 6 Document | README with demo GIF, architecture diagram, API docs, limitations | low |
| 7 Ship | GitHub Actions CI/CD, Azure deploy, health check, rollback note | medium |
| 8 Automate | scheduled dependency and test-health job, benchmark regression gate in CI, "check again" reminders | low to medium |

Models: start with the current general coding model at medium (check /model; at the time of writing GPT-6.2 Sol) and use the small model (GPT-6 Luna) for repetitive edits and docs.

## Codex capabilities (use each only where it earns its place)
- AGENTS.md at the root and one for the engine folder.
- Plan mode before Stage 3 and any large change.
- A repo skill "add-bisect-scenario" that adds a simulated case with tests.
- Subagents for independent test and security review.
- Code review on pull requests.
- An MCP server for browser verification of the UI.
- Non-interactive `codex exec` or a Codex automation for Stage 8. Tell me first if it needs paid API credits.

## Evidence pack
Keep docs/evidence/EVIDENCE_PACK.md from the first commit. One row per task: date, stage, Codex capability, model, effort, why that choice, prompt summary, commit or PR link, how verified, result, and whether I escalated or de-escalated. Include failures. Ask me to add screenshots.

## Start now
Do Stage 1 only. First ask me for my workshop date so we can set weekly milestones, leaving the last 5 days as buffer.
