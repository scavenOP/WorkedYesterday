# Threat model

Protect household timelines, session credentials, report contents and people following suggestions. Treat browsers, submitted IDs, free text, imported history and shared devices as untrusted. Requests cross HTTPS into the API, then a scoped persistence layer. Clipboard export leaves application control. No third-party analytics or public reports are planned.

| Threat | Planned control | Negative test |
|---|---|---|
| Cross-session access or mixed child IDs | Derive owner only from the validated cookie. Scope every query and enforce composite keys. | Swap Thing, event, experiment and report IDs between two sessions, including nested writes. |
| Session theft or fixation | Issue a fresh 256-bit random opaque token. Store only its digest. Use a Secure, HttpOnly, SameSite=Strict host-only cookie at path /. Reject unknown tokens. Expire after 30 days idle and purge expired data daily. | Replay expired, forged and deleted cookies. Check logs for raw tokens. |
| Cross-site mutation | Same-origin only, anti-forgery token in a custom header, JSON mutations and origin checks including session bootstrap. GET has no domain side effects. | Submit cross-origin forms and missing or invalid tokens. |
| Script or query injection | Render labels as text, use parameterized EF queries, restrict input lengths and enforce a restrictive content security policy. | Save markup and SQL-like strings and inspect timeline and report. |
| Disclosure through caches, logs or export | API responses use no-store. Exclude API from service worker. Log request IDs and reason codes only. Warn about shared devices, offer deletion and require export preview. | Go offline after deletion, inspect caches, logs and copied text. |
| Unsafe suggestion or stale proposal | Block missing, uncertain or flagged screening on the server. Recheck at proposal and action time. Invalidate on edits. Free text cannot authorize experiments. | Exercise every A05 hazard and replay a previously valid action. |
| Resource abuse or data corruption | Rate-limit session creation and mutations, cap request size at 32 KiB and case history at 500 events. Bound search, use transactions and version checks. | Flood requests, send oversized input and race retries. Expect 429, 413 or 409 as appropriate. |

Use managed identity where available and external secret storage. No credentials in source, fixtures, logs or screenshots. Residual risks include a stolen active cookie, inaccurate hazard answers, correlated noisy checks and copies made after export. Require a separate Stage 5 review. No security tests have run.

Design references include OWASP guidance on [session management](https://cheatsheetseries.owasp.org/cheatsheets/Session_Management_Cheat_Sheet.html), [object authorization](https://cheatsheetseries.owasp.org/cheatsheets/Insecure_Direct_Object_Reference_Prevention_Cheat_Sheet.html) and [CSRF prevention](https://cheatsheetseries.owasp.org/cheatsheets/Cross-Site_Request_Forgery_Prevention_Cheat_Sheet.html).
