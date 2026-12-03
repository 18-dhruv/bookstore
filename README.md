# BookStore Backend

ASP.NET Core Web API (.NET 8) backend for the Bookstore design: layered architecture with EF Core + SQL Server and JWT auth.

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
