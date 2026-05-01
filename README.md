# GiveAwayApp

Short-lived giveaway application for meetups and workshops.

## Run locally

- `aspire run`
- or use background mode: `aspire start --non-interactive`

The AppHost lives at `GiveAwayApp.AppHost/AppHost.cs` and composes:

- `apiservice`: minimal API + SignalR hub + in-memory event/application/draw store
- `webfrontend`: attendee-first Blazor Server portal with hidden `/admin` route

## Portal behavior

- `/` is the attendee portal.
- Attendee display name, email, joined events, and admin unlock state are kept in browser session storage.
- `/admin` exists, but it is password-gated and intentionally not linked from the attendee portal.
- Admin password comes from configuration key `Admin:Password`.
  - Default local value: `4dm!n`
  - Override via appsettings or environment variables in other environments.

## Build

- `dotnet restore GiveAwayApp.slnx`
- `dotnet build GiveAwayApp.slnx -c Debug`

## Test

- `dotnet test GiveAwayApp.slnx`

There are currently no test projects in the solution, so the command completes without running tests.

## Deployment

The app is designed to avoid hardcoded environment values and to keep Aspire service discovery in place.

To inspect deployment options:

- `aspire deploy --help`

To deploy the AppHost with Aspire CLI:

- `aspire deploy --apphost GiveAwayApp.AppHost/GiveAwayApp.AppHost.csproj`

This repo intentionally keeps persistence in-memory to avoid provisioning a database for short-lived event sessions.
