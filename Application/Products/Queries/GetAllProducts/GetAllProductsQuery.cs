using Ecommerce.Application.Products.DTOs;
using MediatR;

namespace Ecommerce.Application.Products.Queries.GetAllProducts;

public class GetAllProductsQuery : IRequest<List<ProductDto>>
{
}
