using Entities;
using Repositories;
using Tests.Shared;

namespace IntegrationTests
{
    /// <summary>Every test adds its own category and filters by it, so tests do not see each other's products.</summary>
    [Collection(IntegrationCollection.Name)]
    public class ProductRepositoryTests
    {
        private readonly TestDatabase database;
        private readonly TestData data;

        public ProductRepositoryTests(IntegrationFixture fixture)
        {
            database = fixture.Database;
            data = new TestData(database);
        }

        private async Task<(List<Product> Items, int TotalCount)> GetProducts(int position, int skip, string? desc,
            int?[] categoryIds, int? minPrice = null, int? maxPrice = null)
        {
            await using var context = database.CreateContext();
            return await new ProductRepository(context).GetProducts(position, skip, desc, categoryIds, minPrice, maxPrice);
        }

        private async Task<Category> CategoryWithPrices(params int[] prices)
        {
            var category = await data.AddCategory();
            foreach (var price in prices)
                await data.AddProduct(category.Id, price);
            return category;
        }

        // The columns have a fixed length, so text comes back from the database padded with spaces.
        [Fact]
        public async Task GetProducts_ReturnsTheCategorySortedByPriceWithTheCategoryLoaded()
        {
            var category = await CategoryWithPrices(30, 10, 20);
            await CategoryWithPrices(15);

            var (items, total) = await GetProducts(1, 10, null, new int?[] { category.Id });

            Assert.Equal(new[] { 10, 20, 30 }, items.Select(p => p.Price));
            Assert.Equal(3, total);
            Assert.All(items, p => Assert.Equal(category.CategoryName, p.Category?.CategoryName.TrimEnd()));
        }

        [Theory]
        [InlineData(1, new[] { 10, 20 })]
        [InlineData(2, new[] { 30, 40 })]
        [InlineData(3, new[] { 50 })]
        [InlineData(4, new int[0])]
        public async Task GetProducts_ReturnsTheRequestedPageAndTheFullCount(int position, int[] prices)
        {
            var category = await CategoryWithPrices(50, 40, 30, 20, 10);

            var (items, total) = await GetProducts(position, 2, null, new int?[] { category.Id });

            Assert.Equal(prices, items.Select(p => p.Price));
            Assert.Equal(5, total);
        }

        [Theory]
        [InlineData(20, null, new[] { 20, 30 })]
        [InlineData(null, 20, new[] { 10, 20 })]
        [InlineData(15, 25, new[] { 20 })]
        [InlineData(40, null, new int[0])]
        public async Task GetProducts_FiltersByPrice_IncludingTheLimits(int? min, int? max, int[] prices)
        {
            var category = await CategoryWithPrices(10, 20, 30);

            var (items, total) = await GetProducts(1, 10, null, new int?[] { category.Id }, min, max);

            Assert.Equal(prices, items.Select(p => p.Price));
            Assert.Equal(prices.Length, total);
        }

        [Fact]
        public async Task GetProducts_FiltersByDescription_InEveryCategory_WhenNoCategoryIsGiven()
        {
            var word = Guid.NewGuid().ToString("N")[..10];
            var first = await data.AddCategory();
            var second = await data.AddCategory();
            await data.AddProduct(first.Id, 10, $"Big {word} ball");
            await data.AddProduct(second.Id, 20, $"{word} game");
            await data.AddProduct(second.Id, 30, "Other product");

            var (items, total) = await GetProducts(1, 10, word, Array.Empty<int?>());

            Assert.Equal(new[] { 10, 20 }, items.Select(p => p.Price));
            Assert.Equal(2, total);
        }

        [Fact]
        public async Task GetProducts_FiltersBySeveralCategories()
        {
            var first = await CategoryWithPrices(10);
            var second = await CategoryWithPrices(20);
            await CategoryWithPrices(30);

            var (items, _) = await GetProducts(1, 10, null, new int?[] { first.Id, second.Id });

            Assert.Equal(new[] { 10, 20 }, items.Select(p => p.Price));
        }

        [Fact]
        public async Task GetProductsByIds_ReturnsOnlyTheRequestedProductsThatExist()
        {
            var category = await data.AddCategory();
            var ball = await data.AddProduct(category.Id, 20);
            var game = await data.AddProduct(category.Id, 30);
            await data.AddProduct(category.Id, 40);

            await using var context = database.CreateContext();
            var products = await new ProductRepository(context).GetProductsByIds(new[] { ball.Id, game.Id, int.MaxValue });

            Assert.Equal(new[] { (ball.Id, 20), (game.Id, 30) }, products.OrderBy(p => p.Id).Select(p => (p.Id, p.Price)));
        }

        [Fact]
        public async Task GetProductsByIds_ReturnsAnEmptyList_WhenNoIdIsGiven()
        {
            await using var context = database.CreateContext();

            Assert.Empty(await new ProductRepository(context).GetProductsByIds(Array.Empty<int>()));
        }
    }
}
