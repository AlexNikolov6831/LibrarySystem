# LibrarySystem API

ASP.NET Core 10 Web API for a small library system: catalogue of books grouped by category, members borrowing books on loans, and fines on overdue loans.

Implemented as a coursework project following Clean Architecture, CQRS, and the Repository + Unit of Work patterns.

## Architecture

```
LibrarySystem.API/
├── LibrarySystem.Domain/          # Entities, enums, repository contracts
├── LibrarySystem.Application/     # CQRS commands & queries (MediatR), handlers, response models
├── LibrarySystem.Infrastructure/  # EF Core DbContext, repositories, Unit of Work, migrations
├── LibrarySystemAPI/              # ASP.NET Core host: controllers, DTOs, validators, middleware, JWT
├── LibrarySystem.Application.Tests/  # NUnit + Moq unit tests for the Application layer
├── Database/                      # SQLite database file (created on first run)
└── LibrarySystem.sln
```

The dependency direction follows Clean Architecture: API → Application → Domain; Infrastructure → Application → Domain.

## Tech stack

- .NET 10, C# 14
- EF Core 10 (SQLite by default; SQL Server supported via configuration)
- MediatR 12 (CQRS bus)
- FluentValidation 11
- Swashbuckle (Swagger UI)
- JWT Bearer authentication
- NUnit 4 + Moq (unit tests)

## Running locally

```bash
# Restore + build
dotnet build

# Apply migrations and create the database
dotnet ef database update --project LibrarySystem.Infrastructure --startup-project LibrarySystemAPI

# Run
cd LibrarySystemAPI
dotnet run --launch-profile http
```

Swagger UI is available at `http://localhost:5265/swagger`.

## Database

Two providers are supported. The choice is controlled by `DatabaseProvider` in [appsettings.json](LibrarySystemAPI/appsettings.json):

- `"Sqlite"` (default) — single file at `Database/LibrarySystem.db` next to the solution. No database server required.
- `"SqlServer"` — uses the connection string under `ConnectionStrings:DefaultConnection`. Default points to `(localdb)\MSSQLLocalDB`.

To switch providers, change the setting and regenerate migrations (provider-specific):

```bash
# Delete old provider migrations
rm -rf LibrarySystem.Infrastructure/Migrations

# Generate new ones for the chosen provider
dotnet ef migrations add InitialMigration --project LibrarySystem.Infrastructure --startup-project LibrarySystemAPI
dotnet ef database update --project LibrarySystem.Infrastructure --startup-project LibrarySystemAPI
```

### Schema (6 related tables)

```
Categories 1───* Books
                 │
                 *
                 │
                 LoanItems (composite PK: LoanId+BookId)
                 │
                 *
                 │
                 Loans *───1 Members 1───* Fines
```

## Authentication

JWT Bearer is configured in [Program.cs](LibrarySystemAPI/Program.cs).

- `POST /api/Auth/login` — issues a JWT. Demo credentials: `admin` / `admin`.
- `FinesController` is protected end-to-end with `[Authorize]`. All other controllers are open.

To call protected endpoints from Swagger, click the "Authorize" lock icon and paste `Bearer <token>`.

## Endpoints

| Method | Route | Description | Auth |
|---|---|---|---|
| POST | `/api/Auth/login` | Issue JWT | – |
| GET/POST/PUT/DELETE | `/api/Categories` | Manage book categories | – |
| GET/POST/PUT/DELETE | `/api/Books` | Manage books (with category FK) | – |
| GET/POST/PUT/DELETE | `/api/Members` | Manage library members | – |
| GET/POST/PUT/DELETE | `/api/Loans` | Manage loans (transactional write) | – |
| GET/POST/PUT/DELETE | `/api/Fines` | Manage overdue-fine records | **JWT** |

All controllers use DTOs for input and CQRS commands/queries for the business operations.

## Coursework requirement coverage

| Requirement | Where |
|---|---|
| ASP.NET Core Web API, Clean Architecture, SOLID | Project layout above |
| Full CRUD controller (GET list+by id, POST, PUT, DELETE) | All 5 entity controllers |
| Relational database with 4+ related tables, EF Core + migrations | 6 tables in [LibrarySystemContext](LibrarySystem.Infrastructure/Persistance/LibrarySystemContext.cs) + [Migrations/](LibrarySystem.Infrastructure/Migrations/) |
| At least one transactional operation | [CreateLoanCommandHandler](LibrarySystem.Application/Commands/Handlers/CreateLoanCommandHandler.cs) wraps the loan + items write in `BeginTransaction`/`CommitTransaction` via the UoW |
| Repository + Unit of Work | [LibrarySystem.Infrastructure/Repository/](LibrarySystem.Infrastructure/Repository/) + [UOW/UnitOfWork.cs](LibrarySystem.Infrastructure/UOW/UnitOfWork.cs) |
| CQRS — 2+ Commands and 2+ Queries | [LibrarySystem.Application/Commands](LibrarySystem.Application/Commands/) (15) + [Queries](LibrarySystem.Application/Queries/) (10) |
| FluentValidation + DTO ↔ Domain mapping | [Validators/](LibrarySystemAPI/Validators/) + mapping inside handlers |
| JWT Authentication + protected endpoint | [AuthController](LibrarySystemAPI/Controllers/AuthController.cs) + `[Authorize]` on `FinesController` |
| Global error handling middleware | [ExceptionHandlingMiddleware](LibrarySystemAPI/Middleware/ExceptionHandlingMiddleware.cs) |
| 5+ unit tests for Application layer | 16 tests in [LibrarySystem.Application.Tests](LibrarySystem.Application.Tests/) |

## Running tests

```bash
dotnet test
```

## Example: full flow with curl

```bash
# 1. Create a category and a book
curl -X POST http://localhost:5265/api/Categories -H "Content-Type: application/json" -d "{\"name\":\"Fiction\"}"
curl -X POST http://localhost:5265/api/Books -H "Content-Type: application/json" \
  -d "{\"title\":\"Dune\",\"author\":\"Frank Herbert\",\"price\":12.99,\"categoryId\":1}"

# 2. Create a member and a loan (transactional)
curl -X POST http://localhost:5265/api/Members -H "Content-Type: application/json" \
  -d "{\"maxBooksAllowed\":5,\"isActive\":true,\"enabled\":true}"
curl -X POST http://localhost:5265/api/Loans -H "Content-Type: application/json" \
  -d "{\"memberId\":1,\"loanItems\":[{\"bookId\":1,\"quantity\":1}]}"

# 3. Hit a protected endpoint without a token → 401
curl -i http://localhost:5265/api/Fines

# 4. Log in, capture the token, retry
TOKEN=$(curl -s -X POST http://localhost:5265/api/Auth/login -H "Content-Type: application/json" \
  -d "{\"username\":\"admin\",\"password\":\"admin\"}" | jq -r .token)
curl -H "Authorization: Bearer $TOKEN" http://localhost:5265/api/Fines
```
