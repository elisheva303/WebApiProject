using Entities;
using Moq;
using Repositories;
using Service;

namespace UnitTests
{
    public class ProductServiceTests
    {
        [Fact]
        public async Task GetProducts_PassesEveryFilterAndReturnsTheResult()
        {
            var categoryIds = new int?[] { 1, 2 };
            var items = new List<Product> { new() { Id = 3 } };
            var repository = new Mock<IProductRepository>(MockBehavior.Strict);
            repository.Setup(r => r.GetProducts(2, 10, "red", categoryIds, 5, 50)).ReturnsAsync((items, 7));

            var result = await new ProductService(repository.Object).GetProducts(2, 10, "red", categoryIds, 5, 50);

            Assert.Same(items, result.items);
            Assert.Equal(7, result.totalcount);
        }
    }
}
