using Ecommerce.Application.Orders.Commands.CreateOrder;
using Ecommerce.Application.Orders.Queries.GetUserOrders;
using MediatR;
using Microsoft.AspNetCore.Authorization;

namespace Ecommerce.API.Endpoints;

public static class OrderEndpoints
{
    public static void MapOrderEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/orders")
                       .WithTags("Orders")
                       .RequireAuthorization();

        // Create Order
        group.MapPost("/", async (
            int userId,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var orderId = await mediator.Send(
                new CreateOrderCommand(userId),
                cancellationToken);

            return Results.Created($"/api/orders/{orderId}", new
            {
                OrderId = orderId
            });
        })
        .WithName("CreateOrder")
        .WithSummary("Create a new order");

        // Get User Orders
        group.MapGet("/", async (
            int userId,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var orders = await mediator.Send(
                new GetUserOrdersQuery(userId),
                cancellationToken);

            return Results.Ok(orders);
        })
        .WithName("GetUserOrders")
        .WithSummary("Get orders of a user");
    }
}
