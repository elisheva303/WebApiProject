using Entities;
using Microsoft.EntityFrameworkCore;
using Repositories;
using Tests.Shared;

namespace IntegrationTests
{
    [Collection(IntegrationCollection.Name)]
    public class OrderRepositoryTests
    {
        private readonly TestDatabase database;
        private readonly TestData data;

        public OrderRepositoryTests(IntegrationFixture fixture)
        {
            database = fixture.Database;
            data = new TestData(database);
        }

        private async Task<Order> AddOrder(Order order)
        {
            await using var context = database.CreateContext();
            return await new OrderRepository(context).AddOrder(order);
        }

        private async Task<(User User, Product Ball, Product Game)> UserAndProducts()
        {
            var user = await data.AddUser();
            var category = await data.AddCategory();
            return (user, await data.AddProduct(category.Id, 20), await data.AddProduct(category.Id, 30));
        }

        [Fact]
        public async Task AddOrder_SavesTheOrderAndItsItems()
        {
            var (user, ball, game) = await UserAndProducts();

            var order = await AddOrder(new Order
            {
                UserId = user.Id,
                OrderDate = new DateOnly(2026, 12, 20),
                TotalPrice = 70,
                OrderItems = { new OrderItem { ProductId = ball.Id, Quantity = 2 }, new OrderItem { ProductId = game.Id, Quantity = 1 } }
            });

            Assert.True(order.Id > 0);
            await using var check = database.CreateContext();
            var saved = await check.Orders.Include(o => o.OrderItems).SingleAsync(o => o.Id == order.Id);
            Assert.Equal((user.Id, new DateOnly(2026, 12, 20), 70), (saved.UserId, saved.OrderDate, saved.TotalPrice));
            Assert.Equal(new[] { (ball.Id, 2), (game.Id, 1) },
                saved.OrderItems.OrderBy(i => i.ProductId).Select(i => (i.ProductId, i.Quantity)));
        }

        [Fact]
        public async Task AddOrder_Throws_WhenUserOrProductIsMissing()
        {
            var (user, ball, _) = await UserAndProducts();

            Task<Order> Add(int userId, int productId) =>
                AddOrder(new Order { UserId = userId, OrderItems = { new OrderItem { ProductId = productId, Quantity = 1 } } });

            await Assert.ThrowsAsync<DbUpdateException>(() => Add(int.MaxValue, ball.Id));
            await Assert.ThrowsAsync<DbUpdateException>(() => Add(user.Id, int.MaxValue));
        }

        // Current behaviour: GetOrderById does not load the user or the items of the order.
        [Fact]
        public async Task GetOrderById_ReturnsTheOrderWithoutItsUserAndItems()
        {
            var (user, ball, _) = await UserAndProducts();
            var order = await AddOrder(new Order
            {
                UserId = user.Id,
                TotalPrice = 20,
                OrderItems = { new OrderItem { ProductId = ball.Id, Quantity = 1 } }
            });

            await using var context = database.CreateContext();
            var saved = await new OrderRepository(context).GetOrderById(order.Id);

            Assert.Equal((order.Id, user.Id, 20), (saved.Id, saved.UserId, saved.TotalPrice));
            Assert.Null(saved.User);
            Assert.Empty(saved.OrderItems);
        }

        [Fact]
        public async Task GetOrderById_ReturnsNull_WhenOrderIsMissing()
        {
            await using var context = database.CreateContext();

            Assert.Null(await new OrderRepository(context).GetOrderById(int.MaxValue));
        }
    }
}
