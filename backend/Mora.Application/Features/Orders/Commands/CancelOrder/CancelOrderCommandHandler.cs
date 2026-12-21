using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Mora.Application.Common.Exceptions;
using Mora.Application.Common.Extensions;
using Mora.Application.Common.Interfaces;
using Mora.Application.Common.Models;
using Mora.Domain.Entities;
using Mora.Domain.Enums;
using Mora.Domain.Exceptions;

namespace Mora.Application.Features.OrdersAndReturns;

public sealed class CancelOrderCommandHandler(
    IApplicationDbContext db,
    ICurrentUserService currentUser,
    ILogger<CancelOrderCommandHandler> logger) : IRequestHandler<CancelOrderCommand, OrderResponse>
{
    public async Task<OrderResponse> Handle(CancelOrderCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthorizedException();
        var canManageAnyOrder = currentUser.IsInRole(UserRole.Admin, UserRole.Support);

        var order = await db.Orders
            .Include(o => o.Items)
            .Include(o => o.Timeline)
            .GetSingleAsync(o => o.OrderNumber == request.OrderNumber, request.OrderNumber, cancellationToken);

        if (order.CustomerId != userId && !canManageAnyOrder)
            throw new ForbiddenAccessException();

        if (order.Status is not (OrderStatus.Placed or OrderStatus.Confirmed or OrderStatus.Processing))
            throw new BusinessRuleException($"Order in status '{order.Status.ToApiString()}' cannot be cancelled.");

        order.Status = OrderStatus.Cancelled;
        order.Timeline.Add(new ShipmentEvent
        {
            OrderId = order.Id,
            Status = OrderStatus.Cancelled,
            Title = "Cancelled",
            Description = string.IsNullOrWhiteSpace(request.Reason) ? "Order cancelled by user." : request.Reason.Trim(),
            TimestampUtc = DateTime.UtcNow
        });

        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Order {OrderNumber} cancelled by {UserId}", order.OrderNumber, userId);
        return order.ToResponse();
    }
}
