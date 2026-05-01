using Ecommerce.Application.Common.Exceptions;
using Ecommerce.Application.Common.Interfaces;
using Ecommerce.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Application.Orders.Commands.CreateOrder;

// Handles creating an order from user's cart
public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, int>
{
    private readonly IAppDbContext _context;

    public CreateOrderCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<int> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        // Check if user exists
        var userExists = await _context.Users
            .AnyAsync(u => u.Id == request.UserId, cancellationToken);

        if (!userExists)
            throw new NotFoundException("User", request.UserId);

        // Load cart with items and products
        var cart = await _context.Carts
            .Include(c => c.Items)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.UserId == request.UserId, cancellationToken);

        if (cart == null || !cart.Items.Any())
            throw new Exception("Cart is empty");

        // Calculate total price
        decimal totalPrice = cart.Items
            .Sum(i => i.Quantity * i.Product.Price);

        // Create order
        var order = new Order
        {
            UserId = request.UserId,
            TotalPrice = totalPrice,
            Status = OrderStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        await _context.Orders.AddAsync(order, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        return order.Id;
    }
}
