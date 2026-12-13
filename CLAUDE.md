# CLAUDE.md

## Overview
ASP.NET Core Web API (.NET 10) for an online shop: users, categories, products, orders.
Solution file: `WebApi.slnx`. A small static front-end lives in `WebApi/wwwroot`.

## Commands
- Build: `dotnet build WebApi.slnx`
- Run:   `dotnet run --project WebApi`
- Swagger UI (Development only): `/swagger`, which reads `/openapi/v1.json`
- Sample requests: `WebApi/WebApi.http`

## Architecture (layered)
Controller → Service → Repository → EF Core `shopeContext` (SQL Server)

| Project        | Role |
|----------------|------|
| `WebApi`       | Controllers, DI setup (`Program.cs`), AutoMapper profile (`Mapper.cs`), static files |
| `Service`      | Business logic, one interface + class per entity (`IProductService` / `ProductService`) |
| `Repositories` | Data access with EF Core. `Models/` holds the entities and `shopeContext`, generated with EF Core Power Tools (`efpt.config.json`) |
| `DTOs`         | API contracts as C# `record`s (`ProductDto`, `OrderDtoGet`, `OrderDtoPost`, ...) |
| `Entities`     | Currently empty. Entity models are in `Repositories/Models` |

## Conventions
- Each new feature needs: repository interface + class, service interface + class,
  a `AddTransient<I..., ...>()` registration in `Program.cs`, and a controller.
- Controllers return DTOs, never EF entities. Map them with the injected `IMapper`
  and add every new mapping to `WebApi/Mapper.cs`.
- Use `async`/`await` with EF Core async methods (`ToListAsync`, `CountAsync`).
- Routes: `[Route("api/[controller]")]` with `[ApiController]`.
- Keep the existing names as they are, including `UserServic` / `IUserServic`
  (renaming them touches DI and controllers).
- Password strength is checked with `zxcvbn-core` (`PasswordService`).
- Logging uses NLog (`nlog.config` at the solution root, writes to `c:\temp`).

## Notes
- The connection string is hard-coded in `Program.cs`
  (`srv2\pupils`, database `8900_Shop`). It is not in `appsettings.json`.
- Don't hand-edit `Repositories/Models/*`. Re-scaffold with EF Core Power Tools instead.
- There is no test project yet.
