using Entities;
using Moq;
using Repositories;
using Service;

namespace UnitTests
{
    public class CategoriesServiceTests
    {
        [Fact]
        public async Task GetCategories_ReturnsTheCategoriesFromTheRepository()
        {
            var categories = new List<Category> { new() { Id = 1, CategoryName = "Books" } };
            var repository = new Mock<ICategoriesRepository>(MockBehavior.Strict);
            repository.Setup(r => r.GetCategories()).ReturnsAsync(categories);

            Assert.Same(categories, await new CategoriesService(repository.Object).GetCategories());
        }
    }
}
