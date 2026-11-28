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

        public CategoriesController(ICategoriesService categoriesService)
        {
            this.categoriesService = categoriesService;
        }

        // GET: api/<CategoriesController>
        [HttpGet]
        public  async Task<ActionResult<IEnumerable<Category>>> Get()
        {
            IEnumerable<Category> categories = await categoriesService.GetCategories();
            if (categories == null)
                return NotFound();
            return Ok(categories);

        }

        
    }
}
