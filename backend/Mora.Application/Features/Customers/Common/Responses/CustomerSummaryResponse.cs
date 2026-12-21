namespace Mora.Application.Features.AdminAndStore;

public sealed record CustomerSummaryResponse(
    long Id,
    string FullName,
    string Email,
    string Phone,
    string Status,
    int TotalOrders,
    decimal TotalSpent,
    DateTime? LastOrderAt,
    DateTime JoinedAt);
