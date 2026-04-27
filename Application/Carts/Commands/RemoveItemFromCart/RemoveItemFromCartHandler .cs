using Application.Common.Interfaces;
using MediatR;

namespace Application.Carts.Commands.RemoveItemFromCart;

public class RemoveItemFromCartHandler : IRequestHandler<RemoveItemFromCartCommand, bool>
{
    private readonly ICartRepository _cartRepository;

    public RemoveItemFromCartHandler(ICartRepository cartRepository)
    {
        _cartRepository = cartRepository;
    }

    public async Task<bool> Handle(RemoveItemFromCartCommand request, CancellationToken cancellationToken)
    {
        // ---------------------------------------------
        // 1) Load user cart
        // ---------------------------------------------
        var cart = await _cartRepository.GetUserCartAsync(request.UserId);

        if (cart == null)
            return false;

        // ---------------------------------------------
        // 2) Remove item
        // ---------------------------------------------
        cart.RemoveItem(request.ProductId);

        // ---------------------------------------------
        // 3) Save changes
        // ---------------------------------------------
        return await _cartRepository.SaveChangesAsync();
    }
}
