## Context

The first giveaway app implementation proved out the core API, in-memory storage, and realtime updates, but the current UI still behaves like a modified starter template. The app now needs to behave like a focused event portal:

- attendee-first default route
- no public admin entry point in the shell
- hidden `/admin` route gated by a password
- browser-session persistence for attendee identity and joined events
- simpler event model without date/time and location fields

This change crosses API contracts, Blazor routing/layout, configuration, and client-side state handling.

## Goals / Non-Goals

**Goals:**

- Remove event date/time and location from the event domain and UI.
- Make `/` the attendee login/join experience rather than a generic landing page.
- Keep `/admin` available, but require a configurable password before showing admin tools.
- Persist attendee identity and joined-event list in browser session storage until logout.
- Show only joined events after attendee login, while reusing attendee name/email for future joins.
- Replace the template-like layout/menu with a more event-friendly shell.

**Non-Goals:**

- Full identity/authentication system or user accounts.
- Server-side attendee persistence beyond the existing application records.
- Secure enterprise-grade admin auth; this is a lightweight password gate for short-lived event administration.
- Long-term attendee profiles across browser sessions or devices.

## Decisions

1. **Event model becomes simpler and purpose-built**
   - Decision: Remove `ScheduledAt` and `Location` from event create/edit contracts, summaries, and detail DTOs.
   - Why: User explicitly does not need them; keeping them makes the UI noisier and less event-focused.
   - Alternatives:
     - Keep fields but hide them in UI: leaves dead requirements and unused data in the API.

2. **Admin route uses app-configured password gate in Web**
   - Decision: Gate `/admin` in the Blazor app using a password from configuration (`appsettings.json` or environment variable), defaulting to `4dm!n` when not overridden.
   - Why: Matches the lightweight hidden-admin requirement without introducing full auth infrastructure.
   - Alternatives:
     - Gate in API only: still exposes admin UI directly and complicates routing UX.
     - Real auth provider: out of scope for short-lived meetup use.

3. **Attendee session state lives in browser session storage**
   - Decision: Store attendee profile and joined-event IDs in browser session storage, and hydrate the Blazor UI from that state on load.
   - Why: Survives refresh within the session, resets on logout/browser session end, and matches the requested UX.
   - Alternatives:
     - Local storage: lasts longer than requested.
     - Server-side in-memory session only: weaker UX on reconnect/refresh.

4. **Default route becomes login + joined-events portal**
   - Decision: Replace the home page/menu shell with a single attendee entry page that first captures attendee identity, then shows joined events and join options.
   - Why: Better fits an event portal and removes template-era navigation noise.
   - Alternatives:
     - Keep current separate Home + Attend pages: still feels like a starter app and duplicates attendee onboarding.

5. **Email input uses helpful domain shortcuts, not hard restrictions**
   - Decision: Provide prefilled/common domain suggestions (`gmail.com`, `outlook.com`, `hotmail.com`, `xtra.co.nz`) while still allowing arbitrary email entry.
   - Why: Improves UX without blocking legitimate addresses.
   - Alternatives:
     - Dropdown-only domains: too restrictive.

## Risks / Trade-offs

- **[Client-side admin gate is lightweight, not strong security]** → Keep expectations clear; use environment override in non-local environments and avoid exposing admin links publicly.
- **[Session storage state can drift from API state]** → Treat session storage as UI convenience only; re-fetch event/application data from API when rendering joined events.
- **[Removing event fields is a breaking API change]** → Update API/UI/contracts together in one change and remove the unused fields cleanly.
- **[JS interop/session storage adds lifecycle complexity]** → Keep storage access in a small reusable service and hydrate after interactive render.
