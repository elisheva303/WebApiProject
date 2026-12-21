using System.Net;
using System.Net.Http.Json;
using DTOs;
using Tests.Shared;

namespace IntegrationTests
{
    /// <summary>HTTP requests to /api/Orders through every real layer, down to SQL Server.</summary>
    [Collection(IntegrationCollection.Name)]
    public class OrdersApiTests
    {
        private readonly TestData data;
        private readonly HttpClient client;

        public OrdersApiTests(IntegrationFixture fixture)
        {
            data = new TestData(fixture.Database);
            client = fixture.App.CreateClient();
        }

        /// <summary>An order for 2 balls (20 each) and 1 game (30) by a new user; the right total is 70.</summary>
        private async Task<OrderDtoPost> NewOrder(int totalPrice = 70)
        {
            var user = await data.AddUser();
            var category = await data.AddCategory();
            var ball = await data.AddProduct(category.Id, 20);
            var game = await data.AddProduct(category.Id, 30);
            return new OrderDtoPost(0, new DateOnly(2026, 12, 20), totalPrice, user.Id,
                new List<OrderItemDtoP> { new(ball.Id, 2), new(game.Id, 1) });
        }

        [Fact]
        public async Task PostThenGet_Works()
        {
            var input = await NewOrder();

            var created = await client.PostAsJsonAsync("/api/Orders", input);
            Assert.Equal(HttpStatusCode.Created, created.StatusCode);
            var saved = (await created.Content.ReadFromJsonAsync<OrderDtoPost>())!;
            Assert.True(saved.orderId > 0);
            Assert.Equal((input.Date, input.TotalPrice, input.UserId), (saved.Date, saved.TotalPrice, saved.UserId));
            Assert.Equal(input.Products, saved.Products);

            var read = await client.GetAsync(created.Headers.Location);
            Assert.Equal(HttpStatusCode.OK, read.StatusCode);
            var order = (await read.Content.ReadFromJsonAsync<OrderDtoGet>())!;
            Assert.Equal((saved.orderId, input.Date, input.TotalPrice), (order.Id, order.Date, order.TotalPrice));
        }

        // Current behaviour: the repository does not load them, so GET returns an order without products or user name.
        [Fact]
        public async Task Get_ReturnsNoProductsAndNoUserName()
        {
            var created = await client.PostAsJsonAsync("/api/Orders", await NewOrder());

            var order = (await client.GetFromJsonAsync<OrderDtoGet>(created.Headers.Location))!;

            Assert.Empty(order.Products);
            Assert.Null(order.userName);
        }

        // The server calculates the total from the prices in the database (2*20 + 1*30), whatever the client sent.
        [Fact]
        public async Task Post_CalculatesTheTotal()
        {
            var created = await client.PostAsJsonAsync("/api/Orders", await NewOrder(totalPrice: 1));
            Assert.Equal(HttpStatusCode.Created, created.StatusCode);
            Assert.Equal(70, (await created.Content.ReadFromJsonAsync<OrderDtoPost>())!.TotalPrice);

            var order = (await client.GetFromJsonAsync<OrderDtoGet>(created.Headers.Location))!;
            Assert.Equal(70, order.TotalPrice);
        }

        // Current behaviour: an unknown user or product makes the database fail, so the server answers 500 instead of 400.
        [Fact]
        public async Task Post_Returns500_WhenUserOrProductIsMissing()
        {
            var input = await NewOrder();

            var noUser = await client.PostAsJsonAsync("/api/Orders", input with { UserId = int.MaxValue });
            var noProduct = await client.PostAsJsonAsync("/api/Orders",
                input with { Products = new List<OrderItemDtoP> { new(int.MaxValue, 1) } });

            Assert.Equal(HttpStatusCode.InternalServerError, noUser.StatusCode);
            Assert.Equal(HttpStatusCode.InternalServerError, noProduct.StatusCode);
        }

        [Fact]
        public async Task Post_Returns400_WhenTheBodyIsMissingFields()
        {
            Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsJsonAsync("/api/Orders", new { userId = 1 })).StatusCode);
        }

        [Theory]
        [InlineData("2147483647", HttpStatusCode.NotFound)]
        [InlineData("abc", HttpStatusCode.BadRequest)]
        public async Task Get_RejectsAnUnknownOrInvalidId(string id, HttpStatusCode expected)
        {
            Assert.Equal(expected, (await client.GetAsync($"/api/Orders/{id}")).StatusCode);
        }
    }
}
