using Ecommerce.Application.Orders.DTOs;
using MediatR;

namespace Ecommerce.Application.Orders.Queries.GetUserOrders;

// UserId MUST be int because Order.UserId is int
public record GetUserOrdersQuery(int UserId)
    : IRequest<List<OrderDto>>;
