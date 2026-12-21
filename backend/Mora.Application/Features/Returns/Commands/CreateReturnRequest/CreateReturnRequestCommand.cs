using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.OrdersAndReturns;

public sealed record CreateReturnRequestCommand(
    string OrderNumber,
    string ItemName,
    string Sku,
    int Quantity,
    string Reason,
    string? Notes,
    decimal RefundAmount) : ICommand<ReturnRequestResponse>;
