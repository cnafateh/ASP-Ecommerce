using Ecommerce.Application.Categories.DTOs;
using MediatR;

public sealed record GetCategoriesQuery() : IRequest<List<CategoryDto>>;
