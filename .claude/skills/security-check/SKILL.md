---
name: security-check
description: Run the project's security checklist on the current branch before opening a pull request (secrets, authorisation in services, input validation, raw HTML, logging, headers, cookies, rate limits, dependencies, AI and data-collector rules). Use when the user asks for a security check, says "before the PR", or asks whether a change is safe.
---

# Security check before a pull request

Review the changes on this branch (`git diff main...HEAD` plus uncommitted changes). For each item, report **OK**, **Problem** (file:line and the fix) or **N/A**. Finish with a short summary and fix problems only after the user agrees.

## 1. Secrets (public repository)
- No API keys, passwords, tokens or connection strings with credentials in code, `appsettings*.json`, tests or docs.
  Search the diff for: `key`, `secret`, `password`, `token`, `pwd=`, `User Id=`, `sk-`, `ghp_`.
- New secrets are read from configuration and documented as `dotnet user-secrets set ...`. Nothing secret is printed in logs.
- `git log -p main..HEAD` contains no secret that was added and later removed (it would still be in history).

## 2. Authorisation (OWASP A01)
- Pages that need login have `[Authorize]`; **and** the service checks `ICurrentUser` (UI hiding is not enough).
- Services never take a user id from the UI. Queries for user-owned data filter by the current user's id.
- There is a test showing user A cannot read or change user B's data.

## 3. Injection and input (A03)
- EF Core LINQ only. No `FromSqlRaw`/`ExecuteSqlRaw` with concatenated or interpolated strings.
- Inputs have length limits and validation (data annotations or checks in the entity/service).
- No `MarkupString` or `@((MarkupString)...)` for user input, AI output or collected data.

## 4. Web settings (A05)
- `SecurityHeadersMiddleware` unchanged or tightened. No new inline `<script>`, no `'unsafe-inline'` for scripts.
- Cookies stay `__Host-`, Secure, HttpOnly. Antiforgery still on for forms (`<AntiforgeryToken />` in POST forms).
- New sensitive POST endpoints are added to `Security/AuthRateLimiting.cs` (or the chat limiter).

## 5. Identity (A07)
- Password rules and lockout in `Security/PasswordRules.cs` are not weakened. `lockoutOnFailure: true` on password sign-in.
- Identity pages under `Components/Account` stay static (no MudBlazor, no interactive render mode).

## 6. Logging and privacy
- No chat message text, email addresses or other personal data, passwords, tokens or reset links logged (reset links only in `DevelopmentEmailSender`). CodeQL flags "Exposure of private information".
- Only the personal data the feature needs is stored. User-owned tables cascade-delete with the account.

## 7. Dependencies (A06)
- New packages are added in `Directory.Packages.props`, are stable, and are well maintained.
- `dotnet list package --vulnerable --include-transitive` shows nothing.

## 8. AI and data collection (when touched)
- System prompt only in its one place; user text is never concatenated into instructions without delimiting.
- AI tools are read-only and return only what is needed. Chat has size, history and per-user usage limits.
- Data collector calls only allowlisted domains and validates data before saving.

## 9. Final checks
```
dotnet build ChatBot.slnx
dotnet test
dotnet format ChatBot.slnx --verify-no-changes
dotnet list package --vulnerable --include-transitive
```
