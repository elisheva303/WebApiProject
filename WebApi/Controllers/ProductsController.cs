using AutoMapper;
using DTOs;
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
        IMapper mapper;

        public ProductsController(IProductService productService, IMapper mapper)
        {
            this.productService = productService;
            this.mapper = mapper;
        }

        // GET: api/<ProductsController>
        [HttpGet]
        public  async Task<ActionResult<(List<ProductDto> items, int totalcount)>> Get([FromQuery] int position, [FromQuery] int skip, [FromQuery] string? desc,
            [FromQuery] int?[] categoryids, [FromQuery] int? minprice, [FromQuery] int? maxprice)
        {
           ( List<Product> items, int totalcount) products = await productService.GetProducts(position, skip, desc, categoryids, minprice, maxprice);
            var ProductsDto = mapper.Map<List<Product>, List<ProductDto>>(products.items);
             //var ProductsDto = products.items.Select(product => new ProductDto(
             //    product.ProductName, product.Price,product.Description,product.ImageName
             //    )).ToList();
            if (ProductsDto == null)
                return NotFound();
            return Ok(ProductsDto);
        }

     

    }
}
