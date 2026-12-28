# Data model and API

Use SQL Server with EF Core. Every row has a UUID primary key, an owning SessionId (except DeviceSession), and a server creation time in UTC. Every child has a composite foreign key including the owner and parent ID, backed by a matching unique key. Include ThingId on case descendants so links cannot cross Things. Never bind owner IDs from request bodies.

| Entity | Main fields and constraints |
|---|---|
| DeviceSession | Unique token digest, expiresUtc, lastSeenUtc. Raw cookie never stored. |
| Thing | Label (80 characters), category, isDemo, rowversion. One session has many Things. |
| Incident | ThingId, check definition (160 characters), safety status and reason code, noise preset, state, model version, frozen prior inputs, rowversion. One open case per Thing. |
| Event | ThingId, optional IncidentId, kind, occurredUtc nullable, offset minutes, sequence, supersedesId, requestId. Unique per session and requestId. Order known times by UTC then confirmed sequence. |
| Change | EventId unique, category, preset, label, reversibility (yes/no/unknown), effort minutes, delay minutes, eligibility. Require positive effort for eligible actions. |
| Check | EventId unique, check definition, Works/Broken, optional ExperimentId, maturity flag. A baseline may predate the incident. |
| Experiment | IncidentId, proposed time, score, earliest recheck, state (proposed, declined, applied, observed, cancelled). At most one pending per incident. |
| ExperimentChange | ExperimentId, ChangeId, proposed flag, actual action (none/undo/restore), action EventId. Unique pair. Preserve deviations. |
| Verdict | IncidentId, revision, input event watermark, model version, posterior snapshot including none, reason, optional leading ChangeId, confirmation source and time. Unique incident and revision. |

A Thing owns changes and checks even before a case exists. Anchor on the opening failure and its preceding comparable success. Store those check IDs on Incident once established. Replay active event revisions on correction. Invalidate pending suggestions and recompute affected verdicts in one transaction. Retain past snapshots for explanation until deletion. Freeze prior counts at opening so replay never learns from its own outcome. Exclude demos from all real history.

Index events by owner, Thing and occurrence time, incidents by owner and state, sessions by expiry. Reject cycles in corrections, future manual times and impossible action sequences. Store unknown time explicitly. Enforce same-scope links for changes, checks and experiments, including at database level. Use transactional child-first deletion to avoid multiple SQL cascade paths.

## HTTP surface under /api

- POST /sessions establishes the cookie and returns an anti-forgery token. DELETE /session clears the current session and its data.
- GET or POST /things lists or creates Things. POST /demo creates the isolated sample. DELETE /things/{id} removes a Thing.
- POST /things/{id}/changes and /checks append events. POST /things/{id}/incidents opens a case against a broken check. POST /things/{id}/corrections supersedes an event.
- GET /incidents/{id} returns the timeline, ranked hypotheses, safety state and current suggestion. POST /incidents/{id}/screen records structured answers. POST /incidents/{id}/experiments records an accepted or declined proposal. POST /experiments/{id}/actions records actual changes. A linked check triggers replay.
- POST /incidents/{id}/close records resolution or handoff. GET /incidents/{id}/report returns a private draft.

Return 201 for creation, 200 for reads and replay results, 204 for deletion, 400 for invalid input, 401 for an expired session, 403 for anti-forgery failure, 404 outside ownership, 409 for stale or blocked transitions and 429 for throttling. Require a unique request key for mutations and a version precondition for updates. Replays of identical requests return the saved result, conflicting reuse returns 409. Store request receipts scoped to session with payload digest and result reference, purged on deletion.
