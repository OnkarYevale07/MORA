using MediatR;
using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.Exceptions;
using Mora.Application.Common.Extensions;
using Mora.Application.Common.Interfaces;
using Mora.Domain.Enums;

namespace Mora.Application.Features.OrdersAndReturns;

public sealed class GetOrderByNumberQueryHandler(
    IApplicationDbContext db,
    ICurrentUserService currentUser) : IRequestHandler<GetOrderByNumberQuery, OrderResponse>
{
    public async Task<OrderResponse> Handle(GetOrderByNumberQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthorizedException();

        var order = await db.Orders.AsNoTracking()
            .Include(o => o.Items)
            .Include(o => o.Timeline)
            .GetSingleAsync(o => o.OrderNumber == request.OrderNumber, request.OrderNumber, cancellationToken);

        if (order.CustomerId != userId && !currentUser.IsStaff)
            throw new ForbiddenAccessException();

        return order.ToResponse();
    }
}
