# Repository Agent Instructions

This is the repository-level starting point for coding agents working in HelpDesk. Before making substantial changes, read the root [SKILL.md](SKILL.md) for detailed project structure, conventions, development and test workflows, CI guidance, and security-sensitive practices.

## Repository Map

- `src/backend/`: ASP.NET Core API and its unit and integration test projects, plus `HelpDesk.slnx`.
- `frontend/`: Angular client.
- `.github/`: GitHub Actions workflows and Dependabot configuration.
- `docker/`: API and frontend Dockerfiles plus Nginx configuration; root `docker-compose.yml` orchestrates the local services.
- Root documentation includes `rEADME.md`, `SECURITY.md`, and `SKILL.md`; root configuration includes `.gitignore`, `.dockerignore`, `global.json`, and `dotnet-tools.json`.

## Changelog and feature inventory

- Maintain the root-level [`CHANGELOG.md`](CHANGELOG.md), a chronological record of notable HelpDesk changes throughout development and releases. Update meaningful feature, improvement, bug-fix, and security work under `[Unreleased]`; detailed categories and maintenance rules are in [SKILL.md](SKILL.md#changelog-and-feature-inventory).
- Maintain the root-level [`FEATURES.md`](FEATURES.md), a living inventory of HelpDesk's planned, in-progress, and implemented capabilities. Synchronize it with actual implementation progress and move completed, verified features into `Implemented`.
- For feature-related planning, implementation, review, or completion, treat both documents as mandatory references and follow the detailed conventions and workflow in [SKILL.md](SKILL.md#changelog-and-feature-inventory).

## Working Flow

1. Start at the repository root and read this file, then consult [SKILL.md](SKILL.md) for the applicable project guidance.
2. Before changing a subdirectory, check for a more specific `AGENTS.md` there and inspect the relevant implementation and neighboring tests.
3. Make the smallest change that addresses the task and keep unrelated work untouched.
4. Run the relevant verification described in `SKILL.md`; report checks that could not be run and why.

## API Documentation Standards

The authoritative guide for OpenAPI-compliant endpoint documentation is [`docs/API_CONVENTIONS.md`](docs/API_CONVENTIONS.md), covering operation descriptions, summaries, parameters, request and response documentation, and relevant metadata. The general reference for HelpDesk API documentation, design decisions, and API-level documentation expectations is [`docs/API_DESIGN.md`](docs/API_DESIGN.md).

Consult both documents when creating, modifying, or reviewing API endpoints and their documentation. Compliance with the applicable conventions is mandatory.

For API integration tests, inspect and reuse the established `Fixtures/` and `TestData/` patterns before adding helpers or test infrastructure. Integration-test classes sharing `HelpDeskApplicationFactory` and its database must join the `IntegrationTestCollection` collection, which owns the shared factory; do not add `IClassFixture<HelpDeskApplicationFactory>` or create individual factory fixtures. This convention applies only to tests sharing that factory and database. The canonical guidance, including the current factory and test-data responsibilities, is in the integration-testing section of [SKILL.md](SKILL.md).

## Anonymous endpoint convention

Endpoints marked `[AllowAnonymous]` and every component in their execution paths must remain independent of `UserContext`, including direct and indirect access to every property, such as `UserId`, `GuidUserId`, `SessionId`, `JwtId`, `JwtExpiresAt`, `UserName`, `IsAuthenticated`, `HasClaims`, and any other current-authenticated user property. Inspect the complete path when implementing or investigating these endpoints; when diagnosing an unexpected 401, check for `UserContext` access first. See [Anonymous endpoints and UserContext](SKILL.md#anonymous-endpoints-and-usercontext) for the detailed rule and review guidance.
