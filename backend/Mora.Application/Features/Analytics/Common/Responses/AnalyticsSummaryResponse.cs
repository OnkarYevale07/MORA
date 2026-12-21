namespace Mora.Application.Features.AdminAndStore;

public sealed record AnalyticsSummaryResponse(
    decimal TotalRevenue,
    int TotalOrders,
    int TotalCustomers,
    int ActiveProducts,
    int LowStockVariants,
    int PendingReturns,
    int OpenTickets);
