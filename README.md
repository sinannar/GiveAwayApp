# GiveAwayApp

Short-lived giveaway application for meetups and workshops. Attendees join events from a browser portal and watch winners appear live as draws complete. No accounts, no database — everything resets when the server restarts.

## Screenshots

**Attendee portal — sign-in**

![Attendee portal sign-in](docs/screenshots/attendee-portal.png)

**Admin portal — password gate**

![Admin portal login](docs/screenshots/admin-login.png)

**Admin portal — event management**

![Admin portal dashboard](docs/screenshots/admin-dashboard.png)

## Architecture

Two services orchestrated by [.NET Aspire](https://aspire.dev/):

```
GiveAwayApp.AppHost          ← Aspire orchestrator (AppHost.cs, not Program.cs)
├── apiservice               ← GiveAwayApp.ApiService
│   ├── Minimal API          /api/events/*
│   ├── SignalR hub          /hubs/giveaway
│   └── InMemoryGiveawayStore  (all state, in-process)
└── webfrontend              ← GiveAwayApp.Web
    ├── Blazor Server        /        attendee portal
    └── Blazor Server        /admin   password-gated admin portal
```

`GiveAwayApp.ServiceDefaults` is a shared library providing OpenTelemetry, service discovery, HTTP resilience, and health check registration to both services.

### Giveaway event lifecycle

```
Draft → Open ↔ Closed → Drawn → Published
```

State transitions are enforced in `InMemoryGiveawayStore` and return HTTP 409 on invalid transitions.

### Realtime updates

The API broadcasts `EventChanged` messages over SignalR to per-event groups. The Blazor frontend subscribes via `GiveawayHubClient` and refreshes state without polling.

## Run locally

**Prerequisites:** [.NET Aspire CLI](https://aspire.dev/) and .NET 9 SDK.

```bash
aspire run
```

This starts both services with Aspire handling service discovery and wiring. The Aspire dashboard URL is printed to the terminal.

Background mode:

```bash
aspire start --non-interactive   # start
aspire stop --non-interactive    # stop
```

If HTTPS endpoints fail due to dev cert issues:

```bash
aspire certs clean
aspire certs trust
```

> **Note:** Do not run `GiveAwayApp.Web` standalone — its API client uses `https+http://apiservice`, which only resolves inside the Aspire AppHost.

## Build & test

```bash
dotnet restore GiveAwayApp.slnx
dotnet build GiveAwayApp.slnx -c Debug
dotnet test GiveAwayApp.slnx      # no-op — no test projects yet
```

The solution file uses the `.slnx` format (not `.sln`).

## Portal behavior

- **`/`** — Attendee portal. Attendees sign in once per browser session (name + email), join open events, and watch winners update live.
- **`/admin`** — Admin portal. Password-gated, not linked from the attendee portal. Manages the full event lifecycle: create → open → close → draw → publish.
- Admin password is set via `Admin:Password` in configuration (default: `4dm!n`). Override via `appsettings.json` or environment variable.
- All attendee state (profile, joined events, admin auth) is stored in browser `sessionStorage` — it clears when the tab closes.

## Contributing

This project is built with:

- **[.NET Aspire](https://aspire.dev/)** — local orchestration, service discovery, and observability.
- **[OpenSpec](https://openspec.dev/)** + **[OpenCode](https://opencode.ai/)** — AI-assisted spec-driven development workflow.
- **[GitHub Copilot](https://github.com/features/copilot)** / **[GitHub Copilot CLI](https://github.com/features/copilot/cli/)** — AI assistance in the editor and terminal.

### Making changes with OpenSpec

This repo uses an OpenSpec spec-driven workflow. The active commands are `propose`, `apply`, and `archive`:

1. **Propose** — describe the change and generate a proposal + task breakdown:
   ```
   openspec propose
   ```

2. **Apply** — implement the tasks from the proposal:
   ```
   openspec apply
   ```

3. **Archive** — once implementation is complete and verified, archive the change (moves it to `openspec/changes/archive/`):
   ```
   openspec archive
   ```

Active changes live in `openspec/changes/`. Specs live in `openspec/specs/`. The config is at `openspec/config.yaml`.

### Design principles

- Prefer **SignalR** for realtime updates over polling.
- Keep storage **in-memory** — this app is intentionally ephemeral for short-lived event sessions. Avoid provisioning cloud databases or caches.
- Cross-cutting concerns (OTel, health, resilience) belong in `GiveAwayApp.ServiceDefaults/Extensions.cs`.
- Health endpoints (`/health`, `/alive`) are only mapped in `Development` — keep them available when changing middleware.

## Future plans

- **Azure deployment** — The app avoids hardcoded environment values and keeps Aspire service discovery in place, making it ready for `aspire deploy` targeting Azure Container Apps or similar.
- **Dev tunnels** — Expose the local Aspire setup via [dev tunnels](https://learn.microsoft.com/azure/developer/dev-tunnels/) so remote attendees can join without a full deployment.
