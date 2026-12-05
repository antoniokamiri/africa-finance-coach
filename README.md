# Africa Finance Coach

A learning project: an AI financial-coaching chatbot built with Blazor and .NET 10.

- **Public home page**: how Africa and five countries (Kenya, South Africa, Morocco, Egypt, Nigeria) perform on saving, investing and financial-growth indicators, using official data (World Bank Indicators API).
- **Accounts**: register, log in and reset your password with ASP.NET Core Identity.
- **Experience level**: Starter, Intermediate or Expert. The chatbot adapts its language to your level.
- **Chatbot**: budgeting, saving and investing education with streaming replies. When it quotes country figures, they come from our database with year and source.

> **Disclaimer:** this app gives general financial education, not licensed financial advice.

## Status

Work in progress. Built in phases; see `CLAUDE.md` for the architecture.

| Phase | Topic | Status |
|---|---|---|
| 1 | Git, GitHub, docs | ✅ |
| 2 | Solution skeleton, MudBlazor layout, CI | ⏳ |
| 3 | Database, repositories, Identity | ⏳ |
| 4 | Data collection | ⏳ |
| 5 | Home page charts | ⏳ |
| 6 | Experience levels | ⏳ |
| 7 | AI chatbot | ⏳ |
| 8 | Security review | ⏳ |
| 9 | Deployment | ⏳ |

## Tech stack

.NET 10 (LTS) · Blazor Web App (Interactive Server) · MudBlazor · EF Core + SQL Server · ASP.NET Core Identity · Microsoft.Extensions.AI + OpenAI · xUnit

## Getting started

Prerequisites: .NET 10 SDK, SQL Server LocalDB (comes with Visual Studio), Git.

```bash
git clone <this repository's URL>
cd <repository folder>
dotnet build
dotnet test
```

Run instructions and secret setup (`dotnet user-secrets`) will be added as the app grows.

## Secrets

No secrets are stored in this repository. Locally we use [.NET user secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets); in CI and hosting we use the platform's secret store.

## License

[MIT](LICENSE)
