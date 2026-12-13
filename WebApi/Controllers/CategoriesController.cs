using AutoMapper;
using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Repositories.Models;
using Service;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        ICategoriesService categoriesService;
        IMapper mapper;

        public CategoriesController(ICategoriesService categoriesService, IMapper mapper)
        {
            this.categoriesService = categoriesService;
            this.mapper=mapper; 
        }

        // GET: api/<CategoriesController>
        [HttpGet]
        public  async Task<ActionResult<IEnumerable<CategoryDto>>> Get()
        {
            IEnumerable<Category> categories = await categoriesService.GetCategories();
            var categorydto=mapper.Map<IEnumerable<Category>, IEnumerable<CategoryDto>>(categories);
            //var categorydto= categories.Select(category=>new CategoryDto(category.CategoryName)).ToList();
            if (categorydto == null)
                return NotFound();
            return Ok(categorydto);

        }

        
    }
}
