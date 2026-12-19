# HelpDesk Skill Guide

Repository guidance for changes to the HelpDesk API, Angular client, tests, and CI. This is an enterprise help-desk application for ticket and user-account management.

## Repository layout

- `src/backend/HelpDesk.Api/`: ASP.NET Core Web API. `Program.cs` delegates service and middleware setup to `Infrastructure/Extensions`.
- `src/backend/HelpDesk.Api/Features/`: API use cases, grouped by `Auth`, `Tickets`, and `Users`; operation-specific code lives beneath each feature.
- `src/backend/HelpDesk.Api/Infrastructure/`: database, middleware, behaviors, services, options, logging, and application wiring.
- `src/backend/HelpDesk.Api/Presentation/Controllers/`: HTTP controllers, separated into `Admin` and `User` areas.
- `src/backend/HelpDesk.Api/Shared/`: reusable API response and shared types.
- `src/backend/HelpDesk.Api/Migrations/`: Entity Framework Core migrations. Treat these as schema history; create/update migrations through EF tooling rather than hand-editing generated migration artifacts.
- `src/backend/HelpDesk.Tests.Unit/`: unit tests, organized under `Features/`.
- `src/backend/HelpDesk.Tests.Integration/`: API/integration tests, with `Features/`, `Configurations/`, `Fixtures/`, and `TestData/`.
- These are the primary test projects for the HelpDesk API. Put isolated logic tests in `HelpDesk.Tests.Unit` and tests that exercise API behavior or require infrastructure in `HelpDesk.Tests.Integration`; do not assume tests belong in the API project or create another test project without a clear need.
- `frontend/HelpDesk.Client/src/app/core/`: cross-cutting client concerns such as auth, HTTP, localization, and backend availability.
- `frontend/HelpDesk.Client/src/app/features/`: route-level application features, including auth, dashboard, tickets, and users.
- `frontend/HelpDesk.Client/src/app/shared/`: reusable interfaces, formatters, pagination, responses, and validators.
- `.github/workflows/`: .NET, Angular, and CodeQL automation.

Follow these existing ownership boundaries. The client uses Angular standalone route components with lazy-loaded routes; place new screens in the relevant feature area and connect them through `app.routes.ts`.

## Technology and conventions

- Backend: C# 14 / .NET 10 (`net10.0`), ASP.NET Core, EF Core with SQL Server, JWT authentication, FluentValidation, Serilog, and Swagger.
- Frontend: Angular 22, TypeScript 6, npm, RxJS, Vitest with JSDOM, PrimeNG, ngx-translate, and NgRx packages.
- The Angular CLI is configured to use npm. Preserve `package-lock.json` when changing frontend dependencies.
- The tracked root `.vscode/settings.json` provides shared editor defaults and Explorer/search exclusions; respect it as workspace configuration. Language-specific formatting follows `.editorconfig` and the Angular client's Prettier configuration.
- Read the relevant neighboring feature and tests before choosing a pattern. Keep changes focused, preserve existing APIs unless the task requires a contract change, and add/update tests for behavior changes.
- The frontend defines an npm lint script; use `npm run lint` when verifying TypeScript and template changes. Prettier configuration is present.

## Build and verification commands

Run commands from the indicated directory, or use the equivalent project/solution path from the repository root.

Backend, from `src/backend/`:

```powershell
dotnet restore HelpDesk.slnx
dotnet build HelpDesk.slnx --no-restore
dotnet test HelpDesk.slnx
```

Run the API locally from the repository root with `dotnet run --project src/backend/HelpDesk.Api/HelpDesk.Api.csproj`. The SDK is always targeting the latest .NET `10` available in `global.json` (with latest-feature roll-forward).

Frontend, from `frontend/HelpDesk.Client/`:

```powershell
npm ci
npm run build
npm test
npm start
```

`npm start` runs the Angular dev server. Its serve configuration uses HTTPS and the repository development certificate under `dev_certificate/`.

## Local services and configuration

- The API expects a SQL Server connection string (`ConnectionStrings:AppDBConnection` in development configuration). `docker-compose.yml` runs the API behind Nginx on host port 80 alongside the Angular frontend, SQL Server, Redis, and Mailpit; the API listens on container port 8080 and is not directly published. The frontend image runs Angular unit tests before its production build. SQL Server requires `MSSQL_SA_PASSWORD`, the API requires `Jwt__Key`, and the SQL Server and Redis data volumes are external and must already exist.
- Mailpit is the local SMTP service (ports 1025 and 8025 in Compose). The Compose API uses `mailpit:1025`; a locally launched API defaults to `localhost:1025`.
- Integration tests use `ConnectionStrings:IntegrationTestConnection`; they require a reachable SQL Server database. The .NET CI workflow starts SQL Server and supplies this connection string before running the solution tests.
- Supply machine-specific values through environment variables, user secrets, or local configuration. Never copy credentials, signing keys, or other secrets into committed files. Do not expose values from appsettings files in documentation or logs.

## CI expectations

The GitHub Actions workflows are the validation source of truth:

- `.github/workflows/dotnet.yml` restores and builds `src/backend/HelpDesk.slnx` in Release, starts SQL Server, then runs the solution tests.
- `.github/workflows/angular.yml` runs `npm ci`, `npm run lint`, Vitest unit tests in non-watch mode, and `npm run build` from `frontend/HelpDesk.Client/`.
- `.github/workflows/codeql.yml` performs CodeQL analysis.

When changing build, test, dependency, or deployment behavior, update relevant workflow/configuration and documentation where needed. Do not claim a check passed unless it was run; distinguish local validation from CI-only checks when their prerequisites are unavailable.

## Integration-testing architecture

The integration-test project separates shared application infrastructure from reusable test data. Inspect these directories and the nearest working integration tests before adding any fixture, fake service, helper, builder, or other abstraction.

- `src/backend/HelpDesk.Tests.Integration/Fixtures/` holds reusable test infrastructure. `HelpDeskApplicationFactory` is the standard entry point for tests that exercise the real API application: it extends `WebApplicationFactory<ApplicationAssemblyMarker>`, sets the host environment to `Testing`, obtains `ConnectionStrings:IntegrationTestConnection` through `IntegrationTestConfiguration`, and supplies that value as the application's `AppDBConnection`. It registers `UserContextTestData` as scoped and exposes that same scoped instance as `IUserContext`. `IntegrationTestCollection` is an xUnit collection definition and marker class that owns the factory through `ICollectionFixture<HelpDeskApplicationFactory>`. It provides one shared factory/application host to participating test classes, and tests within the collection do not execute concurrently. Every integration-test class sharing this factory and database must use `[Collection(nameof(IntegrationTestCollection))]`; do not also implement `IClassFixture<HelpDeskApplicationFactory>` or create an individual factory fixture. Reuse this collection only for tests sharing the same factory and database; tests with independent database isolation need not join it. Create a service scope from `factory.Services` when resolving scoped application services or the database.
- `FixedDateTimeService` is a reusable implementation of `IDateTimeService` whose time is supplied at construction. It is not registered by `HelpDeskApplicationFactory`; register it only in the test host that needs deterministic time. The focused JWT revocation tests demonstrate this in their Redis-backed minimal-host setup.
- `src/backend/HelpDesk.Tests.Integration/TestData/` holds reusable fake contexts and scenario data, not application-host infrastructure. `UserContextTestData` implements `IUserContext` and allows tests to set `GuidUserId`; `ApiContextTestData` implements `IApiContext`; `UserTestData.CreateUserCommand` produces a user-creation command with unique test values. Prefer these existing types and their established registrations/usages over copies or feature-specific equivalents.

For a new test, first search `Fixtures/`, `TestData/`, and existing integration tests. Use `HelpDeskApplicationFactory` for real-application behavior rather than creating another application factory or reconstructing the API service pipeline. If the test class shares the factory and database, join `IntegrationTestCollection` and do not add a class fixture for the factory. Reuse registered test services and existing data; add distinct values only when the scenario needs them. Keep small, one-off arrangements local. Promote new shared infrastructure only for a demonstrated cross-test need that existing patterns cannot meet; avoid fixture hierarchies, generic builders, base classes, duplicate factories, or another shared infrastructure layer without that need.

Follow the test project's observed setup and assertions: integration database configuration comes from the `IntegrationTestConnection` environment-backed configuration; the shared factory supplies the application host and scoped user context; tests create scopes for scoped services. The current real-application test resolves services directly from a factory scope; focused JWT tests construct a minimal TestServer to isolate bearer middleware and obtain its client with `GetTestClient()`. Match the host and client pattern to the test's purpose rather than using the minimal host as another real-application factory. Use the existing xUnit conventions. Do not assume a database initialization or cleanup hook that is not present in the fixture; keep test data isolated (for example, use unique generated user values) and avoid cross-test mutable state or ordering dependencies.

Do not change production code, rewrite working tests, or redesign the test architecture as part of adding tests or guidance. Before documenting or extending any convention, verify it against the implementation and neighboring tests.

## Change guidance

- For bugs, identify and fix the controlling behavior, reproduce the issue when practical, and add a focused regression test.
- For features, keep API and client contracts aligned. Check request/response models, authorization, validation, localization, and error handling as applicable.
- Treat migrations, authentication/authorization, and user/ticket data handling as security-sensitive.
- Avoid unrelated refactors and generated output (`bin/`, `obj/`, `node_modules/`, `dist/`) unless explicitly required.
- Never commit secrets. Keep changes reviewable and prefer explicit, readable code.

## API Documentation Standards

- Read [`docs/API_CONVENTIONS.md`](docs/API_CONVENTIONS.md) before implementing or modifying API endpoints. Apply its mandatory OpenAPI documentation conventions, including accurate operation descriptions, summaries, parameters, request and response documentation, and relevant metadata.
- Read [`docs/API_DESIGN.md`](docs/API_DESIGN.md) when a task affects API design, behavior, contracts, or general API documentation.
- Ensure every newly created or modified endpoint has appropriate OpenAPI documentation consistent with the established conventions. Keep it synchronized with the implementation, including request parameters, response contracts, authorization requirements, and applicable error responses.
- When API behavior or design changes, assess whether [`docs/API_DESIGN.md`](docs/API_DESIGN.md) also requires an update.
- Never invent API documentation, response contracts, or behavior unsupported by the implementation. Avoid duplicating information already maintained in either authoritative API document.

## Changelog and feature inventory

Feature-related planning and implementation must consult both [`CHANGELOG.md`](CHANGELOG.md) and [`FEATURES.md`](FEATURES.md). Both documents must remain consistent with the actual repository implementation.

### CHANGELOG.md

The root-level `CHANGELOG.md` is a chronological historical record of notable HelpDesk changes. It describes how the product evolves and is not a current feature inventory.

#### Structure

- `[Unreleased]` contains changes made since the latest published release.
- Versioned sections represent published releases and include their release dates.
- Newest entries appear first.

#### Categories

- `Added`: New features and capabilities.
- `Changed`: Changes to existing functionality or behavior.
- `Fixed`: Bug fixes.
- `Security`: Security-related improvements and fixes.
- `Deprecated`: Functionality scheduled for removal.
- `Removed`: Functionality removed from the product.

#### Writing conventions

- Describe changes from the product or user's perspective.
- Use concise, meaningful descriptions.
- Prefer past-tense wording such as "Introduced", "Added", "Improved", "Updated", and "Fixed".
- Describe the outcome and capability rather than implementation minutiae.
- Group related implementation work into one meaningful entry instead of documenting every commit.
- Do not record trivial internal changes unless they have meaningful product or operational impact.
- Preserve historical release entries. Do not rewrite published release history to reflect subsequent changes.

#### Maintenance

- Update `[Unreleased]` as part of completing meaningful feature work.
- Do not create release versions prematurely.
- Move accumulated changes into a dated version section only when an actual release is published.
- Do not invent release dates or version numbers.

### FEATURES.md

The root-level `FEATURES.md` is a living feature inventory and development roadmap that tracks the current state of HelpDesk capabilities. It is not a chronological history and must not duplicate changelog entries.

#### Organization

- Organize features by business domain, not by backend/frontend project structure.
- Keep related capabilities grouped under meaningful domain sections.
- Use clear, concise feature descriptions.

#### Feature statuses

Each domain should organize capabilities into:

- `Planned`: Approved or intended capabilities that have not started implementation.
- `In Progress`: Capabilities currently being implemented.
- `Implemented`: Capabilities whose implementation is complete and verified.

Use Markdown checkboxes consistently:

- `[ ]` for Planned and In Progress features.
- `[x]` for Implemented features.

#### Completion criteria

Do not mark a feature as implemented merely because its backend endpoint or database entity exists.

Verify the relevant implementation requirements, which may include:

- Backend behavior.
- Frontend integration.
- Authentication and authorization.
- Validation and error handling.
- Automated tests and relevant verification.

Apply criteria appropriate to the feature. Do not impose irrelevant requirements on every feature.

#### Maintenance

- Add newly identified capabilities to the appropriate domain.
- Move features between sections as their implementation status changes.
- Move completed and verified features into `Implemented`.
- Do not remove completed features simply because implementation is finished.
- Keep planned items accurate; do not list speculative ideas as approved requirements.
- Do not mark existing functionality as implemented without repository evidence.
- Update the inventory when feature implementation meaningfully changes its status.

### Feature documentation workflow

1. Before implementing a feature, consult `FEATURES.md` to understand its current status and existing capabilities.
2. After meaningful feature implementation, update `CHANGELOG.md` under `[Unreleased]`.
3. Update `FEATURES.md` to reflect the feature's new status.
4. If a feature is already documented, update its existing entry instead of creating duplicates.
5. If work is incomplete, keep it under `In Progress`; do not claim completion.
6. If a change does not warrant a changelog entry or feature inventory update, do not create unnecessary documentation changes.

### Anonymous endpoints and UserContext

An endpoint marked `[AllowAnonymous]` must not depend on `UserContext`, regardless of whether a particular property seems harmless or is expected to be available without authentication. Every component on that endpoint's execution path—including handlers, validators, application services, and their dependencies—must remain independent of `UserContext`. This prohibition covers direct and indirect dependencies and every property it exposes, including `UserId`, `GuidUserId`, `SessionId`, `JwtId`, `JwtExpiresAt`, `UserName`, `IsAuthenticated`, `HasClaims`, and any other current-authenticated user property.

When implementing or reviewing an anonymous endpoint, inspect its complete execution path:

1. Controller or endpoint.
2. Request handler.
3. Request validator.
4. Application services.
5. Dependencies invoked by those components.

Identify any direct or indirect `UserContext` dependency in those components and in custom middleware or other application code that executes for the request. The following examples are prohibited anywhere in an anonymous endpoint's execution path:

```csharp
var userId = _userContext.UserId;
var guidUserId = _userContext.GuidUserId;
var sessionId = _userContext.SessionId;
var jwtId = _userContext.JwtId;
var expiresAt = _userContext.JwtExpiresAt;
var userName = _userContext.UserName;
var isAuthenticated = _userContext.IsAuthenticated;
var hasClaims = _userContext.HasClaims;
```

`[AllowAnonymous]` does not automatically prevent custom middleware or application components from executing. When an anonymous endpoint unexpectedly returns 401, first inspect the complete execution path for direct or indirect `UserContext` access before assuming the cause is authentication middleware, token validation, or the endpoint handler itself.

Anonymous endpoints must perform their function without requiring an authenticated user or session context. If an operation needs information to perform its business function, obtain it from an explicitly supplied request value, an independently validated credential, or another appropriate mechanism—not implicitly from `UserContext`.
