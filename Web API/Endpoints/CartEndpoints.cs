// CartEndpoints.cs

using Application.Carts.Commands.AddItemToCart;
using Application.Carts.Commands.RemoveItemFromCart;
using Application.Carts.Commands.UpdateCartItemQuantity;
using Application.Carts.Queries.GetUserCart;
using MediatR;
using System.Security.Claims;

namespace Ecommerce.WebApi.Endpoints;

public static class CartEndpoints
{
    public static void MapCartEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/cart")
            .RequireAuthorization()
            .WithTags("Cart");

        // -----------------------------------------------------------
        // GET /api/cart
        // -----------------------------------------------------------
        group.MapGet("/", async (IMediator mediator, HttpContext context) =>
        {
            var userId = GetUserId(context);
            if (userId == null) return Results.Unauthorized();

            var result = await mediator.Send(new GetUserCartQuery(userId.Value));
            return Results.Ok(result);
        });

        // -----------------------------------------------------------
        // POST /api/cart/items
        // -----------------------------------------------------------
        group.MapPost("/items", async (
            AddItemToCartCommand command,
            IMediator mediator,
            HttpContext context) =>
        {
            var userId = GetUserId(context);
            if (userId == null) return Results.Unauthorized();

            command = command with { UserId = userId.Value };

            var result = await mediator.Send(command);

            return Results.Ok(result);
        });

        // -----------------------------------------------------------
        // PUT /api/cart/items
        // -----------------------------------------------------------
        group.MapPut("/items", async (
            UpdateCartItemQuantityCommand command,
            IMediator mediator,
            HttpContext context) =>
        {
            var userId = GetUserId(context);
            if (userId == null) return Results.Unauthorized();

            command = command with { UserId = userId.Value };

            var result = await mediator.Send(command);

            return Results.Ok(result);
        });

        // -----------------------------------------------------------
        // DELETE /api/cart/items/{productId}
        // -----------------------------------------------------------
        group.MapDelete("/items/{productId:guid}", async (
            Guid productId,
            IMediator mediator,
            HttpContext context) =>
        {
            var userId = GetUserId(context);
            if (userId == null) return Results.Unauthorized();

            var command = new RemoveItemFromCartCommand(userId.Value, productId);

            var result = await mediator.Send(command);

            return Results.Ok(result);
        });
    }

    // -----------------------------------------------------------
    // Extract user id from JWT token
    // -----------------------------------------------------------
    private static int? GetUserId(HttpContext context)
    {
        var claim = context.User.FindFirst(ClaimTypes.NameIdentifier);
        if (claim == null) return null;

        return int.Parse(claim.Value);
    }
}
