---
paths:
  - "DTOs/**/*.cs"
---
# DTOs layer
- DTOs are `record`s with no logic and no reference to other projects.
- Separate input from output: `XxxDtoPost` for input, `XxxDtoGet` for output.
- PascalCase for all properties.
- Put validation attributes on input DTOs (`[Required]`, `[EmailAddress]`, `[Range]`).
- Output DTOs never contain `Password`.
