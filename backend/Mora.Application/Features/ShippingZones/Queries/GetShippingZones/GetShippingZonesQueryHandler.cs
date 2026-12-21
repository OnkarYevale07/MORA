using MediatR;
using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.Interfaces;

namespace Mora.Application.Features.AdminAndStore;

public sealed class GetShippingZonesQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetShippingZonesQuery, IReadOnlyList<ShippingZoneResponse>>
{
    public async Task<IReadOnlyList<ShippingZoneResponse>> Handle(GetShippingZonesQuery request, CancellationToken cancellationToken)
    {
        var items = await db.ShippingZones.AsNoTracking().OrderBy(z => z.Name).ToListAsync(cancellationToken);
        return items.Select(z => z.ToResponse()).ToList();
    }
}
