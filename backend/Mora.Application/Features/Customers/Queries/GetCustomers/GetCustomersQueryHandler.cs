using MediatR;
using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.Interfaces;
using Mora.Application.Common.Models;
using Mora.Domain.Enums;

namespace Mora.Application.Features.AdminAndStore;

public sealed class GetCustomersQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetCustomersQuery, IReadOnlyList<CustomerSummaryResponse>>
{
    public async Task<IReadOnlyList<CustomerSummaryResponse>> Handle(GetCustomersQuery request, CancellationToken cancellationToken)
    {
        var customers = await db.Users.AsNoTracking()
            .Where(u => u.Role == UserRole.Customer)
            .Select(u => new
            {
                u.Id, u.FullName, u.Email, u.Phone, u.Status, u.CreatedAt,
                TotalOrders = u.Orders.Count,
                TotalSpent = u.Orders.Where(o => o.Status != OrderStatus.Cancelled).Sum(o => (decimal?)o.Total) ?? 0m,
                LastOrderAt = u.Orders.Max(o => (DateTime?)o.CreatedAt)
            })
            .OrderByDescending(u => u.CreatedAt)
            .ToListAsync(cancellationToken);

        return customers.Select(c => new CustomerSummaryResponse(
            c.Id, c.FullName, c.Email, c.Phone, c.Status.ToApiString(),
            c.TotalOrders, c.TotalSpent, c.LastOrderAt, c.CreatedAt)).ToList();
    }
}
