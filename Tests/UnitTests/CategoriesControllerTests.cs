using AutoMapper;
using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Service;
using WebApi.Controllers;

namespace UnitTests
{
    public class CategoriesControllerTests
    {
        private readonly Mock<ICategoriesService> service = new(MockBehavior.Strict);
        private readonly CategoriesController controller;

        public CategoriesControllerTests()
        {
            var mapper = new MapperConfiguration(c => c.AddProfile<WebApi.Mapper>()).CreateMapper();
            controller = new CategoriesController(service.Object, mapper);
        }

        [Fact]
        public async Task Get_Returns200WithTheNames()
        {
            service.Setup(s => s.GetCategories()).ReturnsAsync(new List<Category>
            {
                new() { Id = 1, CategoryName = "Books" },
                new() { Id = 2, CategoryName = "Games" }
            });

            var ok = Assert.IsType<OkObjectResult>((await controller.Get()).Result);

            Assert.Equal(new[] { new CategoryDto("Books"), new CategoryDto("Games") }, (IEnumerable<CategoryDto>)ok.Value!);
        }

        [Fact]
        public async Task Get_Returns200WithAnEmptyList_WhenThereAreNone()
        {
            service.Setup(s => s.GetCategories()).ReturnsAsync(new List<Category>());

            var ok = Assert.IsType<OkObjectResult>((await controller.Get()).Result);

            Assert.Empty((IEnumerable<CategoryDto>)ok.Value!);
        }
    }
}
