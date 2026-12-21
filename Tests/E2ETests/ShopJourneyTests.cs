using System.Text.Json;
using Microsoft.Playwright;
using Tests.Shared;

namespace E2ETests
{
    /// <summary>
    /// A whole purchase against the real running server, the way a client would make it.
    /// There are no pages for products and orders yet, so the browser sends the requests itself.
    /// Categories and products are added to the database first, because the API cannot create them.
    /// </summary>
    [Collection(E2ECollection.Name)]
    public class ShopJourneyTests : IAsyncLifetime
    {
        private readonly E2EFixture fixture;
        private IBrowserContext context = null!;
        private IAPIRequestContext api = null!;

        public ShopJourneyTests(E2EFixture fixture)
        {
            this.fixture = fixture;
        }

        public async Task InitializeAsync()
        {
            context = await fixture.Browser.NewContextAsync(new BrowserNewContextOptions { BaseURL = fixture.BaseUrl });
            api = context.APIRequest;
        }

        public async Task DisposeAsync()
        {
            await context.DisposeAsync();
        }

        private static async Task<JsonElement> Read(IAPIResponse response, int expectedStatus)
        {
            Assert.True(response.Status == expectedStatus, $"{response.Url}: {response.Status} {await response.TextAsync()}");
            return (await response.JsonAsync())!.Value;
        }

        [Fact]
        public async Task RegisterLoginBrowseAndOrder()
        {
            var data = new TestData(fixture.Database);
            var category = await data.AddCategory();
            var ball = await data.AddProduct(category.Id, 20, "Red ball", "Ball");
            await data.AddProduct(category.Id, 50, "Board game", "Game");
            var email = $"{Guid.NewGuid():N}@test.com";

            // Register and log in.
            await Read(await api.PostAsync("api/Users", new()
            {
                DataObject = new { email, password = "Secret-Pw-1", firstName = "Dana", lastName = "Levi" }
            }), 201);
            var user = await Read(await api.PostAsync("api/Users/Login", new()
            {
                DataObject = new { email, password = "Secret-Pw-1" }
            }), 200);
            var userId = user.GetProperty("id").GetInt32();

            // Browse: the category is listed, and its products come back cheapest first.
            var categories = await Read(await api.GetAsync("api/Categories"), 200);
            Assert.Contains(categories.EnumerateArray(), c => c.GetProperty("name").GetString()!.TrimEnd() == category.CategoryName);

            var products = await Read(await api.GetAsync($"api/Products?position=1&skip=10&categoryids={category.Id}"), 200);
            Assert.Equal(new[] { ("Ball", 20), ("Game", 50) },
                products.EnumerateArray().Select(p => (p.GetProperty("name").GetString()!.TrimEnd(), p.GetProperty("price").GetInt32())));

            // Order two balls, then read the order back.
            var created = await api.PostAsync("api/Orders", new()
            {
                DataObject = new
                {
                    date = "2026-12-20",
                    totalPrice = 40,
                    userId,
                    products = new[] { new { productId = ball.Id, quantity = 2 } }
                }
            });
            var orderId = (await Read(created, 201)).GetProperty("orderId").GetInt32();

            var order = await Read(await api.GetAsync(created.Headers["location"]), 200);
            Assert.Equal((orderId, "2026-12-20", 40),
                (order.GetProperty("id").GetInt32(), order.GetProperty("date").GetString(), order.GetProperty("totalPrice").GetInt32()));
        }
    }
}
