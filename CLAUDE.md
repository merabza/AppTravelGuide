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
| `TravelGuideCore/` | `TravelGuideCore.Domain`, `.Application.Abstractions`, `.Application` (the queries and commands shared with the CLI) | github merabza/TravelGuideCore |
| `TravelGuideDbPart/` | `TravelGuideDbPart.Db`: `TravelGuideDbContext`, `AddTravelGuideDatabase`; `TravelGuideDbPart.Tests` also tests TravelGuideCore.Application's queries and commands (on `(local)`) | github merabza/TravelGuideDbPart |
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

- Ports: API http://localhost:5081 (on riga too), Vite 5176 (next to GanmartebaGe 5051 / 5173, errata 5062 / 5174,
  grammar 5022 / 5175 and AppMimosiGe 5070, so all can run at once). The SPA calls the relative `/api/v1`; Vite proxies
  `/api` to 5081, in production the host serves the SPA from `wwwroot`. `.claude\launch.json` in the workspace root has
  `backend-dev`, `backend-dev-maillog` and `frontend-dev`; Swagger is at `/swagger`.
- `dotnet run` has no `launchSettings.json` (git-ignored), so the launch configurations pass `--environment
  Development`; only Development reads the user secrets.
- User secrets of the host (UserSecretsId `089c95d8-8566-449c-99f4-8054e9725194`): `Data:TravelGuideDatabase:ConnectionString`
  (the CLI's database, `TravelGuideDevelopment` on `(local)` in development), `IdentitySettings:JwtSecret`,
  `IdentitySettings:JwtIssuer`, `IdentitySettings:JwtAudience`, `IdentitySettings:FrontendBaseUrl`
  (`http://localhost:5176`, the links in e-mails), `Serilog:WriteTo:1:Args:path` (the log file; without it the
  placeholder `PathToLogFile` writes `PathToLogFile<date>` into the working folder, git-ignored), `VisitImages:FolderPath`
  (the visit photos' folder, the one the CLI's `ImagesFolderPath` parameter names, so both see the same files; without
  it the placeholder `VisitImagesFolderPath` becomes a folder in the working folder, git-ignored) and, for real mail,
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
- `AppTravelGuide.Application`: CQRS queries and commands per feature folder over the interfaces in `Repositories/`
  (`IRoutesRepository`, `IVisitsRepository`, `IVisitImageStorage`). `Routes/`: `GetStartPoints` (the from-points
  that have a location), `GetRoadTimeIntervals` (from the sorted `MinDistanceTimes`, the last one open-ended; an empty
  table gives one interval from 0) and `GetRecommendedPlaces` (one page of place locations ordered by road time from
  the start point; the interval's end comes from `RecommendedVisitsQueries.GetMaxRoadTime`, the CLI's rule; take at
  most 50). `Visits/`: `GetMotorcycles`, `GetLocationVisits`, `CreateVisit` (validator: the day set and not in the
  future, the comment at most `CommentMaxLength` = `VisitModelConfiguration.CommentLength`), `AddVisitImage` (at most
  10 MB; JPEG, PNG or WebP recognised by the file's signature, `VisitImageFormats`; the saved file is deleted again
  when the database row fails) and `GetVisitImage`.
- `AppTravelGuide.Infrastructure`: `AddAppTravelGuideRepositories` registers Carcass' rights and master-data services
  (`TravelGuideMasterDataRepository` on `ICarcassApplicationDbContext`) and the project's repositories over
  TravelGuideCore.Application's shared classes (`RecommendedVisitsQueries`, `VisitsQueries`, `VisitsCommands`):
  `RoutesRepository` (asks one row more to know `HasMore`; captions and the Google Maps directions link come from
  `RecommendedPlaceModelFactory`) and `VisitsRepository`. `AddVisitImageStorage` registers `VisitImageStorage` on
  `VisitImages:FolderPath`: the server names a new file `visit{VisitId}_{yyyyMMdd_HHmmss}_{8 hex}{ext}` and never
  overwrites one; it reads and deletes bare file names only.
- `AppTravelGuide.WebApi`: `UseTravelGuideApiEndpoints` maps `RouteEndpoints` (`GET startpoints`,
  `GET roadtimeintervals`, `GET recommendedplaces?fromPointId&minRoadTimeMinutes&maxVisitsCount&skip&take`) and
  `VisitEndpoints` (`GET motorcycles`, `GET visits/bylocation/{locationId}`, `POST visits`,
  `POST visits/{visitId}/images` as multipart/form-data with the field `file` and no antiforgery,
  `GET visits/{visitId}/images/{visitImageId}` the file itself). Every group requires a signed-in user and, like
  errata, `TableRightsFilter<TEntity>` (`Filters/`): the user's role needs the view right of the group's table
  (FromPoints, MinDistanceTimes, Places, Motorcycles, Visits, VisitImages), otherwise 400.
- `AppTravelGuideShared.Contracts`: `ApiRoutes` (`api/v1`), `AppTravelGuideApiClient` (the current user, login), the
  request and response models (`Models/`) and the errors the endpoints answer with (`ErrorModels/`).
- `AppTravelGuide.Tests`: xUnit + Moq; the DI registrations and Program.cs on a TestServer (`TravelGuideHostFactory`,
  environment `Testing`, an unreachable database): the Carcass validators reject a registration whose confirmation
  differs, Carcass' user rights and the project's endpoints answer 401 without a token, an unknown API address answers
  404. Further the handlers and validators with mocked repositories, the repositories' mapping, `VisitImageStorage` on
  a temporary folder, the endpoint handlers and `TableRightsFilter`.

## Frontend architecture

`AppTravelGuideFront\apptravelguidefrontend` is the AppErrataGeFront skeleton without errata's pages:

- Entry `src/index.tsx` → `App.tsx` (all routes and the FontAwesome `library.add`) → `PrivateApp` (auth gate) →
  `Layout` (Carcass sidebar `NavMenu` from the backend menu, plus the project's `TopNavMenu`) → pages. Routes: `/`
  (`src/pages/Home.tsx`), `/profile`, `/Rights/...`, `/mdList/:tableName`, `/mdItemEdit/:tableName/:id`, `/login`,
  `/registration`, `/confirm-email`, `/change-required-password`, `/forgot-password`, `/reset-password`; new pages go
  between the `Project AppRoutes` comments of `App.tsx` and, with a toolbar, into `TopNavMenu.tsx`.
- The pages of #2: `/routes` (`src/routes/RoutesPage.tsx`, menu key `Routes`; start point, road-time interval and
  max visits live in the address as `?fromPoint&interval&maxVisits`; 20 cards per page and „მეტის ჩატვირთვა"),
  `/visitNew/:locationId` (`src/visits/VisitForm.tsx`) and `/locationVisits/:locationId`
  (`src/visits/LocationVisits.tsx`; a photo opens large in a modal); their titles go to `Layout` as `pageTitles`.
  The place's name and the filtered list's address travel in the navigation state (`src/visits/visitNavigation.ts`),
  so a page opened by its address shows no name and goes back to `/routes`. Photos shrink in the browser before the
  upload (`shrinkImage.ts`: long side at most 1600 px, JPEG, no EXIF; a file the browser cannot decode goes as it is,
  and the server refuses it) and go up one by one (`uploadPhotos.ts`); a thumbnail comes with the token as a Blob
  (`visitsApi.getVisitImage`) and shows through an object URL.
- `src/appcarcass` = ReactAppCarcass, a separate repository (git-ignored, not changed here). It imports the host files
  `src/redux/store.ts`, `src/TopNavMenu.tsx`, `src/AppParameters.ts` and `src/Layout_Parameters.css` at fixed paths.
- Data access is RTK Query only (`appcarcass/redux/api/jwtBaseQuery`); a project api (`routesApi`, `visitsApi`) is
  registered in `src/redux/store.ts` twice (reducer and middleware) and in `src/testUtils/testStore.ts`.
- Environment: `.env.development` and `.env.production` (`VITE_REACT_APP_API_URI=/api/v1`, the app names); Vite port
  5176 in `vite.config.ts`. Tests: Vitest + RTL in jsdom (`src/setupTests.ts`, `src/testUtils/testStore.ts` with
  `createTestStore` and `mockFetch`); appcarcass' own tests run with the suite. ESLint ignores `src/appcarcass`.
  jsdom's `Blob` and `FormData` are not the ones its `fetch` sends (a jsdom Blob goes as "[object Blob]", a multipart
  upload hangs), so tests build blobs with `fetchBlob` and stub uploads with `stubFetchFormData` from `testStore.ts`.
- `dotnet publish` of the host runs `npm install` and `npm run build` in `SpaRoot` and copies `dist` into `wwwroot`.

## Database

The web app uses the CLI's database. Its schema changes only through TravelGuideCore (entities) and TravelGuideDbPart
(configurations), with the migrations in TravelGuideDbTools; `20261212185419_CarcassAndMinDistanceTimes` added the 10
Carcass tables. `TravelGuideDevelopment` is the CLI's working database and holds the real data, so Recreate Dev
Database is never run on it without the user's explicit consent; `dotnet ef database update` on it is the user's
call. Tests and checks use throwaway databases on `(local)`.

The web app's Carcass data (the data types with their grid rules, the menu group `მოგზაურობა` with `მარშრუტები`
(`routes`) next to errata's Carcass menu, the role `Admin` with view and Create / Update / Delete rights on every
table, 169 joins) come from `200_carcass_menu_roles_rights.sql` in the task folder
`D:\1Work\Tasks\TravelGuide-2-web-version-travelguide-merab-pvt-ge\`, generated by `Tools\CarcassSeedGenerator` there
(errata's rule creators replayed; the script adds only what is missing, so it can run again).
`300_first_admin_role.sql` (`sqlcmd ... -v AdminUserName="<UserName>"`) gives a registered user the role `Admin`. A
new table or page needs its data type, menu row and rights: extend the generator's lists and generate the script
again.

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
- 2026-12-13, #2 stage 3 (the route list, the visit and the photos; the user's choices: the Carcass data as an SQL
  script, errata's table rights, photos shrunk in the browser and kept in the CLI's folder under server-made names, the
  shared code in TravelGuideCore.Application): the endpoints, pages and scripts above. TravelGuideCore.slnx and
  TravelGuideDbPart.slnx (63 tests) build with 0 warnings, `AppTravelGuide.slnx` 117 tests and
  `AppTravelGuideShared.slnx` 31 tests pass with 0 warnings; the frontend has `tsc` 0, lint clean, Vitest 383
  (appcarcass' included) and `npm run build` pass. Checked on a throwaway copy of `TravelGuideDevelopment` (the
  migration, the 100 / 200 / 300 scripts, the 200 script twice; dropped afterwards) with the backend on 5070 and Vite
  on 5176 at phone size: the menu after the Admin role, the start point and the intervals, 20 + 20 cards, the place's
  site and route links, a visit with a photo (a 2400×1800 JPEG saved as 1600×1200, a PNG saved as JPEG), the
  thumbnails, the photo in the modal, a broken file refused with the server's message, `maxVisits=1` showing the
  visit, the way back to the filtered list and the role's rights in `/Rights`. "Distribute all packages" then
  published TravelGuideCore.Application, TravelGuideDbPart.Db and AppTravelGuideShared.Contracts and switched the
  temporary ProjectReferences back to them (f135303 here, b582edf in TravelGuideDbPart); both solutions build against
  the packages with 0 warnings and their tests pass.
- 2026-12-13, database: `200_carcass_menu_roles_rights.sql` and `300_first_admin_role.sql` applied to
  `TravelGuideDevelopment` at the user's request (a COPY_ONLY backup in `D:\Backups` before each): the menu, the role
  Admin with its rights, and the user's own account as the first Admin.
- Next: the CLI onto `VisitsQueries` / `VisitsCommands`; stage 4, the deployment at travelguide.merab.pvt.ge.
