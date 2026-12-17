---
paths:
  - "Service/**/*.cs"
---
# Service layer
- Business logic and validation belong here (totals, password strength, permissions).
- Each service has an interface: `IXxxService` / `XxxService`, one per file.
- Use repository interfaces only. No `shopContext`, no EF Core queries.
- No HTTP types (`ActionResult`, `HttpContext`, status codes).
- Work with entities. Mapping to DTOs happens in the controller.
- Calculate values such as an order's total on the server. Do not trust the client's value.
