using System.Net;
using System.Net.Http.Json;
using DTOs;
using Tests.Shared;

namespace IntegrationTests
{
    /// <summary>
    /// HTTP requests to /api/Products through every real layer, down to SQL Server.
    /// Every test adds its own category and filters by it, so tests do not see each other's products.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    public class ProductsApiTests
    {
        private readonly TestData data;
        private readonly HttpClient client;

        public ProductsApiTests(IntegrationFixture fixture)
        {
            data = new TestData(fixture.Database);
            client = fixture.App.CreateClient();
        }

        private async Task<List<ProductDto>> GetProducts(string query)
        {
            var response = await client.GetAsync("/api/Products?" + query);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            return (await response.Content.ReadFromJsonAsync<List<ProductDto>>())!;
        }

        // The columns have a fixed length, so text comes back from the database padded with spaces.
        [Fact]
        public async Task Get_ReturnsTheFilteredPageSortedByPrice()
        {
            var category = await data.AddCategory();
            await data.AddProduct(category.Id, 30, "Red ball", "Ball");
            await data.AddProduct(category.Id, 10, "Blue ball", "Small ball");
            await data.AddProduct(category.Id, 90, "Red game", "Game");

            var products = await GetProducts($"position=1&skip=10&categoryids={category.Id}&maxprice=50");

            Assert.Equal(new[] { ("Small ball", 10, "Blue ball", "image.png"), ("Ball", 30, "Red ball", "image.png") },
                products.Select(p => (p.Name.TrimEnd(), p.Price, p.Description.TrimEnd(), p.Image.TrimEnd())));
        }

        [Fact]
        public async Task Get_FiltersByDescriptionAndSeveralCategories()
        {
            var word = Guid.NewGuid().ToString("N")[..10];
            var first = await data.AddCategory();
            var second = await data.AddCategory();
            var other = await data.AddCategory();
            await data.AddProduct(first.Id, 10, $"{word} one");
            await data.AddProduct(second.Id, 20, $"{word} two");
            await data.AddProduct(second.Id, 25, "No match");
            await data.AddProduct(other.Id, 30, $"{word} three");

            var products = await GetProducts($"position=1&skip=10&desc={word}&categoryids={first.Id}&categoryids={second.Id}");

            Assert.Equal(new[] { 10, 20 }, products.Select(p => p.Price));
        }

        // Current behaviour: the response is a plain list; the total count is not sent to the client.
        [Fact]
        public async Task Get_DoesNotReturnTheTotalCount()
        {
            var category = await data.AddCategory();
            await data.AddProduct(category.Id, 10);

            var body = await client.GetStringAsync($"/api/Products?position=1&skip=10&categoryids={category.Id}");

            Assert.StartsWith("[", body);
        }

        // Current behaviour: position starts at 1. Position 0 asks the database for a negative offset, and the server fails.
        [Fact]
        public async Task Get_Returns500_WhenPositionIsZero()
        {
            Assert.Equal(HttpStatusCode.InternalServerError, (await client.GetAsync("/api/Products?position=0&skip=10")).StatusCode);
        }

        // Current behaviour: skip is the page size, so without it the page is empty even when there are products.
        [Fact]
        public async Task Get_ReturnsAnEmptyList_WithoutQuery()
        {
            var category = await data.AddCategory();
            await data.AddProduct(category.Id, 10);

            Assert.Empty(await GetProducts(""));
        }
    }
}
