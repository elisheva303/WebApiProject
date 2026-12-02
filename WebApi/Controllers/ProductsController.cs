using Microsoft.AspNetCore.Mvc;
using Repositories.Models;
using Service;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        IProductService productService;

        public ProductsController(IProductService productService)
        {
            this.productService = productService;
        }

        // GET: api/<ProductsController>
        [HttpGet]
        public  async Task<ActionResult<(List<Product> items, int totalcount)>> Get([FromQuery] int position, [FromQuery] int skip, [FromQuery] string? desc,
            [FromQuery] int?[] categoryids, [FromQuery] int? minprice, [FromQuery] int? maxprice)
        {
           ( List<Product> items, int totalcount) products = await productService.GetProducts(position, skip, desc, categoryids, minprice, maxprice);
            if (products.items == null)
                return NotFound();
            return Ok(products);
        }

        // GET api/<ProductsController>/5
        [HttpGet("{id}")]
        //The assignment asks all functions to use async/await: return Task<...> here too. Also, what should GET by id do? It only returns a fixed text
        public string Get(int id)
        {
            return "value";
        }

    }
}
