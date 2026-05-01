using Ecommerce.Application.Common.Interfaces;
using Ecommerce.Application.Orders.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Application.Orders.Queries.GetUserOrders;

public class GetUserOrdersQueryHandler
    : IRequestHandler<GetUserOrdersQuery, List<OrderDto>>
{
    private readonly IAppDbContext _context;

    public GetUserOrdersQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<OrderDto>> Handle(GetUserOrdersQuery request, CancellationToken cancellationToken)
    {
        var orders = await _context.Orders
            .Where(o => o.UserId == request.UserId)  // ← حالا int == int
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new OrderDto
            {
                Id = o.Id,
                TotalPrice = o.TotalPrice,
                Status = o.Status.ToString(),
                CreatedAt = o.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return orders;
    }
}
