namespace Mora.Application.Features.Reviews;

public sealed record ReviewResponse(
    long Id,
    long ProductId,
    string ProductName,
    long CustomerId,
    string CustomerName,
    int Rating,
    string Title,
    string Comment,
    bool VerifiedPurchase,
    int HelpfulCount,
    string Status,
    DateTime CreatedAt);
