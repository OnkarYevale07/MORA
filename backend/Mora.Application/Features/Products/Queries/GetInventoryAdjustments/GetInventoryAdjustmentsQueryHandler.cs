using MediatR;
using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.Interfaces;
using Mora.Application.Features.Catalog;

namespace Mora.Application.Features.AdminAndStore;

public sealed class GetInventoryAdjustmentsQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetInventoryAdjustmentsQuery, IReadOnlyList<InventoryAdjustmentResponse>>
{
    public async Task<IReadOnlyList<InventoryAdjustmentResponse>> Handle(GetInventoryAdjustmentsQuery request, CancellationToken cancellationToken)
    {
        var list = await db.InventoryAdjustments.AsNoTracking()
            .OrderByDescending(a => a.CreatedAt)
            .Take(200)
            .ToListAsync(cancellationToken);

        return list.Select(a => a.ToResponse()).ToList();
    }
}
