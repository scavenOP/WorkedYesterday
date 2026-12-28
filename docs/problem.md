# WorkedYesterday | Stage 1 · Understand

**Who needs this?** A household member who gets asked to fix something that used to work, even when someone else made the changes. Home Wi-Fi is the first case to investigate.

**What do they need to decide?** “What can I safely try next, and what will the result tell me?” If the fault returns, they need to know what was already tried and what to tell a technician.

## A Wi-Fi incident to test in interviews

This is a fictional example. No participant has reported it.

On Monday a video call worked from the back room. On Tuesday someone moved the router. On Wednesday a laptop began uploading photos. On Thursday calls started dropping. The household pauses uploads, moves the router back and restarts it. The next call works. Which action helped? Would the call have worked anyway?

One useful next step before making all three changes would have been to pause the upload and repeat a comparable call from the same room. A successful call would give a clue. An intermittent fault could still return. A failed call would leave the router move and unrelated causes in play. The report should preserve that uncertainty.

## What we need to learn

- Can people reconstruct a last good check, first failure and relevant changes after the fact? If they rarely record routine changes, a timeline that starts only after a failure may be more useful.
- Do multiple plausible causes actually make the next decision hard? If most incidents have one obvious fix, a checklist may be enough.
- Can people repeat the same check and safely reverse anything? If they cannot, the handoff to a technician may be the main benefit.
- Would they spend time recording an outcome even after service returns? Missing outcomes could make the next recommendation misleading.

## Alternatives researched on 28 December 2026

These comparisons use published documentation. Hands-on trials are not done. The gaps below are questions for interviews, not claims of market uniqueness.

| Alternative | What it already offers | What remains for the household to decide |
|---|---|---|
| [Google Nest Wifi troubleshooting](https://support.google.com/googlehome/answer/6246489) | Placement guidance, mesh tests and suggested fixes for slow connections | Which recent household change to investigate first and how to compare outcomes across attempts |
| [Home Assistant Activity](https://www.home-assistant.io/integrations/logbook) | A chronological record of changes and actions in a connected home | How to include events outside the system and choose a useful reversible test |
| [Git bisect](https://git-scm.com/docs/git-bisect.html) | Uses good and bad revisions to narrow a software regression | How to proceed when past household states cannot be restored and the same test can give different answers |
| Paper or shared notes (baseline) | A place to write down changes and results with little setup | Whether to try the cheapest reversal, the newest change or another check |

The proposed advantage is helping people choose a low-effort test that distinguishes plausible explanations, including an unlogged cause. Compare that with asking people to keep notes and undo the newest change first. Whether the extra guidance helps is unverified.

## Boundaries

Never propose reversing an irreversible change. For gas smells, sparking, burning, brake or steering faults, or medical symptoms, stop troubleshooting and direct the person to a qualified professional. Do not suggest experiments in these cases. When the observations conflict, say so. Allow “not enough evidence” as an outcome.

## Fieldwork

The [five interview summaries](interviews.md) point to two different needs. P01 and P04 had several plausible explanations to sort through. P03 needed to know when to stop, and P05 thought a phone call would have been enough. Start with the last remembered success and whatever records are available. Offer a handoff even when there is too little history to rank causes.

## Provisional milestones

The [GeeksforGeeks activation guide, page 1](https://media.geeksforgeeks.org/auth-dashboard-uploads/main.pdf#page=1) confirms a solo one-month challenge. The stage names come from the [build brief](../WorkedYesterday_BUILD_PROMPT.md). Confirmation against the workshop slides and the official submission cutoff is pending.

For planning, count the workshop on 28 December 2026 as day one and use a conservative 30-day window through 26 January 2027. Adjust to the official cutoff when available, preserving the final five days.

| Dates | Target |
|---|---|
| 28 Dec – 3 Jan | 1 Understand, including five interviews. After sign-off, 2 Plan. |
| 4–10 Jan | 3 Build through a working Wi-Fi demo |
| 11–17 Jan | 4 Test, including the benchmark, then 5 Review |
| 18–21 Jan | 6 Document, 7 Ship, 8 Automate and check submission evidence |
| 22–26 Jan | Five-day buffer for fixes and submission issues |

Each stage requires a separate model and effort decision before work starts.
