# TOTVS Technical Challenge — Full Stack Product Catalog

A small full stack product CRUD application demonstrating **rich domain modeling**, **DDD**, **SOLID**, and **Clean Architecture** on the backend, and **Angular 21** with **reactive forms** and **RxJS** on the frontend.

## Objective

Provide listing, creation, editing, and deletion of products through a REST API and a single-page application.

## Repository layout

| Path | Description |
|------|-------------|
| [`backend/`](backend/) | .NET 10 solution (Domain, Application, Infrastructure, API); see [`backend/README.md`](backend/README.md) for run commands |
| [`frontend/`](frontend/) | Angular 21 SPA (standalone components, lazy routes); see [`frontend/README.md`](frontend/README.md) for scripts and env |

## Architecture (backend)

### Layering and dependency rule

Dependencies point **inward**: the domain knows nothing about infrastructure; the API depends on application abstractions and composes infrastructure via DI.

### DDD building blocks

| Concept | Usage in this solution |
|---------|-------------------------|
| **Aggregate root** | `Product` encapsulates identity and state transitions (`Rename`, `ChangePrice`, `UpdateDescription`). Factories and methods enforce invariants instead of exposing setters. |
| **Value objects** | `ProductName`, `ProductPrice`, and `ProductDescription` validate format and ranges on creation; they avoid primitive obsession for concepts that have rules. |
| **Application services** | `ProductApplicationService` orchestrates use cases, maps commands to domain operations, and persists via `IProductRepository`. |
| **Repository port** | `IProductRepository` lives in Application; Infrastructure implements it with EF Core. |
| **Anti-corruption** | HTTP contracts (`CreateProductRequest`, `UpdateProductRequest`) stay in the API project; application commands carry validated inputs into the domain. |

### Persistence (EF Core)

- **Provider:** `Microsoft.EntityFrameworkCore.InMemory` — see `AddInfrastructure` / `UseInMemoryDatabase` in [`DependencyInjection.cs`](backend/src/ProductCatalog.Infrastructure/DependencyInjection.cs).
- **Mapping:** `ProductConfiguration` uses the relational fluent API (`ToTable`, `HasColumnName`, complex properties) so value objects sit in the same store as `Product`; `Microsoft.EntityFrameworkCore.Relational` is referenced for those APIs.

### SOLID (how it maps here)

| Principle | Example |
|-----------|---------|
| **S**ingle responsibility | One application service focused on product use cases; controllers only translate HTTP to commands/queries. |
| **O**pen / **L**iskov | New persistence implementations can replace `ProductRepository` without changing domain rules. |
| **I**nterface segregation | `IProductRepository` exposes only persistence operations the application needs. |
| **D**ependency inversion | Application depends on `IProductRepository`; Infrastructure supplies the concrete EF-backed implementation. |

### Error handling (API)

- `DomainException` → HTTP **400** with `ProblemDetails`.
- `NotFoundException` (application) → HTTP **404** with `ProblemDetails`.
- Any other exception → HTTP **500** with `ProblemDetails` (details include the message in **Development**).
- Implemented via `IExceptionHandler` (`GlobalExceptionHandler`).

### CORS and middleware order

`UseCors()` is registered **before** `UseExceptionHandler()` so error responses still include CORS headers and the browser can read the JSON body from the SPA origin (`http://localhost:4200`).

### API contract

Base URL (development): `http://localhost:5133/api` (see [`launchSettings.json`](backend/src/ProductCatalog.Api/Properties/launchSettings.json)).

| Method | Path | Description |
|--------|------|----------------|
| `GET` | `/products` | List all products |
| `GET` | `/products/{id}` | Get one product |
| `POST` | `/products` | Create (`CreateProductRequest` body) |
| `PUT` | `/products/{id}` | Update (`UpdateProductRequest` body) |
| `DELETE` | `/products/{id}` | Delete |

**JSON** uses **camelCase** property names (`id`, `name`, `price`, `description`).

Example create body:

```json
{
  "name": "Keyboard",
  "price": 199.9,
  "description": "Mechanical keyboard"
}
```

## Architecture (frontend)

| Topic | Choice |
|-------|--------|
| **Framework** | Angular **21** (`@angular/core` ^21.2), standalone APIs |
| **HTTP** | `HttpClient` with `provideHttpClient(withFetch())` |
| **State** | Component `signal()` for list loading/error/data; RxJS for HTTP streams (`finalize`, etc.) |
| **Forms** | Reactive forms (`FormBuilder`, validators) on create/edit |
| **Routing** | Lazy-loaded routes: `/products`, `/products/new`, `/products/:id/edit` |
| **Environments** | `environment.ts` / `environment.development.ts` with `fileReplacements` for development builds |
| **Styling** | CSS variables in [`frontend/src/styles/_tokens.scss`](frontend/src/styles/_tokens.scss); shared layout and controls in [`frontend/src/styles/_shared.scss`](frontend/src/styles/_shared.scss); feature components keep only page-specific rules (e.g. product table) |

CORS on the API allows `http://localhost:4200` and `https://localhost:4200`.

## Run and test

### Backend

```bash
cd backend
dotnet restore
dotnet run --project src/ProductCatalog.Api/ProductCatalog.Api.csproj
```

Swagger UI: `http://localhost:5133/swagger` (exposed in all environments).

**Tests:**

```bash
cd backend
dotnet test
```

Includes integration tests (`ProductCatalog.Api.Tests`) using `WebApplicationFactory` and an isolated EF Core in-memory database (unique name per run via configuration).

### Frontend

```bash
cd frontend
npm install
npm start
```

App: `http://localhost:4200` (default Angular dev server).

**Tests** (Vitest via `ng test`):

```bash
cd frontend
npm test
```

Use `ng test --watch=false` for a single run in CI-style environments. Includes integration tests in `products.integration.spec.ts` (Vitest with Jasmine-style `describe`/`it`/`expect`).

## Design trade-offs (explicit)

1. **Application layer:** Product use cases are centralized in `ProductApplicationService` (no extra orchestration library).
2. **Persistence:** EF Core in-memory provider for local runs and tests — fine for the challenge; not a durability choice for production.
3. **API ↔ domain:** The API project references `ProductCatalog.Domain` for `DomainException` handling in `GlobalExceptionHandler`.
4. **Delete confirmation:** [`ConfirmDialogComponent`](frontend/src/app/shared/confirm-dialog/confirm-dialog.component.ts) is a small standalone dialog.

This README documents the intentional architectural choices for reviewers and maintainers.
