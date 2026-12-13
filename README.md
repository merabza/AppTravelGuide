# AppTravelGuide

Backend of the TravelGuide web app (travelguide.merab.pvt.ge): a mobile-friendly web version of the
[TravelGuide](https://github.com/merabza/TravelGuide) CLI for choosing a route by road-time intervals, recording a
visit and attaching its photos (merabza/TravelGuide#2). .NET 11 minimal API with Clean Architecture on the Carcass
framework (BackendCarcass, WebSystemTools), built like app.errata.ge; the frontend is
[AppTravelGuideFront](https://github.com/merabza/AppTravelGuideFront).

## Repository layout

Cloned into the workspace `D:\1WorkDotnet\AppTravelGuide` next to `AppTravelGuideFront/`, `AppTravelGuideShared/`,
`TravelGuideCore/`, `TravelGuideDbPart/` and the framework repositories.

| Project | Content |
|---|---|
| `AppTravelGuide` | the host: `Program.cs`, settings, the SPA publish target |
| `AppTravelGuide.Application` | queries and commands |
| `AppTravelGuide.Infrastructure` | repositories, Carcass' rights and master data |
| `AppTravelGuide.WebApi` | minimal-API endpoint groups |
| `AppTravelGuide.Tests` | xUnit tests |

Solution: `AppTravelGuide.slnx` (with `AppTravelGuideShared.Contracts` in its `/AppTravelGuideShared/` folder).

## Build

```powershell
dotnet build AppTravelGuide.slnx
```

```powershell
dotnet test AppTravelGuide.slnx
```

The host listens on http://localhost:5070; the connection string, the JWT settings, the mail settings and the visit
photos' folder (`VisitImages:FolderPath`, the CLI's photo folder) come from user secrets (see CLAUDE.md, "Commands").

Issues live in [merabza/TravelGuide](https://github.com/merabza/TravelGuide/issues) (#2: the web version).
