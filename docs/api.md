# WorkedYesterday HTTP API

The running [ASP.NET Core host](../src/Api/Program.cs) exposes two same-origin POST endpoints. Both require the X-Journal header set to 1. Preserve cookies between requests. A supplied Origin must match the request scheme and host.

| Route | Input | Success |
|---|---|---|
| POST /api/session | Empty body | 200 with an array of case summaries (id, name, demo), cookies and an X-WY-CSRF response header |
| POST /api/case | JSON command and X-WY-CSRF from bootstrap | 200 with a case view, or an empty body after erase |

## Replay the demo

Run this PowerShell example against the [local app](../README.md). It creates a fresh cookie jar and deletes only the demo it creates. The report preview is a browser feature.

```powershell
$root = 'http://localhost:5163/api'
$headers = @{ 'X-Journal' = '1' }
$session = Invoke-WebRequest "$root/session" -UseBasicParsing -Method Post -Headers $headers -SessionVariable jar
$headers['X-WY-CSRF'] = [string]($session.Headers['X-WY-CSRF'] | Select-Object -First 1)
$id = [guid]::NewGuid()
function Invoke-WorkedYesterdayCommand($command) {
    Invoke-RestMethod "$root/case" -Method Post -WebSession $jar -Headers $headers -ContentType 'application/json' -Body ($command | ConvertTo-Json -Compress)
}
$case = Invoke-WorkedYesterdayCommand @{op='demo'; id=$id}
$case = Invoke-WorkedYesterdayCommand @{op='undo'; id=$id; version=$case.version; ids=@($case.plan.next)}
foreach ($step in 1..2) {
    $case = Invoke-WorkedYesterdayCommand @{op='check'; id=$id; version=$case.version}
}
$case.plan | ConvertTo-Json -Depth 5
Invoke-WorkedYesterdayCommand @{op='delete'; id=$id; version=$case.version} | Out-Null
```

The expected winner is change 2, the backup upload. The demo calculates its own results. A real check requires a user observation.

## Commands

Use a fresh nonempty UUID for creation. For existing cases send the case id and, except for read, its latest version. Use ISO 8601 timestamps with an explicit offset. A successful write advances the version.

| op | Additional fields and behavior |
|---|---|
| create | name (1–80 characters), kind (Wi-Fi, Printer or Other), optional intermittent boolean. Starts with safety screening. |
| demo | Creates a separate simulated Wi-Fi case. |
| read | Reloads the current case and recalculates the plan. |
| safe / stop | Record the screening decision. Use stop for any hazard or uncertainty. A blocked case cannot resume. |
| change | name, at, minutes (1–120), reversible boolean, optional preset and optional kind set to slow. Omitting at means unknown time. |
| time | ids containing one change ID and a corrected at. |
| undo / decline | ids containing the actual subset reversed or declined from plan.next. Only report actions already performed. |
| check | works boolean and optional at, defaulting to server time. |
| confirm / close | Record independent confirmation of an existing winner or close without requiring a verdict. |
| delete / erase | Delete one case or remove the entire current session and its cases. Erase does not require a case ID or version. |

Eligible preset pairs are upload with Backup upload started, stream with Video stream started (both Wi-Fi), and queue with Print queue paused (Printer). The server requires a matching label and explicit reversibility. Other labels are history only.

## Responses and errors

The case view includes id, version, screen, changes, checks and plan. Ranking ID 0 represents an unlogged cause. An empty next list can mean waiting, rechecking, a safety stop or insufficient evidence. Inspect status, waitUntil, recheck, conflict and winner.

| Status | Handling |
|---|---|
| 400 | Check JSON, creation ID, name and category. |
| 401 | Missing or expired device session. Bootstrap again. |
| 403 | Check request origin, custom header, cookies and antiforgery token. |
| 404 | Case missing or outside this session. |
| 409 | Stale version, blocked action or invalid transition. Reload and reassess before retrying. |
| 413 / 429 | Respect the 32 KiB body limit and request rate limit. |

Responses are private to the session. Never copy cookie values or antiforgery tokens into evidence or logs.
