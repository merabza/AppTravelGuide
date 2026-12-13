# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this is

Backend of the **TravelGuide web app** (travelguide.merab.pvt.ge, merabza/TravelGuide#2): a mobile-friendly web
version of the TravelGuide CLI (`D:\1WorkDotnet\TravelGuide`) for choosing a route by road-time intervals, recording
a visit and attaching the photos taken there. Built like app.errata.ge (`D:\1WorkDotnet\AppErrataGe` is the
reference): a .NET 11 minimal-API backend with Clean Architecture plus a React 19 frontend on the Carcass framework.
The web app and the CLI share one database: `TravelGuideDbContext` (TravelGuideDbPart) derives from BackendCarcass'
`CarcassDbContext`, so the users, roles and menu live next to the TravelGuide tables.

The workspace `D:\1WorkDotnet\AppTravelGuide` is **not** a git repository. Every subfolder is its own repository; the
workspace root holds only a one-line `CLAUDE.md` that imports this file and `.claude\launch.json`.

| Folder | Role | Repo |
|---|---|---|
| `AppTravelGuide/` | **Main backend solution** `AppTravelGuide.slnx`: host, `.Application`, `.Infrastructure`, `.WebApi`, `AppTravelGuide.Tests` | github merabza/AppTravelGuide (public) |
| `AppTravelGuideFront/apptravelguidefrontend/` | React frontend, SPA project `apptravelguidefrontend` | github merabza/AppTravelGuideFront (public) |
| `AppTravelGuideFront/.../src/appcarcass/` | ReactAppCarcass, shared React framework, git-ignored by the frontend repo | github merabza/ReactAppCarcass |
| `AppTravelGuideShared/` | `AppTravelGuideShared.Contracts`: routes, API client | github merabza/AppTravelGuideShared (public) |
| `TravelGuideCore/` | `TravelGuideCore.Domain`, `.Application.Abstractions`, `.Application` (the queries shared with the CLI) | github merabza/TravelGuideCore |
| `TravelGuideDbPart/` | `TravelGuideDbPart.Db`: `TravelGuideDbContext`, `AddTravelGuideDatabase` | github merabza/TravelGuideDbPart |
| `SystemTools/`, `BackendCarcass/`, `BackendCarcassShared/`, `WebSystemTools/` | Framework repositories, consumed as BaGetter packages; not changed here | github merabza/* |

Related workspaces (SupportTools group **TravelGuide**):

- `D:\1WorkDotnet\TravelGuide`: the CLI (repo TravelGuide; its issues hold the web app's too, e.g. #2) with its own
  clones of TravelGuideCore and TravelGuideDbPart.
- `D:\1WorkDotnet\TravelGuideDbTools`: migrations (repo TravelGuideDbTools, its only clone); the schema of the shared
  database changes there and in TravelGuideCore / TravelGuideDbPart.
- `D:\1WorkPackages\TravelGuideCore`, `D:\1WorkPackages\TravelGuideDbPart`, `D:\1WorkPackages\AppTravelGuideShared`:
  package workspaces of the libraries.
- `D:\1WorkDotnet\SupportTools`: the CLI that registers the projects, distributes the packages and drives the
  database lifecycle; its settings are `D:\1WorkSecurity\SupportTools\SupportTools.json`, where AppTravelGuide (like
  AppErrataGe) and the AppTravelGuideShared package are registered.

## Commands

From the workspace folder (.NET 11 SDK):

```bash
dotnet build "AppTravelGuide\AppTravelGuide.slnx" --nologo -v q
```

```bash
dotnet test "AppTravelGuide\AppTravelGuide.slnx"
```

```bash
dotnet test "AppTravelGuideShared\AppTravelGuideShared.slnx"
```

Frontend (inside `AppTravelGuideFront\apptravelguidefrontend`, Node 23 / npm 11; `npm install` first): `npm run dev`,
`npx tsc -b --noEmit`, `npm run lint`, `npm test`, `npm run build`.

- Ports: API http://localhost:5070, Vite 5176 (next to GanmartebaGe 5051 / 5173, errata 5062 / 5174 and grammar
  5022 / 5175, so all can run at once). The SPA calls the relative `/api/v1`; Vite proxies `/api` to 5070, in
  production the host serves the SPA from `wwwroot`. `.claude\launch.json` in the workspace root has `backend-dev`,
  `backend-dev-maillog` and `frontend-dev`; Swagger is at `/swagger`.
- `dotnet run` has no `launchSettings.json` (git-ignored), so the launch configurations pass `--environment
  Development`; only Development reads the user secrets.
- User secrets of the host (UserSecretsId `089c95d8-8566-449c-99f4-8054e9725194`): `Data:TravelGuideDatabase:ConnectionString`
  (the CLI's database, `TravelGuideDevelopment` on `(local)` in development), `IdentitySettings:JwtSecret`,
  `IdentitySettings:JwtIssuer`, `IdentitySettings:JwtAudience`, `IdentitySettings:FrontendBaseUrl`
  (`http://localhost:5176`, the links in e-mails), `Serilog:WriteTo:1:Args:path` (the log file; without it the
  placeholder `PathToLogFile` writes `PathToLogFile<date>` into the working folder, git-ignored) and, for real mail,
  `EmailSettings:*`. With an empty
  `EmailSettings:SmtpServer` (`backend-dev-maillog`) the Development backend writes every e-mail, its code included,
  to its log (BackendCarcass' `LoggingEmailSender`).
- Sign-in: BackendCarcass' **Local** mode (`appsettings.json` `Authentication:Mode`), the user's choice in #2; the
  frontend uses appcarcass' Local mode (the default, no `VITE_AUTH_MODE`). Registration is open (Carcass' default): a
  new account has no role until an Admin gives one in `/Rights`, and the login asks for the e-mail code first.

## Backend architecture

- `AppTravelGuide` (host): `Program.cs` wires Serilog, Windows service, Swagger, CORS, ApiExceptionHandler,
  `AddApplication` (CQRS handlers of SystemTools), FluentValidation (the host's and `BackendCarcass.Api`'s validators),
  Carcass (`AddCarcassRepositories`, `AddCarcassIdentity`, `AddScopedAllCarcassApplicationServices`,
  `UseBackendCarcassApiEndpoints`), `AddAppTravelGuideRepositories`, `AddTravelGuideDatabase`, static files and the
  SPA fallback; unknown `api/v1/...` addresses answer 404 instead of the SPA. `SpaRoot` points to
  `..\..\AppTravelGuideFront\apptravelguidefrontend\`; the `PublishSpa` target runs on publish only.
- `TravelGuideDbPart.Db` `AddTravelGuideDatabase` (`DependencyInjection/TravelGuideDatabaseDependencyInjection`, key
  `Data:TravelGuideDatabase:ConnectionString`): `TravelGuideDbContext` and `CarcassDbContext` on SQL Server,
  `ICarcassApplicationDbContext` and `ITravelGuideApplicationDbContext` forwarded to the one `TravelGuideDbContext`
  per request, `DomainEventsDispatcher`, `TravelGuideUnitOfWork`, `TravelGuideDatabaseAbstractionRepository`.
- `AppTravelGuide.Application`: queries and commands per feature folder (none yet).
- `AppTravelGuide.Infrastructure`: `AddAppTravelGuideRepositories` registers Carcass' rights and master-data services
  (`TravelGuideMasterDataRepository` on `ICarcassApplicationDbContext`); the project's repositories come with the
  features.
- `AppTravelGuide.WebApi`: `UseTravelGuideApiEndpoints` maps the project's endpoint groups (none yet).
- `AppTravelGuideShared.Contracts`: `ApiRoutes` (`api/v1`), `AppTravelGuideApiClient` (the current user, login).
- `AppTravelGuide.Tests`: xUnit + Moq; the DI registrations and Program.cs on a TestServer (`TravelGuideHostFactory`,
  environment `Testing`, an unreachable database): the Carcass validators reject a registration whose confirmation
  differs, Carcass' user rights answer 401 without a token, an unknown API address answers 404.

## Frontend architecture

`AppTravelGuideFront\apptravelguidefrontend` is the AppErrataGeFront skeleton without errata's pages:

- Entry `src/index.tsx` → `App.tsx` (all routes and the FontAwesome `library.add`) → `PrivateApp` (auth gate) →
  `Layout` (Carcass sidebar `NavMenu` from the backend menu, plus the project's `TopNavMenu`) → pages. Routes: `/`
  (`src/pages/Home.tsx`), `/profile`, `/Rights/...`, `/mdList/:tableName`, `/mdItemEdit/:tableName/:id`, `/login`,
  `/registration`, `/confirm-email`, `/change-required-password`, `/forgot-password`, `/reset-password`; new pages go
  between the `Project AppRoutes` comments of `App.tsx` and, with a toolbar, into `TopNavMenu.tsx`.
- `src/appcarcass` = ReactAppCarcass, a separate repository (git-ignored, not changed here). It imports the host files
  `src/redux/store.ts`, `src/TopNavMenu.tsx`, `src/AppParameters.ts` and `src/Layout_Parameters.css` at fixed paths.
- Data access is RTK Query only (`appcarcass/redux/api/jwtBaseQuery`); a project api is registered in
  `src/redux/store.ts` twice (reducer and middleware) and in `src/testUtils/testStore.ts`.
- Environment: `.env.development` and `.env.production` (`VITE_REACT_APP_API_URI=/api/v1`, the app names); Vite port
  5176 in `vite.config.ts`. Tests: Vitest + RTL in jsdom (`src/setupTests.ts`, `src/testUtils/testStore.ts` with
  `createTestStore` and `mockFetch`); appcarcass' own tests run with the suite. ESLint ignores `src/appcarcass`.
- `dotnet publish` of the host runs `npm install` and `npm run build` in `SpaRoot` and copies `dist` into `wwwroot`.

## Database

The web app uses the CLI's database. Its schema changes only through TravelGuideCore (entities) and TravelGuideDbPart
(configurations), with the migrations in TravelGuideDbTools; `20261212185419_CarcassAndMinDistanceTimes` added the 10
Carcass tables. `TravelGuideDevelopment` is the CLI's working database and holds the real data, so Recreate Dev
Database is never run on it without the user's explicit consent; `dotnet ef database update` on it is the user's
call. Tests and checks use throwaway databases on `(local)`.

## Conventions

- **Workspaces:** change a repository only in the clone of the workspace your task names; in another workspace's
  clone only `git pull --ff-only` (when it is clean). The framework clones are not changed; a generic fix there is
  separate work and needs the user's consent.
- **Git:** directly on `master` unless the user chooses a branch for a task; one commit per repository in Georgian
  ending with `(TravelGuide#N)`, then `git pull --rebase` and `git push` in dependency order Core → DbPart → Shared →
  DbTools → App / Front, only with the user's permission. Leave nothing uncommitted: SupportTools' git sync would
  commit it with a timestamp message.
- **Strict build:** `TreatWarningsAsErrors`, `AnalysisMode=All`, `EnforceCodeStyleInBuild`, SonarAnalyzer;
  `ImplicitUsings` off, Nullable on; every touched `.slnx` builds with 0 warnings. File-scoped namespaces, usings
  outside the namespace, braces always, `sealed` classes, explicit types, CRLF. `.editorconfig` and
  `Directory.Build.props` come from AppErrataGe and are not changed. Package versions live in the
  `Directory.Packages.props` of the repository that owns the project; no `Version` in a csproj.
- **Language:** UI texts and code comments in Georgian; identifiers, README and CLAUDE.md in English; issues, commits
  and reports in Georgian.
- **References:** TravelGuideCore, TravelGuideDbPart, AppTravelGuideShared and the framework are BaGetter packages;
  no ProjectReference leaves its repository. A library change is tested through a temporary ProjectReference to this
  workspace's clone; SupportTools' "Distribute all packages" then publishes the package and switches it back.
- **Tests:** xUnit + Moq; frontend Vitest + RTL, `npx tsc -b --noEmit` with 0 errors, `npm run lint` clean.
- **Secrets:** user secrets, connection strings, JWT and `D:\1WorkSecurity` files are never printed or put into logs,
  tests, repositories, issues or reports; `appsettings*.json` holds placeholders only.
- **SupportTools.json:** only with the user's consent and while SupportTools is closed; a backup first, then a
  targeted text edit in the shape of the matching AppErrataGe entry, then JSON validation and a diff.

## Status

- 2026-12-13, #2 stage 2 (the skeleton): the workspace with its clones and the three new repositories (public on
  GitHub). `AppTravelGuide.slnx` (7 tests) and `AppTravelGuideShared.slnx` (5 tests) build with 0
  warnings; TravelGuideDbPart got `AddTravelGuideDatabase` (43 tests); the frontend has `tsc` 0, lint clean, Vitest
  315 (appcarcass' included), `npm run build` and `dotnet publish` (SPA in `wwwroot`) pass. Checked on a throwaway
  database (all four migrations, dropped afterwards) with the backend on 5070 and Vite on 5176: registration, the
  e-mail code from the log, sign-in, sign-out, `/profile`, the phone layout with the side menu, every API call 200.
  The menu is empty: the Carcass tables hold no roles, menu or rights yet.
- 2026-12-13, SupportTools: AppTravelGuide and AppTravelGuideShared registered in SupportTools.json; "Distribute all
  packages" published `AppTravelGuideShared.Contracts` and `TravelGuideDbPart.Db` (with `AddTravelGuideDatabase`) and
  switched both ProjectReferences to them (a0f44ce). `AppTravelGuide.slnx` builds against the packages with 0
  warnings and its 7 tests pass.
- 2026-12-13, database: `CarcassAndMinDistanceTimes` applied to `TravelGuideDevelopment` at the user's request (a
  COPY_ONLY backup in `D:\Backups` first; only new tables, the existing data unchanged); `MinDistanceTimes` holds the
  CLI's former parameter values 0:00, 0:30, 1:00, 1:30 and 2:00.
- Next: the Carcass data (roles, menu, rights, the first Admin), the user's choice of how; stage 3, the route list,
  the visit and the photos; stage 4, the deployment at travelguide.merab.pvt.ge.
