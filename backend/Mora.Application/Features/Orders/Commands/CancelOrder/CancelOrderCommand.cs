using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.OrdersAndReturns;

public sealed record CancelOrderCommand(string OrderNumber, string? Reason) : ICommand<OrderResponse>;
