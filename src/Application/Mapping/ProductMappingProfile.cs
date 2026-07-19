using Application.DTOs;
using AutoMapper;
using Domain.Entities;

namespace Application.Mapping;

public class ProductMappingProfile : Profile
{
    public ProductMappingProfile()
    {
        CreateMap<Product, ProductResponseDto>().ReverseMap();
        CreateMap<ProductRequestDto, Product>().ReverseMap();
        CreateMap<Item, ItemResponseDto>().ReverseMap();
    }
}
