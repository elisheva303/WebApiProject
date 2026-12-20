using Entities;
using Moq;
using Repositories;
using Service;

namespace UnitTests
{
    public class OrderServiceTests
    {
        private readonly Mock<IOrderRepository> repository = new(MockBehavior.Strict);
        private readonly OrderService service;

        public OrderServiceTests()
        {
            service = new OrderService(repository.Object);
        }

        // Current behaviour: the total that the client sent is saved as it is, without being calculated.
        [Fact]
        public async Task AddOrder_SavesTheOrderWithTheTotalFromTheClient()
        {
            var input = new Order { UserId = 4, TotalPrice = 1, OrderItems = { new OrderItem { ProductId = 1, Quantity = 100 } } };
            var saved = new Order { Id = 9, UserId = 4, TotalPrice = 1 };
            repository.Setup(r => r.AddOrder(It.Is<Order>(o => o == input && o.TotalPrice == 1))).ReturnsAsync(saved);

            Assert.Same(saved, await service.AddOrder(input));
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
