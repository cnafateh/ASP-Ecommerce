// AddItemToCartHandler.cs
// ----------------------------
// Professional version with product validation
// ----------------------------

using Application.Carts.Commands.AddItemToCart;
using Application.Common.Interfaces;
using Ecommerce.Application.Common.Interfaces;
using MediatR;

public class AddItemToCartHandler : IRequestHandler<AddItemToCartCommand, bool>
{
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;

    public AddItemToCartHandler(
        ICartRepository cartRepository,
        IProductRepository productRepository)
    {
        _cartRepository = cartRepository;
        _productRepository = productRepository;
    }

    public async Task<bool> Handle(AddItemToCartCommand request, CancellationToken cancellationToken)
    {
        // ---------------------------------------------
        // 1) Validate product existence
        // ---------------------------------------------
        var product = await _productRepository.GetByIdAsync(request.ProductId);
        if (product == null)
        {
            // Product does NOT exist => don't proceed
            // Returning false lets the endpoint return BadRequest
            return false;
        }

        // ---------------------------------------------
        // 2) Load or create cart
        // ---------------------------------------------
        var cart = await _cartRepository.GetUserCartAsync(request.UserId);

        if (cart == null)
            cart = await _cartRepository.CreateUserCartAsync(request.UserId);

        // ---------------------------------------------
        // 3) Domain logic: Add or update item
        // ---------------------------------------------
        cart.AddOrUpdateItem(request.ProductId, request.Quantity);

        // ---------------------------------------------
        // 4) Save changes
        // ---------------------------------------------
        return await _cartRepository.SaveChangesAsync();
    }
}
