using Application.Carts.Dtos;
using MediatR;

namespace Application.Carts.Queries.GetUserCart;

public record GetUserCartQuery(int UserId) : IRequest<CartDto>;
