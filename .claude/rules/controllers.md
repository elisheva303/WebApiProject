---
paths:
  - "WebApi/**/*.cs"
---
# WebApi layer
- Controllers only handle HTTP: read input, call one service, map, return a status code.
  No business logic and no `shopContext` or repository use.
- Accept and return DTOs only, never entities. `LoginUser` is allowed as login input.
- Map with the injected `IMapper`. Every mapping is declared in `Mapper.cs`.
- When DTO and entity names differ (`Name` / `ProductName`), configure the mapping explicitly.
  DTOs are records, so use `ForCtorParam`.
- Status codes: 200 `Ok`, 201 `CreatedAtAction` for POST, 204 `NoContent` for PUT/DELETE,
  400 for bad input, 401 for failed login, 404 `NotFound` when an item is missing.
- Check for null before mapping. An empty list is 200, not 404.
- Use `[ApiController]` and `[Route("api/[controller]")]`.
- Register every new service and repository in `Program.cs`.
