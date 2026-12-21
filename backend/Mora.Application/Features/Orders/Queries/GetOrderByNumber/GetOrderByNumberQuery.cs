using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.OrdersAndReturns;

public sealed record GetOrderByNumberQuery(string OrderNumber) : IQuery<OrderResponse>;
