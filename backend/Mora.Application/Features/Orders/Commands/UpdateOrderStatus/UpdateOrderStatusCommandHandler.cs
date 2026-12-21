using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Mora.Application.Common.Extensions;
using Mora.Application.Common.Interfaces;
using Mora.Application.Common.Models;
using Mora.Domain.Entities;
using Mora.Domain.Enums;
using Mora.Domain.Exceptions;

namespace Mora.Application.Features.OrdersAndReturns;

public sealed class UpdateOrderStatusCommandHandler(
    IApplicationDbContext db,
    ILogger<UpdateOrderStatusCommandHandler> logger) : IRequestHandler<UpdateOrderStatusCommand, OrderResponse>
{
    public async Task<OrderResponse> Handle(UpdateOrderStatusCommand request, CancellationToken cancellationToken)
    {
        if (!EnumContractMapper.TryParseSnakeEnum<OrderStatus>(request.Status, out var newStatus))
            throw new BusinessRuleException($"Invalid order status '{request.Status}'.");

        var order = await db.Orders
            .Include(o => o.Items)
            .Include(o => o.Timeline)
            .GetSingleAsync(o => o.OrderNumber == request.OrderNumber, request.OrderNumber, cancellationToken);

        order.Status = newStatus;
        if (!string.IsNullOrWhiteSpace(request.TrackingNumber))
            order.TrackingNumber = request.TrackingNumber.Trim();
        if (!string.IsNullOrWhiteSpace(request.Carrier))
            order.Carrier = request.Carrier.Trim();
        if (newStatus == OrderStatus.Refunded)
            order.PaymentStatus = PaymentStatus.Refunded;

        var title = newStatus switch
        {
            OrderStatus.Placed => "Order Placed",
            OrderStatus.Confirmed => "Order Confirmed",
            OrderStatus.Processing => "Preparing Shipment",
            OrderStatus.Shipped => "Shipped",
            OrderStatus.OutForDelivery => "Out for Delivery",
            OrderStatus.Delivered => "Delivered",
            OrderStatus.Cancelled => "Cancelled",
            OrderStatus.Returned => "Returned",
            OrderStatus.Refunded => "Refunded",
            _ => newStatus.ToString()
        };

        order.Timeline.Add(new ShipmentEvent
        {
            OrderId = order.Id,
            Status = newStatus,
            Title = title,
            Description = request.Note ?? $"Order marked as {title.ToLowerInvariant()}.",
            TimestampUtc = DateTime.UtcNow
        });

        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Order {OrderNumber} status updated to {Status}", order.OrderNumber, newStatus);

        return order.ToResponse();
    }
}
