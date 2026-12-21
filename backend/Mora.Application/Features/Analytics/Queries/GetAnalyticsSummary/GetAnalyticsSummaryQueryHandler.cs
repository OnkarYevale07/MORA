using MediatR;
using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.Interfaces;
using Mora.Domain.Enums;

namespace Mora.Application.Features.AdminAndStore;

public sealed class GetAnalyticsSummaryQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetAnalyticsSummaryQuery, AnalyticsSummaryResponse>
{
    public async Task<AnalyticsSummaryResponse> Handle(GetAnalyticsSummaryQuery request, CancellationToken cancellationToken)
    {
        var totalRevenue = await db.Orders
            .Where(o => o.Status != OrderStatus.Cancelled && o.Status != OrderStatus.Refunded)
            .SumAsync(o => (decimal?)o.Total, cancellationToken) ?? 0m;
        var totalOrders = await db.Orders.CountAsync(cancellationToken);
        var totalCustomers = await db.Users.CountAsync(u => u.Role == UserRole.Customer, cancellationToken);
        var activeProducts = await db.Products.CountAsync(p => p.Status == ProductStatus.Active, cancellationToken);
        var lowStockVariants = await db.ProductVariants.CountAsync(v => v.Active && v.Stock <= v.LowStockThreshold, cancellationToken);
        var pendingReturns = await db.ReturnRequests.CountAsync(r => r.Status == ReturnStatus.Requested, cancellationToken);
        var openTickets = await db.SupportTickets.CountAsync(t => t.Status == SupportTicketStatus.Open, cancellationToken);

        return new AnalyticsSummaryResponse(totalRevenue, totalOrders, totalCustomers, activeProducts, lowStockVariants, pendingReturns, openTickets);
    }
}
