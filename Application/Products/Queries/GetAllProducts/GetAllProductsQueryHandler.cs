using Ecommerce.Application.Products.DTOs;
using Ecommerce.Application.Common.Interfaces;
using MediatR;
using AutoMapper;

namespace Ecommerce.Application.Products.Queries.GetAllProducts;

public class GetAllProductsQueryHandler
    : IRequestHandler<GetAllProductsQuery, List<ProductDto>>
{
    private readonly IProductRepository _repository;
    private readonly IMapper _mapper;

    public GetAllProductsQueryHandler(
        IProductRepository repository,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<ProductDto>> Handle(
        GetAllProductsQuery request,
        CancellationToken cancellationToken)
    {
        var products = await _repository.GetAllAsync();

        var result = _mapper.Map<List<ProductDto>>(products);

        return result;
    }
}
