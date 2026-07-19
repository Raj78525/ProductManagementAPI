# Product Management API

A .NET 8 ASP.NET Core Web API for managing products. It uses SQL Server, Entity Framework Core, JWT authentication with refresh tokens, FluentValidation, AutoMapper, Swagger, Serilog, and xUnit tests.

## Setup

Install the .NET 8 SDK and SQL Server (or use Docker). Update `src/API/appsettings.json` if your SQL Server connection differs from the default.

```powershell
dotnet restore ProductManagementAPI.sln
dotnet build ProductManagementAPI.sln
dotnet run --project src/API/API.csproj
```

The API applies its included EF Core migration and creates two development users on startup.

## Migrations

The initial migration is in `src/Infrastructure/Migrations`. To add later migrations, install the EF CLI and run:

```powershell
dotnet ef migrations add MigrationName --project src/Infrastructure --startup-project src/API
dotnet ef database update --project src/Infrastructure --startup-project src/API
```

## Docker

```powershell
docker compose up --build
```

The API is available at `http://localhost:8080` and Swagger is at `/swagger`. SQL Server is exposed on port 1433.

## Authentication

Seeded accounts:

| User | Password | Role |
| --- | --- | --- |
| admin | Admin@123 | Admin |
| user | User@123 | User |

Call `POST /api/auth/login` with a username and password. Use the returned access token in Swagger's **Authorize** dialog as `Bearer {token}`. Send the refresh token to `POST /api/auth/refresh` to get a new token pair. Refresh tokens are stored in SQL Server and replaced when used.

## Endpoints

| Method | Endpoint | Access |
| --- | --- | --- |
| POST | `/api/auth/login` | Anonymous |
| POST | `/api/auth/refresh` | Anonymous |
| GET | `/api/v1/products?page=1&pageSize=10` | Admin, User |
| GET | `/api/v1/products/{id}` | Admin, User |
| POST | `/api/v1/products` | Admin |
| PUT | `/api/v1/products/{id}` | Admin |
| DELETE | `/api/v1/products/{id}` | Admin |

The product list returns `totalCount`, `currentPage`, `pageSize`, and `data`.

## Tests

```powershell
dotnet test ProductManagementAPI.sln
```

The application tests cover product service get, create, update, and delete operations with Moq. The API test uses `WebApplicationFactory` to verify the Swagger endpoint.
