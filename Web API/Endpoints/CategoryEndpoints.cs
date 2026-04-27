using Ecommerce.Application.Common.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;

namespace Ecommerce.API.Endpoints;

public static class CategoryEndpoints
{
    public static RouteGroupBuilder MapCategoriesEndpoints(this RouteGroupBuilder group)
    {
        // =========================
        // Public Endpoints
        // =========================

        group.MapGet("/", async (ICategoryRepository repo) =>
        {
            var items = await repo.GetAllAsync();
            return Results.Ok(items);
        })
        .AllowAnonymous();

        group.MapGet("/{id:guid}", async (Guid id, ICategoryRepository repo) =>
        {
            var item = await repo.GetByIdAsync(id);
            return item is null ? Results.NotFound() : Results.Ok(item);
        })
        .AllowAnonymous();


        // =========================
        // Admin Only Endpoints
        // =========================

        group.MapPost("/", async (CreateCategoryDto dto, IMediator mediator) =>
        {
            var id = await mediator.Send(
                new CreateCategoryCommand(dto.Name, dto.Description));

            return Results.Created($"/api/categories/{id}", id);
        })
        .RequireAuthorization(policy => policy.RequireRole("Admin"));


        group.MapPut("/{id:guid}", async (Guid id, CreateCategoryDto dto, IMediator mediator) =>
        {
            var result = await mediator.Send(
                new UpdateCategoryCommand(id, dto.Name, dto.Description));

            return result ? Results.NoContent() : Results.NotFound();
        })
        .RequireAuthorization(policy => policy.RequireRole("Admin"));


        group.MapDelete("/{id:guid}", async (Guid id, IMediator mediator) =>
        {
            var result = await mediator.Send(
                new DeleteCategoryCommand(id));

            return result ? Results.NoContent() : Results.NotFound();
        })
        .RequireAuthorization(policy => policy.RequireRole("Admin"));


        return group;
    }
}
