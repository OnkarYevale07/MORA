using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.OrdersAndReturns;

public sealed record UpdateReturnStatusCommand(long ReturnId, string Status) : ICommand<ReturnRequestResponse>;
