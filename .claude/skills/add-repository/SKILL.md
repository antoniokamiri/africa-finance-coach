---
name: add-repository
description: Add a new entity with its repository, service and tests the project's way (Domain entity, Application interface + service, Infrastructure EF Core repository + configuration + migration, DI registration, unit/SQLite tests). Use when the user asks to store a new kind of data, add a table, or add a repository/service.
---

# Add an entity, repository and service

Follow the pattern used by `UserProfile` (read those files first as the reference):
`src/ChatBot.Domain/Profiles/`, `src/ChatBot.Application/Abstractions/IUserProfileRepository.cs`,
`src/ChatBot.Application/Profiles/`, `src/ChatBot.Infrastructure/Repositories/UserProfileRepository.cs`,
`src/ChatBot.Infrastructure/Persistence/Configurations/UserProfileConfiguration.cs`.

## Steps

1. **Domain entity** in `src/ChatBot.Domain/<Feature>/`
   - `sealed` class, private setters, a private parameterless constructor for EF Core.
   - Public constructor and methods validate input and keep the entity valid (throw `ArgumentException`).
   - Pass times in (`DateTimeOffset nowUtc`); never call `DateTime.Now` inside the entity.
   - No references to EF Core, Identity or ASP.NET Core.

2. **Repository interface** in `src/ChatBot.Application/Abstractions/I<Entity>Repository.cs`
   - Only the queries the services need. Every method is async and takes a `CancellationToken`.

3. **Service** in `src/ChatBot.Application/<Feature>/`
   - Interface + `sealed` implementation, using primary constructor injection.
   - **Authorisation lives here:** get the user id from `ICurrentUser`, throw `NotAuthenticatedException` if null,
     and only ever load/change rows owned by that user. Never accept a user id from the UI.
   - Return DTO records, not entities.
   - Register in `src/ChatBot.Application/DependencyInjection.cs` (`AddScoped`).

4. **EF Core** in `src/ChatBot.Infrastructure/`
   - `DbSet<T>` property on `Persistence/AppDbContext.cs`.
   - `Persistence/Configurations/<Entity>Configuration.cs` (`internal sealed`, `IEntityTypeConfiguration<T>`): table name,
     max lengths, required fields, indexes, foreign keys (cascade delete from `ApplicationUser` for user-owned data), enums as strings.
   - Repository `Repositories/<Entity>Repository.cs`: `internal sealed`, inject `IDbContextFactory<AppDbContext>`,
     create one short-lived context per method, `AsNoTracking()` for reads. LINQ only, no raw SQL strings.
   - Register in `src/ChatBot.Infrastructure/DependencyInjection.cs`.

5. **Migration** (from the repository root):
   ```
   dotnet tool run dotnet-ef migrations add <Name> -p src/ChatBot.Infrastructure -s src/ChatBot.Web -o Persistence/Migrations
   dotnet tool run dotnet-ef database update -p src/ChatBot.Infrastructure -s src/ChatBot.Web
   ```
   Read the generated migration and check column types, nullability and delete behaviour.

6. **Tests** in `tests/ChatBot.Tests/`
   - `Domain/<Entity>Tests.cs`: validation rules.
   - `Application/<Service>Tests.cs`: with fakes (`TestSupport/FakeCurrentUser`, an in-memory repository); include
     an anonymous-user test and a "user A cannot see or change user B's data" test.
   - `Infrastructure/<Entity>RepositoryTests.cs`: with `TestSupport/SqliteTestDatabase`; constraints and cascade deletes.

7. **Finish**: `dotnet build ChatBot.slnx`, `dotnet test`, `dotnet format ChatBot.slnx`, then update `CLAUDE.md` if a rule changed.
   Explain to the user what was added and why, in simple language.
