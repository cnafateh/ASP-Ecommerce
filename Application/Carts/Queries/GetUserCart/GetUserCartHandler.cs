using Application.Common.Interfaces;
using Application.Carts.Dtos;
using MediatR;

namespace Application.Carts.Queries.GetUserCart;

public class GetUserCartHandler
    : IRequestHandler<GetUserCartQuery, CartDto>
{
    private readonly ICartRepository _repo;

    public GetUserCartHandler(ICartRepository repo)
    {
        _repo = repo;
    }

    public async Task<CartDto> Handle(GetUserCartQuery request, CancellationToken cancellationToken)
    {
        var cart = await _repo.GetUserCartAsync(request.UserId);

        if (cart == null)
            return new CartDto();

        return new CartDto
        {
            Id = cart.Id,
            Items = cart.Items.Select(i => new CartItemDto
            {
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                ProductName = i.Product?.Name ?? "",
                Price = i.Product?.Price ?? 0
            }).ToList()
        };
    }
}
