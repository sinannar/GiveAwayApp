# GiveAwayApp — Copilot Instructions

## Build & Run

```bash
# Preferred: run all services via Aspire (handles wiring + service discovery)
aspire run

# Background mode
aspire start --non-interactive
aspire stop --non-interactive

# Build only
dotnet restore GiveAwayApp.slnx
dotnet build GiveAwayApp.slnx -c Debug

# Tests (no-op — no test projects currently)
dotnet test GiveAwayApp.slnx
```

The solution file is `GiveAwayApp.slnx` (`.slnx`, not `.sln`).

## Architecture

Two services orchestrated by `GiveAwayApp.AppHost/AppHost.cs` (the Aspire entrypoint — not `Program.cs`):

- **`apiservice`** (`GiveAwayApp.ApiService`) — Minimal API + SignalR hub + all in-memory storage. No database.
- **`webfrontend`** (`GiveAwayApp.Web`) — Blazor Server (interactive server render mode). Attendee portal at `/`, admin portal at `/admin`. Waits for `apiservice` to be healthy before starting.

**`GiveAwayApp.ServiceDefaults`** is the shared library for OpenTelemetry, service discovery, HTTP resilience, and health check registration. Every service calls `builder.AddServiceDefaults()`.

### Request flow

```
Browser → webfrontend (Blazor Server)
             ├── GiveawayApiClient (HttpClient) → apiservice REST /api/events/*
             └── GiveawayHubClient (SignalR)    → apiservice hub /hubs/giveaway
```

The Blazor frontend never accesses storage directly — all reads and writes go through the API client or hub client.

### In-memory store

`InMemoryGiveawayStore` is the single `sealed class` that implements all three repository interfaces (`IGiveawayEventRepository`, `IApplicationRepository`, `IDrawRepository`). It is registered as a singleton with interface aliasing:

```csharp
builder.Services.AddSingleton<InMemoryGiveawayStore>();
builder.Services.AddSingleton<IGiveawayEventRepository>(sp => sp.GetRequiredService<InMemoryGiveawayStore>());
// etc.
```

All state is lost on restart — by design for short-lived event sessions.

### Giveaway event lifecycle

```
Draft → Open ↔ Closed → Drawn → Published
```

State transitions are enforced inside `InMemoryGiveawayStore` and surface as `GiveawayOperationException` (carries an HTTP status code). Endpoints catch this with the private `ToProblem()` helper and return a `ProblemDetails` response.

## Key Conventions

### DTOs are not shared between projects

Domain types live in `GiveAwayApp.ApiService/Giveaway/GiveawayDomain.cs`. The Web project has its own parallel `*Dto` records in `GiveawayApiClient.cs` — they are intentionally duplicated, not referenced from the API project.

### Endpoint registration via extension methods

API endpoints are registered with `app.MapGiveawayEndpoints()` (defined in `GiveawayEndpoints.cs`). Add new route groups the same way: a `Map*Endpoints()` extension on `IEndpointRouteBuilder`.

### SignalR realtime updates

The hub (`/hubs/giveaway`) broadcasts `EventChanged` messages to per-event groups named `event:{eventId:N}`. After any state-mutating operation, `InMemoryGiveawayStore` calls `IGiveawayNotifier.NotifyChangeAsync()`, which fans out to all connected clients in that group. Use `GiveawayChangeTypes` constants for change type strings.

`GiveawayHubClient` (in `GiveAwayApp.Web`) resolves the hub URL by reading the Aspire service-discovery config (`Services:apiservice:{scheme}`) — it does **not** use the `GiveawayApiClient`'s `HttpClient` base address.

### Session state (Web)

`ISessionStateStore` / `BrowserSessionStateStore` persists attendee profile, joined event IDs, and admin auth state in the **browser's `sessionStorage`** (key: `giveaway.portal.session`) via JS interop. Accessing it during Blazor prerender silently no-ops.

### Admin portal

`/admin` is password-gated. The password is read from `Admin:Password` configuration (default: `4dm!n`, defined in `AdminOptions`). It is intentionally not linked from the attendee portal.

### Health endpoints

`MapDefaultEndpoints()` (in `ServiceDefaults`) only maps `/health` and `/alive` in the `Development` environment. Keep `/health` accessible when modifying middleware/routing, as AppHost health checks depend on it.

### Service discovery gotcha

`GiveAwayApp.Web` sets its API base address to `https+http://apiservice`. Running `GiveAwayApp.Web` standalone (outside the AppHost) will fail to resolve this address. Always run via the AppHost for local development.

### Adding features

- Prefer **SignalR** for realtime updates over polling.
- Prefer **in-memory** storage over provisioning cloud resources (databases, caches, queues).
- Cross-cutting concerns (OTel, health, resilience) belong in `GiveAwayApp.ServiceDefaults/Extensions.cs`.
