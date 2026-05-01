## 1. Domain + In-Memory Store

- [x] 1.1 Define domain models and event lifecycle (Draft/Open/Closed/Drawn/Published) in `GiveAwayApp.ApiService`
- [x] 1.2 Define repository interfaces for events/applications/draws with minimal methods needed by API
- [x] 1.3 Implement thread-safe in-memory repositories (per-event locking or equivalent)
- [x] 1.4 Add basic validation/invariants (winner count > 0, no apply when closed, no draw while open)

## 2. API Endpoints (ApiService)

- [x] 2.1 Replace/keep sample weather endpoints but add new `/api/events` endpoints (create/get/list/update)
- [x] 2.2 Add endpoints to open/close applications for an event
- [x] 2.3 Add endpoints to submit attendee application (with duplicate-prevention key)
- [x] 2.4 Add endpoints to run draw and fetch winners (idempotent draw)
- [x] 2.5 Add ProblemDetails responses for invalid transitions and validation failures

## 3. SignalR (ApiService)

- [x] 3.1 Add SignalR package references and register SignalR in ApiService
- [x] 3.2 Implement a hub for per-event subscriptions (join/leave event group)
- [x] 3.3 Emit hub messages on event state changes, application accepted, and draw completed

## 4. Blazor UI (Web)

- [x] 4.1 Remove/replace template pages with giveaway navigation (Home + Admin + Attendee)
- [x] 4.2 Create typed API client(s) in Web configured via service discovery (`https+http://apiservice`)
- [x] 4.3 Implement Admin pages: create/manage event, open/close applications, run draw, view winners
- [x] 4.4 Implement Attendee pages: view event, submit application, view status/winners
- [x] 4.5 Add SignalR client to Web and update UI reactively from hub messages

## 5. Aspire Wiring + Deployment Readiness

- [x] 5.1 Ensure AppHost still composes `apiservice` and `webfrontend` with health checks and `WaitFor`
- [x] 5.2 Ensure health endpoints remain available in Development (`MapDefaultEndpoints`) to satisfy AppHost health checks
- [x] 5.3 Verify no hardcoded ports/URLs/secrets were introduced (config via environment/user-secrets/Aspire)
- [x] 5.4 Validate local run: `aspire run` and confirm Web can call API and receive SignalR updates
- [x] 5.5 Add minimal deployment notes/config so `aspire deploy` can run (no new cloud resources by default)
