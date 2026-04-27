using AutoMapper;
using Ecommerce.Application.Products.DTOs;
using Ecommerce.Domain.Entities;

namespace Ecommerce.Application.Mappings;

public class ProductMappingProfile : Profile
{
    public ProductMappingProfile()
    {
        // Entity → DTO
        CreateMap<Product, ProductDto>();

        // Command → Entity
        CreateMap<CreateProductCommand, Product>()
            .ForCtorParam("categoryId", opt => opt.MapFrom(src => src.CategoryId));
    }
}
