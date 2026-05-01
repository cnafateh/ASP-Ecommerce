using Application.Common.Interfaces;
using Ecommerce.Application.Common.Exceptions;
using Ecommerce.Application.Common.Interfaces;
using MediatR;

namespace Application.Carts.Commands.AddItemToCart;

public class AddItemToCartCommandHandler : IRequestHandler<AddItemToCartCommand, bool>
{
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;

    public AddItemToCartCommandHandler(
        ICartRepository cartRepository,
        IProductRepository productRepository)
    {
        _cartRepository = cartRepository;
        _productRepository = productRepository;
    }

    public async Task<bool> Handle(AddItemToCartCommand request, CancellationToken cancellationToken)
    {
        // ---------------------------------------------------------
        // 1) Check if Product exists (prevents FK error → 500)
        // ---------------------------------------------------------
        var product = await _productRepository.GetByIdAsync(request.ProductId);

        if (product is null)
            throw new NotFoundException("Product", request.ProductId);

        // ---------------------------------------------------------
        // 2) Get or Create user's cart
        // ---------------------------------------------------------
        var cart = await _cartRepository.GetUserCartAsync(request.UserId);

        if (cart == null)
            cart = await _cartRepository.CreateUserCartAsync(request.UserId);

        // ---------------------------------------------------------
        // 3) Add or Update item (Domain logic)
        // ---------------------------------------------------------
        cart.AddOrUpdateItem(request.ProductId, request.Quantity);

        // ---------------------------------------------------------
        // 4) Save changes to DB
        // ---------------------------------------------------------
        return await _cartRepository.SaveChangesAsync();
    }
}
