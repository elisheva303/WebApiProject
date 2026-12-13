using AutoMapper;
using DTOs;
using Repositories.Models;

namespace WebApi
{
    public class Mapper : Profile
    {
        public Mapper()
        {
            CreateMap<Category,CategoryDto>().ReverseMap();
            CreateMap<Product, ProductDto>().ReverseMap();
            CreateMap<Order, OrderDtoGet>().ReverseMap();
            CreateMap<Order, OrderDtoPost>().ReverseMap();




        }


    }
}
