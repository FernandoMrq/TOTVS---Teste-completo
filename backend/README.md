# Product Catalog — Backend

.NET **10** Web API for product CRUD, structured with Clean Architecture (Domain, Application, Infrastructure, API). See the [repository root README](../README.md) for layering, DDD usage, error handling, and the full API contract.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)

## Run the API

```bash
cd backend
dotnet restore
dotnet run --project src/ProductCatalog.Api/ProductCatalog.Api.csproj
```

- **Swagger UI:** http://localhost:5133/swagger  
- **API base (default):** http://localhost:5133/api  

HTTP profiles and URLs are defined in [`src/ProductCatalog.Api/Properties/launchSettings.json`](src/ProductCatalog.Api/Properties/launchSettings.json).

## Tests

```bash
cd backend
dotnet test
```

Integration tests live in `ProductCatalog.Api.Tests` (`WebApplicationFactory`, isolated EF Core in-memory store per factory instance).