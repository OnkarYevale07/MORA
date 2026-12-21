namespace Mora.Application.Features.OrdersAndReturns;

public sealed record ReturnRequestResponse(
    long Id,
    string ReturnNumber,
    string OrderNumber,
    long CustomerId,
    string CustomerName,
    string ItemName,
    string Sku,
    int Quantity,
    string Reason,
    string? Notes,
    decimal RefundAmount,
    string Status,
    DateTime CreatedAt,
    DateTime UpdatedAt);
