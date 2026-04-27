using Ecommerce.Application.Common.Models;
using Ecommerce.Application.Products.DTOs;
using MediatR;

namespace Ecommerce.Application.Products.Queries.GetProducts;

public class GetProductsQuery : IRequest<PagedResult<ProductDto>>
{
    public ProductQueryParameters Parameters { get; set; }

    public GetProductsQuery(ProductQueryParameters parameters)
    {
        Parameters = parameters;
    }
}
