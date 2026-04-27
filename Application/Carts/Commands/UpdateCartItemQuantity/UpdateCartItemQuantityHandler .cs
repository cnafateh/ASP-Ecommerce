using Application.Common.Interfaces;
using Ecommerce.Application.Common.Interfaces;
using MediatR;

namespace Application.Carts.Commands.UpdateCartItemQuantity;

public class UpdateCartItemQuantityHandler : IRequestHandler<UpdateCartItemQuantityCommand, bool>
{
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;

    public UpdateCartItemQuantityHandler(
        ICartRepository cartRepository,
        IProductRepository productRepository)
    {
        _cartRepository = cartRepository;
        _productRepository = productRepository;
    }

    public async Task<bool> Handle(UpdateCartItemQuantityCommand request, CancellationToken cancellationToken)
    {
        // ---------------------------------------------
        // 1) Validate product existence
        // ---------------------------------------------
        var product = await _productRepository.GetByIdAsync(request.ProductId);

        if (product == null)
            return false;

        // ---------------------------------------------
        // 2) Load user cart
        // ---------------------------------------------
        var cart = await _cartRepository.GetUserCartAsync(request.UserId);

        if (cart == null)
            return false;

        // ---------------------------------------------
        // 3) Update quantity using domain logic
        // ---------------------------------------------
        cart.UpdateItemQuantity(request.ProductId, request.Quantity);

        // ---------------------------------------------
        // 4) Save changes
        // ---------------------------------------------
        return await _cartRepository.SaveChangesAsync();
    }
}
