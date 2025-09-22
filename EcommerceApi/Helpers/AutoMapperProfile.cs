using AutoMapper;
using EcommerceApi.DTOs;
using EcommerceApi.Models;
namespace EcommerceApi.Helpers
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Product, ProductDto>().ReverseMap();
        }
    }
}
