using MediatR;
using Mora.Application.Common.Extensions;
using Mora.Application.Common.Interfaces;
using Mora.Domain.Entities;

namespace Mora.Application.Features.AdminAndStore;

public sealed class SaveShippingZoneCommandHandler(IApplicationDbContext db) : IRequestHandler<SaveShippingZoneCommand, ShippingZoneResponse>
{
    public async Task<ShippingZoneResponse> Handle(SaveShippingZoneCommand request, CancellationToken cancellationToken)
    {
        ShippingZone zone;
        if (request.Id.HasValue)
        {
            zone = await db.ShippingZones.GetByIdAsync(request.Id.Value, cancellationToken);
        }
        else
        {
            zone = new ShippingZone();
            db.ShippingZones.Add(zone);
        }

        zone.Name = request.Name.Trim();
        zone.Regions = request.Regions.Trim();
        zone.StandardRate = request.StandardRate;
        zone.ExpressRate = request.ExpressRate;
        zone.FreeShippingThreshold = request.FreeShippingThreshold;
        zone.EstimatedDays = request.EstimatedDays.Trim();
        zone.Active = request.Active;

        await db.SaveChangesAsync(cancellationToken);
        return zone.ToResponse();
    }
}
