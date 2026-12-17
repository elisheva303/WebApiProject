# Layer templates

`Xxx` is the entity. Include only the operations the request needs.
For an existing class, add the method and keep that class's field names.

Contents: [Repository](#repository) · [Service](#service) · [DTO](#dto) · [Mapping](#mapping) ·
[Registration](#registration) · [Controller](#controller)

## Repository

`Repositories/IXxxRepository.cs`

```csharp
using Entities;

namespace Repositories
{
    public interface IXxxRepository
    {
        Task<List<Xxx>> GetXxxs();
        Task<Xxx?> GetXxxById(int id);
        Task<Xxx> AddXxx(Xxx xxx);
        Task<bool> UpdateXxx(Xxx xxx);
        Task<bool> DeleteXxx(int id);
    }
}
```

`Repositories/XxxRepository.cs`

```csharp
using Entities;
using Microsoft.EntityFrameworkCore;
using Repositories.Models;

namespace Repositories
{
    public class XxxRepository : IXxxRepository
    {
        private readonly shopContext _context;

        public XxxRepository(shopContext context)
        {
            _context = context;
        }

        public async Task<List<Xxx>> GetXxxs()
        {
            return await _context.Xxxs.AsNoTracking().ToListAsync();
        }

        public async Task<Xxx?> GetXxxById(int id)
        {
            // Add .Include(x => x.Related) when the DTO reads related data.
            return await _context.Xxxs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Xxx> AddXxx(Xxx xxx)
        {
            await _context.Xxxs.AddAsync(xxx);
            await _context.SaveChangesAsync();
            return xxx;
        }

        // False means the row does not exist, so the controller can return 404.
        public async Task<bool> UpdateXxx(Xxx xxx)
        {
            var existing = await _context.Xxxs.FindAsync(xxx.Id);
            if (existing == null)
                return false;

            // Copies every column. Assign fields one by one if the input DTO does not cover them all.
            _context.Entry(existing).CurrentValues.SetValues(xxx);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteXxx(int id)
        {
            var existing = await _context.Xxxs.FindAsync(id);
            if (existing == null)
                return false;

            _context.Xxxs.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
```

For paging, put `OrderBy` before `Skip`/`Take`, otherwise pages are not stable.

## Service

`IXxxService` has the same shape as the repository interface. Business rules go in the class.

```csharp
using Entities;
using Repositories;

namespace Service
{
    public class XxxService : IXxxService
    {
        private readonly IXxxRepository _repository;

        public XxxService(IXxxRepository repository)
        {
            _repository = repository;
        }

        public async Task<Xxx?> GetXxxById(int id)
        {
            return await _repository.GetXxxById(id);
        }
    }
}
```

## DTO

`DTOs/XxxDto.cs`. Reuse an existing DTO when it already fits, even if its name lacks `Get`.

```csharp
using System.ComponentModel.DataAnnotations;

namespace DTOs
{
    public record XxxDtoGet(int Id, string Name);
    public record XxxDtoPost([Required] string Name, [Range(0, int.MaxValue)] int Price);
}
```

Write validation attributes directly on record parameters, as above. ASP.NET Core throws at
runtime if they use the `[property: ...]` target.

## Mapping

In the `Mapper` constructor in `WebApi/Mapper.cs`. Matching names need no configuration.

```csharp
// Entity -> record: ForCtorParam, with the exact parameter name
CreateMap<Xxx, XxxDtoGet>()
    .ForCtorParam("Name", o => o.MapFrom(s => s.XxxName));

// Record -> entity: ForMember. The database generates the Id.
CreateMap<XxxDtoPost, Xxx>()
    .ForMember(d => d.Id, o => o.Ignore())
    .ForMember(d => d.XxxName, o => o.MapFrom(s => s.Name));
```

One `CreateMap` per pair is enough; lists map automatically.

## Registration

In `WebApi/Program.cs`, beside the existing lines:

```csharp
builder.Services.AddTransient<IXxxRepository, XxxRepository>();
builder.Services.AddTransient<IXxxService, XxxService>();
```

## Controller

`WebApi/Controllers/XxxsController.cs`

```csharp
using AutoMapper;
using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Service;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class XxxsController : ControllerBase
    {
        private readonly IXxxService _xxxService;
        private readonly IMapper _mapper;

        public XxxsController(IXxxService xxxService, IMapper mapper)
        {
            _xxxService = xxxService;
            _mapper = mapper;
        }

        // An empty list is 200, not 404.
        [HttpGet]
        public async Task<ActionResult<List<XxxDtoGet>>> Get()
        {
            var xxxs = await _xxxService.GetXxxs();
            return Ok(_mapper.Map<List<XxxDtoGet>>(xxxs));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<XxxDtoGet>> Get(int id)
        {
            var xxx = await _xxxService.GetXxxById(id);
            if (xxx == null)
                return NotFound();

            return Ok(_mapper.Map<XxxDtoGet>(xxx));
        }

        [HttpPost]
        public async Task<ActionResult<XxxDtoGet>> Post([FromBody] XxxDtoPost xxxDto)
        {
            var xxx = await _xxxService.AddXxx(_mapper.Map<Xxx>(xxxDto));
            return CreatedAtAction(nameof(Get), new { id = xxx.Id }, _mapper.Map<XxxDtoGet>(xxx));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] XxxDtoPost xxxDto)
        {
            var xxx = _mapper.Map<Xxx>(xxxDto);
            xxx.Id = id;
            return await _xxxService.UpdateXxx(xxx) ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            return await _xxxService.DeleteXxx(id) ? NoContent() : NotFound();
        }
    }
}
```

`[ApiController]` already returns 400 for failed validation, so no `ModelState` check is needed.
