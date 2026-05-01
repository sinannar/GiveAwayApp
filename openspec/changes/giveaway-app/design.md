## Context

This repo is the default Aspire starter: an AppHost composing a .NET minimal API service (`GiveAwayApp.ApiService`) and a Blazor Server front end (`GiveAwayApp.Web`), with shared cross-cutting defaults in `GiveAwayApp.ServiceDefaults`.

Key constraints for this change:

- Run locally via Aspire AppHost so service discovery (`https+http://apiservice`) and HTTP client resilience are active.
- Keep persistence in-proc (in-memory) to avoid provisioning cloud data stores by default.
- Use SignalR for realtime updates.
- Avoid hardcoding environment-specific values; configuration should come from environment/user-secrets/Aspire wiring.
- Be deployable with `aspire deploy` (Aspire CLI).

## Goals / Non-Goals

**Goals:**

- Provide end-to-end giveaway workflows for short-lived meetup/workshop events:
  - Admin: create/manage an event, open/close applications, run a draw, publish winners.
  - Attendee: view event, submit application while open, view draw status and winners.
- Realtime UI updates (SignalR) for application count, state transitions, and winners.
- Keep the solution as two services (API + Web) managed by AppHost; no additional resources by default.
- Structure code so the in-memory store can be swapped later with minimal surface area changes.

**Non-Goals:**

- Long-term persistence, migrations, or any managed database provisioning.
- Complex identity/auth (Entra/OIDC). If admin access is required later, add it as a separate capability.
- Email/SMS integrations.
- Multi-tenant management beyond basic “multiple events” support.

## Decisions

1. **Service split stays API + Web**
   - Decision: Keep domain logic and persistence in `GiveAwayApp.ApiService`; keep `GiveAwayApp.Web` as UI that calls the API.
   - Why: Matches Aspire template and preserves service discovery/resilience setup.
   - Alternatives:
     - Put everything in the Blazor app: would bypass API/service-discovery patterns and complicate future scaling.

2. **Persistence: in-memory repository with explicit interface**
   - Decision: Define small repository interfaces (events/applications/draws) with an in-memory implementation using thread-safe collections.
   - Why: Meets cost constraint and keeps swap-out path clear.
   - Alternatives:
     - EF Core InMemory provider: acceptable but introduces ORM conventions and query behaviors that differ from real DBs.
     - SQLite file DB: still local but adds file + migration complexity and is unnecessary for short-lived usage.

3. **API shape: minimal HTTP endpoints + DTOs; keep Web’s typed HttpClient**
   - Decision: Add endpoints under `/api/...` for event CRUD-lite, application submission, and draw operations; Web uses typed HttpClients configured with `https+http://apiservice`.
   - Why: Consistent with existing pattern (`WeatherApiClient`) and keeps resiliency and service discovery intact.
   - Alternatives:
     - gRPC: more setup, less approachable for workshop/demo.

4. **Realtime: one SignalR hub in ApiService**
   - Decision: Host SignalR hub in `GiveAwayApp.ApiService`; Web connects to it via service discovery.
   - Why: Single source of truth for state changes; avoids duplicating event state in Web.
   - Alternatives:
     - SignalR hosted in Web: would require Web to proxy/duplicate domain events and breaks clean service boundaries.

5. **Domain model: explicit event lifecycle + deterministic draw rules**
   - Decision: Model event state transitions (Draft -> Open -> Closed -> Drawn/Published) and enforce invariants in API service.
   - Why: Prevents race conditions and “draw while open” type bugs.
   - Alternatives:
     - Implicit state from timestamps only: simpler but prone to edge cases and harder to explain.

6. **Configuration: no hardcoded URLs/secrets; Aspire drives endpoints**
   - Decision: Keep BaseAddress as `https+http://apiservice` for internal calls; avoid embedding localhost ports or Azure resource names.
   - Why: Works both in AppHost local and in Aspire deployment.
   - Alternatives:
     - Set explicit URLs in appsettings: brittle across environments.

## Risks / Trade-offs

- **[In-memory data loss on restart]** → Accept for short-lived events; make this explicit in UI (banner) and keep data model simple to export later if needed.
- **[Concurrent actions (multiple admins) can race]** → Centralize transitions in API, lock per-event operations where needed, and emit hub events after commits.
- **[SignalR connectivity issues behind proxies]** → Rely on defaults (WebSockets fallback) and keep hub endpoints simple; test via AppHost.
- **[Deployability with `aspire deploy`]** → Avoid adding resources that require manual Azure configuration; keep config through environment/user-secrets.
