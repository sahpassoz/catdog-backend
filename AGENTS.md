---
description: Backend-specific Antigravity agent rules for catdog-backend (.NET 6 / ASP.NET Core / EF Core / SQL Server).
---

# `catdog-backend` — Agent Rules & Architecture Guide

## 1. Project Structure

Solution: `catdog-backend.sln` (.NET `net6.0`, `<Nullable>enable</Nullable>`, `<ImplicitUsings>enable</ImplicitUsings>`)

- **`catdog-backend-api/`**: ASP.NET Core Web API host (`Program.cs`, `Controllers/`, `GoogleOAuthHelper.cs`, `wwwroot/googleauth-helper.js`).
- **`catdog-backend-domain/`**: EF Core `Context`, SQL Server migrations (`Migrations/`), domain entities (`models/`), and service layer (`services/`).
- **`catdog-backend-tests/`**: xUnit test suite (`catdog-backend-tests.csproj`).

## 2. SDD Compliance for Backend Changes

Before changing domain entities, migrations, controllers, auth, or services:
1. Reference or create the corresponding feature spec under `../specs/<NNN>-<slug>/` (use the `sdd-workflow` skill).
2. Document every API endpoint (method, route, request/response DTOs, status codes, auth requirement) and EF Core migration delta in `plan.md`.
3. If an endpoint contract changes, activate `catdog-fullstack-contract` to keep `catdog-frontend` aligned.

## 3. Target Engineering Standards (When Implementing Improvements)

- **Dependency Injection**: Register all domain services (`AddScoped<I*Service, *Service>()`) in `Program.cs`. Never leave controller-injected services unregistered.
- **Thin Controllers & Service Layer**: Controllers must NEVER query `Context` directly (`_context.X.ToList()`). Route all reads and writes through async service methods returning DTOs/results.
- **DTOs & Validation**: Do not expose EF Core entity classes directly in controller request/response bodies. Define dedicated Request/Response DTOs with DataAnnotations or FluentValidation and return `400 Bad Request` / `404 Not Found` / `201 Created` appropriately.
- **Async/Await**: Use `async Task<ActionResult<...>>` and EF Core async methods (`ToListAsync`, `FindAsync`, `SaveChangesAsync`) with `CancellationToken` propagation.
- **Clean Entity Modeling**:
  - Use explicit foreign key properties alongside navigation properties (e.g., `UsuarioId`, `AnimalId`, `TipoEventoId`, `EntidadeId`).
  - Use proper numeric/value types (e.g., `decimal` for weight `Peso`, not `string`).
  - Respect `<Nullable>enable</Nullable>` — initialize non-nullable strings or mark optional properties nullable (`string?`) to eliminate CS8618 warnings.
- **Auth, CORS & Configuration**:
  - Fix and standardize configuration keys (`Authentication:Google`, never `Authectication:Google`).
  - Configure CORS explicitly from configuration for the Angular frontend origin.
  - Enable `app.UseStaticFiles()` if serving `wwwroot/googleauth-helper.js`.
  - Never hardcode secrets in `appsettings.json`; use User Secrets or environment variables.
- **Migrations**: Whenever modifying `models/` or `Context.cs`, create a descriptive EF Core migration (`dotnet ef migrations add <Name> --project catdog-backend-domain --startup-project catdog-backend-api`) and note it in `plan.md`.
- **Testing**: Add xUnit tests in `catdog-backend-tests/` for every new or modified service behavior, validation rule, and edge case.

## 4. Known Technical Debt (Baseline)

Track and resolve these via SDD specs (see `../specs/000-baseline-architecture.md`):
- Services (`AnimalService`, `EntidadeService`, `EventoService`, `UsuarioService`) are stubs throwing `NotImplementedException` and are not registered in DI.
- `models/ Evento.cs` has a leading space in its filename.
- `Entidade` and `TipoEvento` models only define `Id`.
- `Program.cs` has `"Authectication:Google"` typo, `"wellship_svc_app"` Swagger title, missing CORS, and leftover `WeatherForecast` template files.

## 5. Verification Commands

Run inside `catdog-backend/`:
```powershell
dotnet restore
dotnet build --no-restore
dotnet test --no-build --verbosity normal
```
