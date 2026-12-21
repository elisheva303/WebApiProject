using Entities;
using Moq;
using Repositories;
using Service;

namespace UnitTests
{
    public class OrderServiceTests
    {
        private readonly Mock<IOrderRepository> repository = new(MockBehavior.Strict);
        private readonly Mock<IProductRepository> products = new(MockBehavior.Strict);
        private readonly OrderService service;

        public OrderServiceTests()
        {
            service = new OrderService(repository.Object, products.Object);
        }

        private static OrderItem Item(int productId, int quantity) => new() { ProductId = productId, Quantity = quantity };

        /// <summary>The products repository knows a ball (id 5, price 20) and a game (id 8, price 30).</summary>
        private void ProductsInTheDatabase()
        {
            products.Setup(p => p.GetProductsByIds(It.IsAny<IEnumerable<int>>()))
                .ReturnsAsync((IEnumerable<int> ids) => new List<Product>
                {
                    new() { Id = 5, Price = 20 },
                    new() { Id = 8, Price = 30 }
                }.Where(p => ids.Contains(p.Id)).ToList());
        }

        /// <summary>Saves the order through the service and returns the total that reached the repository.</summary>
        private async Task<int> SavedTotal(Order order)
        {
            var saved = 0;
            repository.Setup(r => r.AddOrder(order)).Callback<Order>(o => saved = o.TotalPrice).ReturnsAsync(order);

            Assert.Same(order, await service.AddOrder(order));
            return saved;
        }

        [Fact]
        public async Task AddOrder_CalculatesTheTotalFromThePricesAndIgnoresTheClientsTotal()
        {
            ProductsInTheDatabase();
            var order = new Order { TotalPrice = 1, OrderItems = { Item(5, 2), Item(8, 1) } };

            Assert.Equal(2 * 20 + 1 * 30, await SavedTotal(order));
        }

        [Fact]
        public async Task AddOrder_AddsUpTheSameProductOnSeveralLines()
        {
            ProductsInTheDatabase();
            var order = new Order { OrderItems = { Item(5, 1), Item(5, 3) } };

            Assert.Equal(4 * 20, await SavedTotal(order));
        }

        [Fact]
        public async Task AddOrder_AsksForEachProductOnlyOnce()
        {
            ProductsInTheDatabase();
            var order = new Order { OrderItems = { Item(5, 1), Item(8, 1), Item(5, 2) } };

            await SavedTotal(order);

            products.Verify(p => p.GetProductsByIds(It.Is<IEnumerable<int>>(ids => ids.Order().SequenceEqual(new[] { 5, 8 }))), Times.Once);
        }

        [Fact]
        public async Task AddOrder_TotalIsZero_WhenTheOrderHasNoItems()
        {
            ProductsInTheDatabase();

            Assert.Equal(0, await SavedTotal(new Order { TotalPrice = 99 }));
        }

        // An unknown product adds nothing to the total; saving the order then fails in the database (see OrdersApiTests).
        [Fact]
        public async Task AddOrder_CountsAnUnknownProductAsZero()
        {
            ProductsInTheDatabase();
            var order = new Order { OrderItems = { Item(5, 1), Item(404, 3) } };

            Assert.Equal(20, await SavedTotal(order));
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task GetOrderById_ReturnsTheOrderOrNull(bool exists)
        {
            var order = exists ? new Order { Id = 9 } : null;
            repository.Setup(r => r.GetOrderById(9)).ReturnsAsync(order!);

            Assert.Same(order, await service.GetOrderById(9));
        }
    }
}
