using AutoMapper;
using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Service;
using WebApi.Controllers;

namespace UnitTests
{
    public class ProductsControllerTests
    {
        private readonly Mock<IProductService> service = new(MockBehavior.Strict);
        private readonly ProductsController controller;

        public ProductsControllerTests()
        {
            var mapper = new MapperConfiguration(c => c.AddProfile<WebApi.Mapper>()).CreateMapper();
            controller = new ProductsController(service.Object, mapper);
        }

        // Current behaviour: only the products are returned; the total count from the service is dropped.
        [Fact]
        public async Task Get_PassesEveryFilterAndReturns200WithTheProductsOnly()
        {
            var categoryIds = new int?[] { 3 };
            var product = new Product { Id = 1, ProductName = "Ball", Price = 20, Description = "Red ball", ImageName = "ball.png" };
            service.Setup(s => s.GetProducts(2, 10, "red", categoryIds, 5, 50)).ReturnsAsync((new List<Product> { product }, 41));

            var result = await controller.Get(2, 10, "red", categoryIds, 5, 50);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(new[] { new ProductDto("Ball", 20, "Red ball", "ball.png") }, Assert.IsType<List<ProductDto>>(ok.Value));
        }

        [Fact]
        public async Task Get_Returns200WithAnEmptyList_WhenNothingMatches()
        {
            service.Setup(s => s.GetProducts(1, 10, null, It.IsAny<int?[]>(), null, null)).ReturnsAsync((new List<Product>(), 0));

            var result = await controller.Get(1, 10, null, Array.Empty<int?>(), null, null);

            Assert.Empty(Assert.IsType<List<ProductDto>>(Assert.IsType<OkObjectResult>(result.Result).Value));
        }
    }
}
