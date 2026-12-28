# WorkedYesterday | Stage 2 plan

**Goal** — Help someone who remembers several changes choose one useful, reversible experiment and explain what they learned. The first demo covers home Wi-Fi. The [five interview summaries](../interviews.md) exercise edge cases. Demand and willingness to log changes remain unverified.

## Walkthrough and scope

1. Open a mobile-first page. Choose **Try the demo** or create a private Thing. The demo copies a fictional timeline into a separate Thing in the current session. It never changes a real device.
2. Choose a repeatable check such as “Does the same page load on this laptop?” Log Works or Broken with local time. From a Thing, tap a preset change and confirm its time, reversibility and undo effort. Edit defaults if needed. Allow backfilling and unknown dates.
3. Start a case from a failure. Complete the safety screen before any suggestion. Show the last comparable success, first failure, intervening changes and the possibility that the cause is missing. A missing baseline prompts for history. Never invent an earlier success.
4. Explain the proposed test in everyday language, including what to keep constant, effort, wait time and what either outcome would mean. A person may decline, mark an action unavailable, report exactly what they changed or stop for help. Show pending interventions after reload. Only record actual outcomes.
5. Show updated probabilities and the evidence behind them. Let the person close unresolved, accept a likely cause or separately record independent confirmation. Preview a plain-text report, redact details and copy it explicitly. Include times, checks, actions taken, uncertainty and unanswered questions. No public report URL.
6. Demo path under two minutes is a target. Use a known good website check, then a paused-or-running backup upload and a router relocation before a failure. Seed the upload as the hidden cause. Simulate pausing the upload and two spaced successful observations with a virtual clock. Show the report. Clearly label every simulated result and allow reset.

The app has no device control, repair tutorials, automatic diagnosis from text, accounts or cross-device sync. The installable PWA caches only its shell. Network loss disables writes with a visible retry path.

## Planning documents

- [Acceptance criteria](acceptance.md)
- [Storage and API boundaries](data.md)
- [Inference and benchmark protocol](engine.md)
- [Architecture decisions](decisions.md)
- [Threat model](threats.md)

## Build order after approval

Start Stage 3 with root and engine AGENTS.md files and Plan mode. Build a pure C# replay of the Wi-Fi example, then a session-scoped API and minimal Angular demo through report export. Extend to manual logging, safety screening, history corrections and deletion before enabling real cases. Verify safety and isolation before any public exposure. Revisit the scope after observing people use the demo.
