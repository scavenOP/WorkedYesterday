# Release and recovery

[Public app](https://workedyesterday-scavenop.azurewebsites.net) · [Release workflow](../.github/workflows/ship.yml) · [Run history](https://github.com/scavenOP/WorkedYesterday/actions/workflows/ship.yml)

## Release path

Pull requests build the Angular production bundle, run .NET tests with SQL Server Testcontainers and exercise the browser against a disposable SQL Server. The Linux runner packages the API and static shell together as release.zip. Inspect the release artifact before deployment. Only a successful main build can enter the deployment job. The main-only GitHub OIDC identity has Website Contributor access scoped to this web app. No publish profile is required.

The Azure resources are in rg-workedyesterday-demo in Central India. App Service runs .NET 10 on Linux F1. Its system identity connects to Journal on wy-scavenop-db using Entra authentication. Keep the SQL firewall aligned with the app's outbound addresses. Use the Azure portal to inspect configuration without copying secrets into logs.

## Verify

- GET [/health/live](https://workedyesterday-scavenop.azurewebsites.net/health/live) should return 200 with status live.
- GET [/health/ready](https://workedyesterday-scavenop.azurewebsites.net/health/ready) reads the case table and should return 200 with status ready. A failed query returns 503. Schema initialization happens at startup, so a startup failure can prevent both probes.
- From the repository root, after installing tests/browser dependencies, run `node tests/browser/live-smoke.cjs` with Chrome installed. This explicitly opens a fresh profile and removes the simulated case after checking its report.

Allow time for a cold start. Avoid continuous polling. [F1 quotas](https://learn.microsoft.com/en-us/azure/azure-resource-manager/management/azure-subscription-service-limits#azure-app-service-limits) include 60 CPU minutes per day. Inspect plan usages before retrying deployments after a 403 or 503. If a worker stop quota is exhausted, wait for the reported UTC reset. Check filtered application logs before another restart. [Azure SQL free limits](https://learn.microsoft.com/en-us/azure/azure-sql/database/free-offer) include 100,000 vCore seconds per month. AutoPause at the monthly limit makes the database unavailable until reset. Keep paid overages disabled.

## Rollback

1. Stop further deployments. Identify the last successful main run with a verified demo. Record the failed and known-good SHAs. Confirm the previous app can read the current schema. The ZIP contains no database backup.
2. Download the release artifact from that run within its 14-day retention period. Extract the outer GitHub artifact if needed. The deployment ZIP must have Api.dll and wwwroot/index.html at its root. If no known-good build exists, stop and fix forward.
3. In the correct Azure subscription, run `az webapp deploy -g rg-workedyesterday-demo -n workedyesterday-scavenop --type zip --src-path release.zip`. Do not change the SKU or reset SQL data.
4. Verify both probes, then check the demo in a fresh profile. Refresh existing clients to pick up the service worker update. Record the outcome. Revert the faulty change through a reviewed PR before resuming releases.

A rollback drill is pending. There is no deployment slot or guaranteed uptime.
