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
| 2 | Solution skeleton, MudBlazor layout, CI | ✅ |
| 3 | Database, repositories, Identity | ✅ |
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
git clone https://github.com/antoniokamiri/africa-finance-coach.git
cd africa-finance-coach
dotnet dev-certs https --trust      # once per machine: trust the local HTTPS certificate
dotnet tool restore                 # installs the pinned dotnet-ef tool
dotnet tool run dotnet-ef database update -p src/ChatBot.Infrastructure -s src/ChatBot.Web   # creates the LocalDB database
dotnet build ChatBot.slnx
dotnet test
dotnet run --project src/ChatBot.Web --launch-profile https
```

Then open https://localhost:7012. In development, registration shows the email-confirmation link on screen, and password-reset links are written to the console (look for `[DEV EMAIL]`). Secret setup (`dotnet user-secrets`) will be added when the app needs secrets.

## Solution layout

| Project | Role |
|---|---|
| `src/ChatBot.Domain` | Entities and business rules (no dependencies) |
| `src/ChatBot.Application` | Services and interfaces |
| `src/ChatBot.Infrastructure` | Database, external APIs, AI |
| `src/ChatBot.Web` | Blazor UI (MudBlazor) and account pages |
| `tests/ChatBot.Tests` | xUnit tests |

## Secrets

No secrets are stored in this repository. Locally we use [.NET user secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets); in CI and hosting we use the platform's secret store.

## License

[MIT](LICENSE)
