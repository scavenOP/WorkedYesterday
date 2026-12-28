# Acceptance criteria

All checks are planned. Implementation and test execution are not done. P identifiers link to the [interview summaries] that inspired these tests(../interviews.md).

| ID | Given and when | Observable result | Verification |
|---|---|---|---|
| A01 | Fresh mobile browser selects Try the demo and follows the suggested path | No sign-up. Labelled simulated report in under 120 seconds. Reset leaves manual data intact. | Timed Playwright run and observed walkthrough |
| A02 | From an existing Thing, select a preset and confirm | Two taps create one change with visible defaults. Retrying the same request creates no duplicate. | UI and integration |
| A03 | Backfill a good check, two changes and a failure in reverse order | Same ranking as chronological entry. Exclude changes after failure. Unknown times and ties prompt clarification. | Replay property tests |
| A04 | A failure has no comparable good baseline, or no logged suspect (P02, P03) | Ask for missing evidence or show the unlogged possibility. No fabricated probability for a named cause. | Unit and UI |
| A05 | Report gas smell, sparking, burning, brake or steering trouble, medical symptoms, repeated breaker trips or uncertain safety | Stop and direct to a qualified professional. No experiment from UI, direct API, stale suggestion or report. | Parameterized API and UI tests |
| A06 | A candidate is irreversible, unsafe, declined or of unknown reversibility (P04) | It never appears in an undo set. If all are blocked, offer a handoff. | Property tests |
| A07 | Use the numeric fixture in [engine.md](engine.md) and record Works | Select A, show 85.7% for A, retain the other possibilities and wait for corroboration. | xUnit within 0.0001 |
| A08 | Two changes are undone together (P01), or only one of two suggested actions is performed | Use the actual set. Never treat joint recovery as separate successful trials. | Replay and API |
| A09 | Repeat a check too early or log contradictory independent results | Early observations do not count as independent confirmation. Incompatible patterns suppress a verdict. | Unit |
| A10 | Close unresolved without experimenting (P05) | Preview includes known history, uncertainty and omissions. Only explicit copy exports it. | UI |
| A11 | Session B uses session A's identifiers to list, change, export or delete records | No data disclosure or mutation. Unknown and foreign IDs return the same 404. | SQL Server integration |
| A12 | Reload mid-test, submit conflicting edits from two tabs, then delete the session | Recover pending state, reject stale write with 409 and erase only that session's records. | Integration and UI |
| A13 | At 360 CSS pixels or by keyboard with screen reader, complete the demo | No horizontal scrolling, visible focus, labelled controls, announced outcomes and text beyond colour. | Browser and manual accessibility review |
| A14 | Disconnect after installation and reopen | Shell loads, displays offline status and exposes no cached case data. Reconnect and retry once. | Browser |
| A15 | Run the fixed benchmark twice | Identical cases and results, all three strategies reported, including abstentions and losses. | Stage 4 benchmark |
| A16 | Correct a historical change after a verdict | Replay replaces stale results, retains correction history and excludes superseded evidence from priors. | Integration |
