# GiveAwayApp

Short-lived giveaway application for meetups and workshops.

## Run locally

- `aspire run`
- or use background mode: `aspire start --non-interactive`

The AppHost lives at `GiveAwayApp.AppHost/AppHost.cs` and composes:

- `apiservice`: minimal API + SignalR hub + in-memory event/application/draw store
- `webfrontend`: Blazor Server UI for admins and attendees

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
