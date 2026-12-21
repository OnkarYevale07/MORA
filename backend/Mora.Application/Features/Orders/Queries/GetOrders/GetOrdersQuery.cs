using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.OrdersAndReturns;

public sealed record GetOrdersQuery(bool AllOrders = false) : IQuery<IReadOnlyList<OrderResponse>>;
