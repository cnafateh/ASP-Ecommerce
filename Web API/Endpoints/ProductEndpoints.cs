using Ecommerce.Application.Common.Models;
using Ecommerce.Application.Products.Queries.GetProducts;
using MediatR;

namespace Ecommerce.API.Endpoints;

public static class ProductEndpoints
{
    public static RouteGroupBuilder MapProductsEndpoints(this RouteGroupBuilder group)
    {
        // =========================
        // PUBLIC ENDPOINTS
        // =========================

        group.MapGet("/", async (HttpRequest request, IMediator mediator) =>
        {
            // خواندن پارامترها از Query های موجود در درخواست HTTP
            var parameters = new ProductQueryParameters
            {
                Search = request.Query["search"],
                Page = int.TryParse(request.Query["page"], out var p) ? p : 1,
                PageSize = int.TryParse(request.Query["pageSize"], out var s) ? s : 10
            };

            // عبور دادن این پارامترها به سازنده GetProductsQuery
            var query = new GetProductsQuery(parameters);
            var result = await mediator.Send(query);

            return Results.Ok(result);
        })
.AllowAnonymous();

        // =========================
        // ADMIN ONLY ENDPOINTS
        // =========================

        group.MapPost("/", async (CreateProductCommand cmd, IMediator mediator) =>
        {
            // این result یک Guid است
            var result = await mediator.Send(cmd);

            return Results.Created($"/api/products/{result}", new { id = result });
        })
        .RequireAuthorization(policy => policy.RequireRole("Admin"));

        group.MapPut("/{id:guid}", async (Guid id, UpdateProductCommand cmd, IMediator mediator) =>
        {
            cmd.Id = id;
            var result = await mediator.Send(cmd);
            return Results.Ok(result);
        })
        .RequireAuthorization(policy => policy.RequireRole("Admin"));

        group.MapDelete("/{id:guid}", async (Guid id, IMediator mediator) =>
        {
            await mediator.Send(new DeleteProductCommand(id));
            return Results.NoContent();
        })
        .RequireAuthorization(policy => policy.RequireRole("Admin"));

        return group;
    }
}
