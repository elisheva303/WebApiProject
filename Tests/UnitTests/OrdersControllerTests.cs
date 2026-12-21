using AutoMapper;
using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Service;
using WebApi.Controllers;

namespace UnitTests
{
    public class OrdersControllerTests
    {
        private readonly Mock<IOrderService> service = new(MockBehavior.Strict);
        private readonly OrdersController controller;

        public OrdersControllerTests()
        {
            var mapper = new MapperConfiguration(c => c.AddProfile<WebApi.Mapper>()).CreateMapper();
            controller = new OrdersController(service.Object, mapper);
        }

        [Fact]
        public async Task Get_Returns200WithTheOrder()
        {
            service.Setup(s => s.GetOrderById(9)).ReturnsAsync(new Order
            {
                Id = 9,
                OrderDate = new DateOnly(2026, 12, 20),
                TotalPrice = 60,
                User = new User { FirstName = "Dana", LastName = "Levi" },
                OrderItems = { new OrderItem { Quantity = 3, Product = new Product { ProductName = "Ball" } } }
            });

            var ok = Assert.IsType<OkObjectResult>((await controller.Get(9)).Result);

            var dto = Assert.IsType<OrderDtoGet>(ok.Value);
            Assert.Equal((9, new DateOnly(2026, 12, 20), 60, "Dana Levi"), (dto.Id, dto.Date, dto.TotalPrice, dto.userName));
            Assert.Equal(new[] { new OrderItemDtoG("Ball", 3) }, dto.Products);
        }

        [Fact]
        public async Task Get_Returns404_WhenOrderIsMissing()
        {
            service.Setup(s => s.GetOrderById(99)).ReturnsAsync((Order)null!);

            Assert.IsType<NotFoundResult>((await controller.Get(99)).Result);
        }

        [Fact]
        public async Task Post_SavesTheOrderAndReturns201PointingToIt()
        {
            Order? sent = null;
            service.Setup(s => s.AddOrder(It.IsAny<Order>()))
                .Callback<Order>(o => sent = o)
                .ReturnsAsync((Order o) => { o.Id = 33; return o; });
            var input = new OrderDtoPost(5, new DateOnly(2026, 12, 20), 60, 4, new List<OrderItemDtoP> { new(1, 3) });

            var result = await controller.Post(input);

            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(OrdersController.Get), created.ActionName);
            Assert.Equal(33, created.RouteValues!["id"]);
            var dto = Assert.IsType<OrderDtoPost>(created.Value);
            Assert.Equal((33, new DateOnly(2026, 12, 20), 60, 4), (dto.orderId, dto.Date, dto.TotalPrice, dto.UserId));
            Assert.Equal(new[] { new OrderItemDtoP(1, 3) }, dto.Products);
            Assert.NotNull(sent);
            Assert.Equal((4, 60), (sent.UserId, sent.TotalPrice));
            Assert.Equal(new[] { (1, 3) }, sent.OrderItems.Select(i => (i.ProductId, i.Quantity)));
        }
    }
}
