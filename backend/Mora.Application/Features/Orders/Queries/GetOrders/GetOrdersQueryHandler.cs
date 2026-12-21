using MediatR;
using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.Exceptions;
using Mora.Application.Common.Extensions;
using Mora.Application.Common.Interfaces;
using Mora.Domain.Entities;
using Mora.Domain.Enums;

namespace Mora.Application.Features.OrdersAndReturns;

public sealed class GetOrdersQueryHandler(
    IApplicationDbContext db,
    ICurrentUserService currentUser) : IRequestHandler<GetOrdersQuery, IReadOnlyList<OrderResponse>>
{
    public async Task<IReadOnlyList<OrderResponse>> Handle(GetOrdersQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthorizedException();

        var query = db.Orders.AsNoTracking()
            .Include(o => o.Items)
            .Include(o => o.Timeline)
            .AsQueryable();

        query = ApplyFilter(query, request, userId, currentUser.IsStaff);

        var orders = await query
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(cancellationToken);

        return orders.Select(o => o.ToResponse()).ToList();
    }

    private static IQueryable<Order> ApplyFilter(
        IQueryable<Order> query,
        GetOrdersQuery request,
        long userId,
        bool isStaff)
        => query.ApplyFilter(!request.AllOrders || !isStaff, o => o.CustomerId == userId);
}
