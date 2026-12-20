using AutoMapper;
using DTOs;
using Entities;

namespace UnitTests
{
    /// <summary>Every mapping in WebApi/Mapper.cs.</summary>
    public class MapperTests
    {
        private readonly IMapper mapper = new MapperConfiguration(c => c.AddProfile<WebApi.Mapper>()).CreateMapper();

        [Fact]
        public void Category_MapsTheName()
        {
            Assert.Equal(new CategoryDto("Books"), mapper.Map<CategoryDto>(new Category { Id = 1, CategoryName = "Books" }));
        }

        [Fact]
        public void Product_MapsNameAndImage()
        {
            var product = new Product { Id = 1, ProductName = "Ball", Price = 20, Description = "Red", ImageName = "ball.png" };

            Assert.Equal(new ProductDto("Ball", 20, "Red", "ball.png"), mapper.Map<ProductDto>(product));
        }

        [Fact]
        public void OrderItem_MapsBothWays()
        {
            var item = new OrderItem { Id = 1, OrderId = 2, ProductId = 3, Quantity = 4, Product = new Product { ProductName = "Ball" } };

            Assert.Equal(new OrderItemDtoG("Ball", 4), mapper.Map<OrderItemDtoG>(item));
            Assert.Equal(new OrderItemDtoP(3, 4), mapper.Map<OrderItemDtoP>(item));
            var back = mapper.Map<OrderItem>(new OrderItemDtoP(3, 4));
            Assert.Equal((0, 3, 4), (back.Id, back.ProductId, back.Quantity));
        }

        [Fact]
        public void OrderDtoPost_IgnoresTheIdFromTheClient()
        {
            var input = new OrderDtoPost(77, new DateOnly(2026, 12, 20), 60, 4, new List<OrderItemDtoP> { new(1, 3), new(2, 1) });

            var order = mapper.Map<Order>(input);

            Assert.Equal((0, new DateOnly(2026, 12, 20), 60, 4), (order.Id, order.OrderDate, order.TotalPrice, order.UserId));
            Assert.Equal(new[] { (1, 3), (2, 1) }, order.OrderItems.Select(i => (i.ProductId, i.Quantity)));
        }

        [Fact]
        public void Order_MapsToOrderDtoPost()
        {
            var order = new Order
            {
                Id = 9, OrderDate = new DateOnly(2026, 12, 20), TotalPrice = 60, UserId = 4,
                OrderItems = { new OrderItem { ProductId = 1, Quantity = 3 } }
            };

            var dto = mapper.Map<OrderDtoPost>(order);

            Assert.Equal((9, new DateOnly(2026, 12, 20), 60, 4), (dto.orderId, dto.Date, dto.TotalPrice, dto.UserId));
            Assert.Equal(new[] { new OrderItemDtoP(1, 3) }, dto.Products);
        }

        // The repository does not load the user and items of an order, so the mapping must work without them.
        [Fact]
        public void Order_MapsToOrderDtoGet_WhenUserAndItemsAreNotLoaded()
        {
            var dto = mapper.Map<OrderDtoGet>(new Order { Id = 9, TotalPrice = 60 });

            Assert.Equal((9, 60), (dto.Id, dto.TotalPrice));
            Assert.Null(dto.userName);
            Assert.Empty(dto.Products);
        }

        [Fact]
        public void UserDtoPost_MapsEveryFieldToUser()
        {
            var user = mapper.Map<User>(new UserDtoPost("dana@test.com", "pw", "Dana", "Levi"));

            Assert.Equal((0, "dana@test.com", "pw", "Dana", "Levi"),
                (user.Id, user.Email, user.Password, user.FirstName, user.LastName));
        }

        [Fact]
        public void UserDtoGet_ExposesOnlyIdAndNames()
        {
            var names = typeof(UserDtoGet).GetProperties().Select(p => p.Name).Order();

            Assert.Equal(new[] { "FirstName", "Id", "LastName" }, names);
        }
    }
}
