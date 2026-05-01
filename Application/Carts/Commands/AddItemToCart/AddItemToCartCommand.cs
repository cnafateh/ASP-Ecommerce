using MediatR;
using System;

namespace Application.Carts.Commands.AddItemToCart;

public record AddItemToCartCommand(
    int UserId,
    Guid ProductId,
    int Quantity
) : IRequest<bool>;

