using AutoMapper;
using DTOs;
using Entities;

namespace WebApi
{
    public class Mapper : Profile
    {
        public Mapper()
        {
            CreateMap<Category, CategoryDto>()
                .ForCtorParam("name", o => o.MapFrom(s => s.CategoryName));

            CreateMap<Product, ProductDto>()
                .ForCtorParam("Name", o => o.MapFrom(s => s.ProductName))
                .ForCtorParam("Image", o => o.MapFrom(s => s.ImageName));

            CreateMap<OrderItem, OrderItemDtoG>()
                .ForCtorParam("ProductName", o => o.MapFrom(s => s.Product.ProductName));
            CreateMap<OrderItem, OrderItemDtoP>();
            CreateMap<OrderItemDtoP, OrderItem>();

            CreateMap<Order, OrderDtoGet>()
                .ForCtorParam("Date", o => o.MapFrom(s => s.OrderDate))
                .ForCtorParam("Products", o => o.MapFrom(s => s.OrderItems))
                .ForCtorParam("userName", o => o.MapFrom(s => s.User.FirstName + " " + s.User.LastName));

            CreateMap<Order, OrderDtoPost>()
                .ForCtorParam("orderId", o => o.MapFrom(s => s.Id))
                .ForCtorParam("Date", o => o.MapFrom(s => s.OrderDate))
                .ForCtorParam("Products", o => o.MapFrom(s => s.OrderItems));
            
            CreateMap<User, UserDtoGet>();
            CreateMap<UserDtoPost, User>();
            // The database generates the Id, so an id sent by the client is ignored.
            CreateMap<OrderDtoPost, Order>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.OrderDate, o => o.MapFrom(s => s.Date))
                .ForMember(d => d.OrderItems, o => o.MapFrom(s => s.Products));
        }
    }
}
