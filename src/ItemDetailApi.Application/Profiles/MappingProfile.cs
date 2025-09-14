using AutoMapper;
using ItemDetailApi.Domain.Entities;
using ItemDetailApi.Application.DTOs;

namespace ItemDetailApi.Application.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Product, ProductDto>();
            CreateMap<Seller, SellerDto>();
            CreateMap<Category, CategoryDto>();
            CreateMap<SellerLocation, SellerLocationDto>();
            CreateMap<ProductDetails, ProductDetailsDto>();
        }
    }
}
