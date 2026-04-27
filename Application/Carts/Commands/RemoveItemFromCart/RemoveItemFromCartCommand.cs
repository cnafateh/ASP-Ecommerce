using MediatR;
using System;

namespace Application.Carts.Commands.RemoveItemFromCart;

public record RemoveItemFromCartCommand(
    int UserId,
    Guid ProductId
) : IRequest<bool>;
