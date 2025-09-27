# Reports Challenge — .NET 9, Clean Architecture

A minimal backend service that exposes an API to manage **Reports** with SQL Server, Entity Framework Core, a stored procedure for filtered queries, and a **mocked Azure Key Vault** secret provider.

> Goal: demonstrate clean layering, async data access, secret retrieval abstraction, and a simple REST API with GET filter and POST create.

---

## Tech Stack

- **.NET 9** / ASP.NET Core Web API
- **Entity Framework Core** (SQL Server)
- **SQL Server LocalDB** (for development)
- **Stored Procedure**: `dbo.usp_GetReportsByStatus`
- **Secret Provider (mock)**: `ISecretProvider` + `MockSecretProvider`

---

## Solution Structure

```
/ReportsChallenge
  /src
    /Reports.Domain          # Entities / domain model
    /Reports.Application     # DTOs, interfaces, use cases (services)
    /Reports.Infrastructure  # EF Core DbContext, repositories, secret provider
    /Reports.WebApi          # ASP.NET Core API (controllers, DI, swagger)
  /database
    /sql
      ReportsDb.setup.seed.sql  # DB creation + schema + SP + random seed
  README.md
```

**Layers**
- **Domain**: `Report` entity.
- **Application**: DTOs (`CreateReportRequest`), contracts (`IReportService`, `IReportRepository`), and `ReportService`.
- **Infrastructure**: `AppDbContext`, EF repository, and `MockSecretProvider` simulating Azure Key Vault.
- **WebApi**: DI wiring, controllers, Swagger.

---

## Database & Seed

Use the provided script to create the database, table, stored procedure, and seed **100 random reports**:

- File: `database/sql/ReportsDb.setup.seed.sql`  
- If you don’t have it yet, download from the ChatGPT message and place it in that folder.

**Run with SQL Server Object Explorer (Visual Studio):**
1. Connect to `(localdb)\MSSQLLocalDB`.
2. `New Query` → open `ReportsDb.setup.seed.sql`.
3. Execute (F5).

**Run with `sqlcmd`:**
```bash
sqlcmd -S (localdb)\MSSQLLocalDB -i ".\database\sql\ReportsDb.setup.seed.sql"
```

The script is **idempotent**: it creates the DB if missing, ensures defaults on columns, (re)creates the stored procedure, and inserts random data via a CTE.

---

## Configuration (Connection String / Secret)

We simulate Azure Key Vault with `ISecretProvider`. By default, the `MockSecretProvider` reads from:

1. `appsettings.json` → `Secrets:ReportsDb` or `ConnectionStrings:ReportsDb`
2. Environment variable named `ReportsDb`

**Example `appsettings.json` snippet (WebApi):**
```json
{
  "ConnectionStrings": {
    "ReportsDb": "Server=(localdb)\\\\MSSQLLocalDB;Database=ReportsDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  },
  "Secrets": {
    "ReportsDb": "Server=(localdb)\\\\MSSQLLocalDB;Database=ReportsDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  }
}
```

---

## Build & Run

### Prerequisites
- .NET 8 SDK
- SQL Server Express **LocalDB** (or a full/remote SQL Server)
- Visual Studio 2022 (recommended) or CLI

### Visual Studio
1. Open the solution.
2. Ensure the seed SQL was executed.
3. Set `Reports.WebApi` as **Startup Project**.
4. `F5` to run — Swagger UI will open.

### CLI
```bash
cd src/Reports.WebApi
dotnet restore
dotnet run
```
Swagger UI will be available at `https://localhost:<port>/swagger`.

---

## API Reference

### GET `/api/reports?status={status}`
- **Query**: `status` optional (`Active` | `Archived`)
- **Behavior**: If `status` is provided, the repository uses the **stored procedure**; otherwise returns all reports (ordered by `CreatedDate` DESC).

**Example**
```bash
curl "https://localhost:5001/api/reports?status=Active"
```

### POST `/api/reports`
- **Body**
```json
{
  "title": "Daily Summary",
  "content": "All green",
  "status": "Active"
}
```
- **Responses**
  - `201 Created` with the created `Report`
  - `400 Bad Request` when validation fails

**Example**
```bash
curl -X POST "https://localhost:5001/api/reports" ^
  -H "Content-Type: application/json" ^
  -d "{ \"title\": \"Daily Summary\", \"content\": \"All green\", \"status\": \"Active\" }"
```

---

## Implementation Notes

- All data operations are `async/await`.
- Clean layering (Controllers → Service → Repository → DbContext).
- SP executed via `FromSqlInterpolated` to parameterize inputs.
- Simple validation (DataAnnotations + status whitelist).
- Secrets are **not** fetched from Azure Key Vault in this challenge; a mock provider is used instead (swap it out in production).

---

## Troubleshooting

- **LocalDB instance not found**: Install SQL Server Express LocalDB and ensure `(localdb)\\MSSQLLocalDB` exists.
- **Cannot insert NULL into column 'Status'**: Use the latest seed script — it enforces defaults and uses `CASE` instead of `CHOOSE` to avoid `NULL`.
- **Login/SSL issues**: Add `TrustServerCertificate=True` to the connection string in dev, or configure a proper certificate.

---

## Next Steps (if extending)
- Add EF Core migrations and remove manual schema scripts.
- Introduce FluentValidation for richer validation.
- Add paging/sorting to `GET /api/reports`.
- Add integration tests using `WebApplicationFactory` and a Testcontainer SQL Server.

---

## License
MIT (or your preferred license).
