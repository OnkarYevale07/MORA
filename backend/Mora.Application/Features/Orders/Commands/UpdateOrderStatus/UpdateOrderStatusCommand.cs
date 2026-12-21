using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.OrdersAndReturns;

public sealed record UpdateOrderStatusCommand(
    string OrderNumber,
    string Status,
    string? Note,
    string? TrackingNumber,
    string? Carrier) : ICommand<OrderResponse>;
