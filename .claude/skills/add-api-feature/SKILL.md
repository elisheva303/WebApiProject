---
name: add-api-feature
description: >-
  Adds or extends an API feature in this WebApi shop solution through every layer
  (repository, service, DTO, AutoMapper mapping, DI registration, controller) and verifies it.
  Use this skill whenever the user wants a new endpoint, route, CRUD operation, controller,
  service or repository, or wants an existing endpoint to accept or return more data, filter,
  sort or page, even if they name only one layer or never say "endpoint"
  (e.g. "let users see their past orders", "I need to delete a product").
  Also for Hebrew requests such as "תוסיף endpoint", "תוסיף פונקציה לשרת", "תבנה controller",
  "אני רוצה למחוק מוצר". Not for isolated bug fixes, code review, front-end-only work,
  or re-scaffolding entities from the database.
---

# Add an API feature

Take one request from idea to a verified endpoint, touching only the layers it needs.

The layer rules live in `.claude/rules/`. This skill gives the order of work and the traps that
the rules and the compiler do not catch.

## 1. Settle the contract

Work out the following from the request and the existing code:

- HTTP method and route
- Input: route values, query string, body
- Output DTO, and which related data it needs
- Status codes, including what happens when the item is missing

State the contract in a line or two, then continue. Ask only when the answer would change the
contract and the code cannot settle it, such as what deleting a category does to its products.

## 2. Check what already exists

- **Entity and `DbSet`:** look in `Entities/` and `Repositories/Models/shopContext.cs`. If the
  feature needs a table or column that is not there, stop and tell the user. Those files are
  generated from the database, so the table must be created and re-scaffolded with EF Core Power
  Tools first. Hand-written changes would be lost on the next scaffold.
- **Repository, service, controller, DTO:** extend the existing ones for that entity. Create new
  files only for an entity that has none.
- **Names:** keep existing names even when they look wrong (`UserServic`, `CategoriesService`,
  `CategoryDto.name`). Other code and API clients depend on them.

## 3. Read the rules

Read `.claude/rules/general.md` and the rule file of each layer you will touch. Do this explicitly:
path-scoped rules may not load on their own when you create a new file.

Then read `references/templates.md` for the shape of each operation.

**When existing code and the rules disagree, follow the rules.** Some older code predates them:
the synchronous `GetUser`, dependencies not stored in `private readonly` fields, the
`Console.WriteLine` in `ProductRepository`, and a PUT that returns 200. Do not copy these patterns.
Do not fix them unasked either; mention them in the summary if they affect the feature.

## 4. Write from the inside out

Each layer depends on the one before it, so this order keeps the code compiling:

1. Repository: interface, then class
2. Service: interface, then class
3. DTO
4. Mapping in `WebApi/Mapper.cs`
5. `AddTransient` lines in `WebApi/Program.cs`, only for new interfaces
6. Controller

Skip any layer that needs no change.

### Traps in this solution

- **Mappings fail at runtime, not at build.** DTOs are positional records, so every constructor
  parameter needs a source. If a DTO parameter name differs from the entity property, add
  `ForCtorParam` with the parameter's exact name, including its case.
- **Related data is not loaded automatically.** `FindAsync` loads only the row itself. If the DTO
  reads a navigation property (`Product.Category`, `Order.User`), use `Include` with
  `FirstOrDefaultAsync`, otherwise the value comes back empty without any error.
- **Text columns are fixed length.** They are mapped with `IsFixedLength`, so strings can come back
  padded with trailing spaces. Allow for this when comparing strings in C# or checking output.
- **Updates can erase data.** A full update writes every column, so a field missing from the input
  DTO overwrites the stored value with its default. Make sure the DTO covers every editable column,
  or copy only the intended fields.
- **Deletes can hit foreign keys.** Products reference categories, and order items reference
  products. Decide what happens when related rows exist rather than letting it become a 500.
- **`CreatedAtAction` needs a GET that takes `id`.** If there is none, the `Location` header points
  to the wrong place. Add the GET if it fits the request, otherwise tell the user.
- **The client's numbers are not trusted.** Compute values such as an order total in the service.

## 5. Verify

1. Run `dotnet build WebApi.slnx`. It must finish with 0 errors, and your files should add no new
   warnings. A "file is locked" error usually means the API is still running; ask the user to stop
   it rather than killing a process you did not start.
2. A passing build does not prove the mapping or the DI registration. Run
   `dotnet run --project WebApi` and call the endpoint:
   - the success case
   - the missing-item case, if there is one
3. The database is shared. GET requests are fine. Ask before sending POST, PUT or DELETE.
4. If the database is unreachable (`srv2` resolves only on its own network), you can still check
   routing, DI, mapping and validation: copy the solution to a temporary folder, register an
   in-memory implementation of the repository interface there, and call the endpoint. Report that
   the SQL query itself was not tested, and never present a passing build as a tested feature.
   Changing the connection string in `Program.cs` alone does not redirect the app, because
   `shopContext.OnConfiguring` sets it again.
5. Stop the app if you started it, and delete any temporary copy.

Finally, reread the diff against the rule files and remove unused `using`s you added.

## 6. Report

Keep it short, in the user's language:

- Each endpoint: method, route, status codes
- Files changed, by layer
- What was checked and how, and what was not
- Any decision the user may want to change
