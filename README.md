# BookStore Backend

ASP.NET Core Web API (.NET 8) backend for the Bookstore design: layered architecture with EF Core + PostgreSQL 17 and JWT auth.

## Run it
**Everything in Docker (API + Postgres):**
```bash
docker compose up --build
```
- API + Swagger: http://localhost:8080/swagger
- Postgres: `localhost:5433` (user `bookstore`, password `bookstore`, db `bookstore_db`)
- Migrations are applied automatically when the API starts.

**API from your IDE, DB in Docker:**
```bash
docker compose up -d postgres
dotnet run --project BookStore.API
```
`appsettings.json` already points at `localhost:5433`.

## Migrations
DbContext lives in `BookStore.RepositoryLayer`; `BookStore.API` is the startup project.
```bash
dotnet tool install --global dotnet-ef   # once
dotnet ef migrations add <Name> --project BookStore.RepositoryLayer --startup-project BookStore.API
```
Only add migrations on `dev` (or coordinate first) so feature branches never conflict on the model snapshot.

## Data access
Services use the generic repository instead of one repository class per table:
```csharp
public class BookBL(IGenericRepository<BookEntity> books) { ... }
```
`Add` / `Update` / `Remove` only stage changes; call `SaveChangesAsync()` to commit. All repositories in a request share one DbContext, so one `SaveChangesAsync()` commits everything atomically.

## Projects
| Project | Responsibility |
|---|---|
| `BookStore.API` | Controllers, Program.cs, configuration, middleware |
| `BookStore.BusinessLayer` | Service interfaces + implementations (business rules) |
| `BookStore.RepositoryLayer` | Entities, DbContext, repositories, migrations |
| `BookStore.ModelLayer` | DTOs (request/response models) |

Reference flow: `API → BusinessLayer → RepositoryLayer`; `ModelLayer` is shared.

## Branching
- `main`: stable, finished code
- `dev`: integration branch, where features merge
- `feature/<module>`: one branch per module, cut from `dev`; open a PR back into `dev`

## Modules
| Branch | Modules | Owner |
|---|---|---|
| `feature/user-auth` | User (register, login, forgot/reset password) + Address | Dhruv |
| `feature/book` | Book (search, sort, paging) + Feedback | Claude |
| `feature/cart-wishlist` | Cart + Wishlist | Claude |
| `feature/order` | Order + OrderItem (+ NotifyMe) | Dhruv |
