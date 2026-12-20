using System.Net.Http.Json;
using DTOs;
using Tests.Shared;

namespace IntegrationTests
{
    /// <summary>HTTP requests to /api/Categories through every real layer, down to SQL Server.</summary>
    [Collection(IntegrationCollection.Name)]
    public class CategoriesApiTests
    {
        private readonly TestData data;
        private readonly HttpClient client;

        public CategoriesApiTests(IntegrationFixture fixture)
        {
            data = new TestData(fixture.Database);
            client = fixture.App.CreateClient();
        }

        [Fact]
        public async Task Get_ReturnsTheNames()
        {
            var category = await data.AddCategory();

            var categories = await client.GetFromJsonAsync<List<CategoryDto>>("/api/Categories");

            Assert.Contains(categories!, c => c.name.TrimEnd() == category.CategoryName);
        }
    }
}
