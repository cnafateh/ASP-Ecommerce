using AutoMapper;
using Ecommerce.Application.Categories.DTOs;
using Ecommerce.Domain.Entities;

public sealed class CategoryMappingProfile : Profile
{
    public CategoryMappingProfile()
    {
        CreateMap<Category, CategoryDto>();
    }
}
