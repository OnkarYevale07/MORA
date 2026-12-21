using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.OrdersAndReturns;

public sealed record GetReturnsQuery(bool AllReturns = false) : IQuery<IReadOnlyList<ReturnRequestResponse>>;
