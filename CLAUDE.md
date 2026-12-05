# CLAUDE.md

Guidance for Claude Code working in this repository. Keep it short and up to date.

## Purpose
Learning project: an AI financial-coaching chatbot (Blazor, .NET 10) with a public page of African financial indicators. The owner is learning AI integration and CI/CD, so explain new concepts and work one phase at a time, stopping for approval.

## Solution structure (`ChatBot.slnx`; projects in `src/`, tests in `tests/`)
- `ChatBot.Domain`: entities, no dependencies
- `ChatBot.Application`: services, interfaces (repositories, AI), DTOs; depends on Domain
- `ChatBot.Infrastructure`: EF Core, repositories, Identity store, OpenAI client, data collectors; depends on Application and Domain
- `ChatBot.Web`: Blazor Web App (Interactive Server, global), MudBlazor UI, Identity account pages. Until Phase 3, the Identity `DbContext` still lives in `Web/Data`.
- `ChatBot.Tests`: xUnit v3 on Microsoft Testing Platform; web integration tests use `WebApplicationFactory<Program>` with an `https://localhost` base address.
- Shared settings: `Directory.Build.props` (net10.0, warnings as errors), `Directory.Packages.props` (all NuGet versions, central package management), `global.json` (SDK + test runner).

## Commands
```
dotnet build ChatBot.slnx
dotnet test
dotnet format ChatBot.slnx --verify-no-changes
dotnet run --project src/ChatBot.Web --launch-profile https   # https://localhost:7012
dotnet ef migrations add <Name> -p src/ChatBot.Infrastructure -s src/ChatBot.Web
```
SDK pinned to .NET 10 via `global.json` (a .NET 11 preview SDK is also installed on the dev machine). CI (`.github/workflows/ci.yml`) runs restore, format check, Release build and tests on every PR.

## Architecture rules
- UI components never use `DbContext`; they call Application services only.
- Repositories live in Infrastructure, behind interfaces defined in Application.
- Authorisation checks happen in the service layer (e.g. a user can only access their own conversations), not only in the UI.
- Web pages read indicator data from the database only, never from external sources at page load.
- System prompt for the chatbot lives in one place (to be defined in Phase 7).
- Identity pages (`Components/Account/**`) use STATIC rendering (`[ExcludeFromInteractiveRouting]`) and `AccountLayout`: plain HTML + Bootstrap, no MudBlazor components (MudBlazor does not support static rendering). Everything else is interactive and uses MudBlazor via `MainLayout`.
- Theme colours live in `Web/Theme/AppTheme.cs` (mirrored for account pages in `wwwroot/app.css`).

## Conventions
- C# latest, nullable enabled, file-scoped namespaces, async all the way (`Async` suffix, pass `CancellationToken`).
- Use the latest stable package versions compatible with net10.0 (EF Core and Identity: 10.0.x line).
- Workflow: feature branch → pull request → CI green → merge to `main`.
- Line endings are LF everywhere (`.gitattributes`, `.editorconfig`); run `dotnet format` before committing.
- Add packages by adding a `<PackageVersion>` to `Directory.Packages.props` and a version-less `<PackageReference>` to the project.

## Security rules (always)
- Public repository: never commit API keys, passwords or connection strings with credentials. Use `dotnet user-secrets` locally.
- EF Core LINQ / parameterised queries only; no string-built SQL.
- Never render raw HTML (`MarkupString`) from user input, AI output or collected data.
- Do not log secrets or chat message content.
- Security headers (CSP `script-src 'self'`, no inline scripts) are set in `Web/Security/SecurityHeadersMiddleware.cs`; keep tests in `WebAppTests` passing. Auth and antiforgery cookies are `__Host-`, Secure, HttpOnly.
- AI tools are read-only and limited to what they need. Data collector calls only allowlisted domains.
