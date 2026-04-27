using MediatR;
using System;

namespace Application.Carts.Commands.UpdateCartItemQuantity;

public record UpdateCartItemQuantityCommand(
    int UserId,
    Guid ProductId,
    int Quantity
) : IRequest<bool>;
