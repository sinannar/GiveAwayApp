## Why

Turn the default Aspire template into a purpose-built, short-lived giveaway app for meetups/workshops, with a Blazor front end and a .NET API that can be run locally via Aspire and deployed to Azure.

## What Changes

- Replace sample weather/counter pages with giveaway workflows: create events, publish an event, accept attendee applications, and run a randomized draw to pick winners.
- Add realtime updates via SignalR so attendees can see state changes (open/closed, draw started/completed, winners announced) without refresh.
- Add in-memory persistence for events/applicants/draws (no cloud DB by default), with clear boundaries so persistence can be swapped later.
- Keep Aspire-native wiring: service discovery (`https+http://apiservice`) and resilient HTTP client defaults from `GiveAwayApp.ServiceDefaults`.
- Ensure the app can be deployed using `aspire deploy` (no hardcoded local URLs/secrets; configuration comes from environment/user-secrets/Aspire).

## Capabilities

### New Capabilities
- `events-admin`: Manage giveaway events (create/edit, open/close applications, configure number of winners, run draw).
- `attendee-applications`: Attendees can view an event and submit an application (basic fields) while applications are open.
- `draw-and-winners`: Run a draw for an event and publish winners; expose results to UI and SignalR.
- `realtime-updates`: SignalR hub + client subscriptions for event/application/draw status updates.
- `in-memory-store`: In-proc storage abstractions + in-memory implementations for events/applicants/draws.
- `deployment-readiness`: Configuration and hosting conventions so `aspire deploy` works without hardcoding.

### Modified Capabilities

<!-- None (no existing OpenSpec capabilities in this repo yet). -->

## Impact

- `GiveAwayApp.ApiService`: New endpoints and SignalR hub, plus in-memory store and domain models.
- `GiveAwayApp.Web`: New pages/components for admin + attendee flows; SignalR client integration.
- `GiveAwayApp.AppHost`: Update wiring if additional services/resources are introduced.
- `GiveAwayApp.ServiceDefaults`: May be extended to include SignalR-related defaults/telemetry; keep service discovery/resilience behavior intact.
