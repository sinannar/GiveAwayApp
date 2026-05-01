## Why

The current giveaway app still exposes template-era navigation and admin affordances, and it collects event fields that are not needed for short-lived meetup giveaways. The attendee flow also needs to feel more like a single-purpose event app, with saved attendee identity and hidden admin access.

## What Changes

- **BREAKING** Remove event `ScheduledAt` and `Location` from the main event workflow and UI.
- Redesign the front end so the default route is attendee login/join flow instead of a generic home page.
- Hide admin capabilities from the public UI while preserving the `/admin` route behind a password gate.
- Add configurable admin password support from `appsettings.json` or environment variables, defaulting to `4dm!n`.
- Persist attendee identity in browser session storage so joined events and attendee details survive refresh until logout.
- Improve attendee onboarding with prefilled common email domains (`gmail.com`, `outlook.com`, `hotmail.com`, `xtra.co.nz`) and reuse of attendee details.
- Remove leftover template navigation/menu patterns and replace them with an event-friendly, single-purpose layout.

## Capabilities

### New Capabilities
- `attendee-session`: Persist attendee profile and joined-event state in browser session storage until logout.
- `admin-password-gate`: Protect the `/admin` route with a configurable password gate without exposing admin entry points in the public UI.
- `event-friendly-shell`: Replace template navigation/home shell with an attendee-first event experience.

### Modified Capabilities
- `events-admin`: Remove event location/date-time requirements from event management and keep admin access hidden behind password entry.
- `attendee-applications`: Change the attendee entry flow so login/profile comes first, joined events are the only events shown afterward, and attendee identity is reused.

## Impact

- `GiveAwayApp.ApiService`: Event contracts/models/endpoints will change to remove unused fields and add admin password configuration support if needed by the UI flow.
- `GiveAwayApp.Web`: Major route/layout rewrite for attendee-first UX, session storage integration, and hidden admin route protection.
- `GiveAwayApp.AppHost` / configuration: Admin password must be configurable from appsettings/environment without hardcoding in components.
