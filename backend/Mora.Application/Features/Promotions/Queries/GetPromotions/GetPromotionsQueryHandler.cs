using MediatR;
using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.Extensions;
using Mora.Application.Common.Interfaces;
using Mora.Domain.Entities;

namespace Mora.Application.Features.AdminAndStore;

public sealed class GetPromotionsQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetPromotionsQuery, IReadOnlyList<PromotionResponse>>
{
    public async Task<IReadOnlyList<PromotionResponse>> Handle(GetPromotionsQuery request, CancellationToken cancellationToken)
    {
        var query = db.Promotions.AsNoTracking().AsQueryable();
        query = ApplyFilter(query, request);

        var items = await query
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);

        return items.Select(p => p.ToResponse()).ToList();
    }

    private static IQueryable<Promotion> ApplyFilter(IQueryable<Promotion> query, GetPromotionsQuery request)
    {
        var now = DateTime.UtcNow;
        return query.ApplyFilter(request.ActiveOnly, p => p.Active && p.StartsAtUtc <= now && p.EndsAtUtc >= now);
    }
}
