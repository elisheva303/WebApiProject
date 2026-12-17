# General rules
- Calls go one way: Controller -> Service -> Repository -> `shopContext`. Never skip a layer.
- Depend on interfaces, injected through the constructor. Never `new` a service or repository.
- Store injected dependencies in `private readonly` fields.
- Database work is async from controller to repository: return `Task<T>` and use `await`.
  Never use `.Result` or `.Wait()`.
- PascalCase for classes, methods and properties; camelCase for parameters and locals.
- Mark values that can be missing as nullable (`Task<Order?>`).
- Never log passwords or return them from the API. Do not add new secrets to source code.
- Remove unused `using`s and commented-out code in files you change.
- Do not rename existing public names, or add NuGet packages, without asking.
- `dotnet build WebApi.slnx` must pass with 0 errors before a task is done.
