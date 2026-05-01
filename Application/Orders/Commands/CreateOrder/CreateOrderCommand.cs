using MediatR;

namespace Ecommerce.Application.Orders.Commands.CreateOrder;

// Command to create a new order
public record CreateOrderCommand(int UserId) : IRequest<int>;
