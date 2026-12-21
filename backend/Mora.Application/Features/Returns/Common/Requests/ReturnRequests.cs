namespace Mora.Application.Features.OrdersAndReturns;

public sealed record CreateReturnRequestModel(
    string OrderNumber,
    string ItemName,
    string Sku,
    int Quantity,
    string Reason,
    string? Notes,
    decimal RefundAmount);

public sealed record UpdateReturnStatusRequest(string Status);
