# AGENTS.md

## Quick Start (Local)

- Prefer running via Aspire AppHost (service discovery + wiring): `aspire run` (uses `aspire.config.json`).
- Background start/stop:
  - `aspire start --non-interactive`
  - `aspire stop --non-interactive`

## Build / Test

- This repo uses a solution file `GiveAwayApp.slnx` (not `.sln`).
- Restore/build: `dotnet restore GiveAwayApp.slnx` then `dotnet build GiveAwayApp.slnx -c Debug`.
- `dotnet test GiveAwayApp.slnx` is currently a no-op (no test projects in the solution).

## Entrypoints / Wiring

- Aspire AppHost entrypoint is `GiveAwayApp.AppHost/AppHost.cs` (not `Program.cs`).
- AppHost composes:
  - `apiservice`: `GiveAwayApp.ApiService` (health check `/health`).
  - `webfrontend`: `GiveAwayApp.Web` (external HTTP endpoints, waits for `apiservice`).

## Service Discovery Gotcha

- `GiveAwayApp.Web` configures its API client with `client.BaseAddress = new("https+http://apiservice")`.
- If you run `GiveAwayApp.Web` outside the AppHost, `apiservice` will not resolve via service discovery.
  - For local dev, run via AppHost unless you also change that base address.

## Health Endpoints

- `MapDefaultEndpoints()` (from `GiveAwayApp.ServiceDefaults`) only maps `/health` and `/alive` in `Development`.
- AppHost health checks expect `/health`; keep that endpoint available in dev when changing middleware/routing.

## Where Cross-Cutting Defaults Live

- `GiveAwayApp.ServiceDefaults/Extensions.cs` is the shared place for:
  - service discovery + default HTTP client resilience
  - OpenTelemetry wiring
  - health endpoints mapping behavior

## Project Intent (Cost Constraints)

- When adding features, prefer:
  - SignalR for realtime updates.
  - in-memory storage (in-proc) instead of provisioning cloud databases/resources by default.

## Aspire HTTPS Quirk

- If Aspire HTTPS endpoints fail due to dev cert issues, `aspire doctor` may suggest:
  - `aspire certs clean`
  - `aspire certs trust`
