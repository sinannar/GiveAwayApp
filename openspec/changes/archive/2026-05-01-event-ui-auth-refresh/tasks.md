## 1. Event Model + API Contract Simplification

- [x] 1.1 Remove `ScheduledAt` and `Location` from giveaway event domain models, DTOs, and request contracts in `GiveAwayApp.ApiService`
- [x] 1.2 Update in-memory store validation and mapping logic so events only require the remaining event-friendly fields
- [x] 1.3 Update API endpoints and Web client DTOs to match the simplified event model

## 2. Admin Password Gate

- [x] 2.1 Add admin password configuration in Web (`appsettings.json` + environment override support) with default `4dm!n`
- [x] 2.2 Gate the `/admin` route behind password entry and keep admin access hidden from the attendee shell
- [x] 2.3 Ensure the authenticated admin session persists only for the current browser session and can be cleared

## 3. Attendee Session Flow

- [x] 3.1 Add a browser session storage service for attendee identity and joined-event IDs
- [x] 3.2 Change the default route (`/`) to attendee login/profile capture instead of the current home page
- [x] 3.3 Rework attendee event flow so stored attendee identity is reused and only joined events are shown after login
- [x] 3.4 Add logout behavior that clears attendee session state

## 4. Attendee UX Improvements

- [x] 4.1 Add user-friendly email entry with suggested common domains (`gmail.com`, `outlook.com`, `hotmail.com`, `xtra.co.nz`) while allowing custom email addresses
- [x] 4.2 Remove template-era navigation/menu patterns and eliminate leftover labels like `Weather`
- [x] 4.3 Redesign the shell and attendee UI to feel like an event portal rather than a .NET starter template

## 5. Verification + Readiness

- [x] 5.1 Update README or agent-facing docs if route/configuration behavior changed materially
- [x] 5.2 Build the solution and fix regressions (`dotnet build GiveAwayApp.slnx -c Debug`)
- [x] 5.3 Run the app via Aspire and verify attendee login/join flow plus gated `/admin` access
