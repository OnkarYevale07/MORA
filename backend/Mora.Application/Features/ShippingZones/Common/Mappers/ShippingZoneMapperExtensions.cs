using Mora.Domain.Entities;

namespace Mora.Application.Features.AdminAndStore;

public static class ShippingZoneMapperExtensions
{
    public static ShippingZoneResponse ToResponse(this ShippingZone z) => new(
        z.Id, z.Name, z.Regions, z.StandardRate, z.ExpressRate, z.FreeShippingThreshold, z.EstimatedDays, z.Active);

    public static SaveShippingZoneCommand ToCreate(this SaveShippingZoneRequest req) => new(
        null, req.Name, req.Regions, req.StandardRate, req.ExpressRate, req.FreeShippingThreshold, req.EstimatedDays, req.Active);

    public static SaveShippingZoneCommand ToUpdate(this SaveShippingZoneRequest req, long id) => new(
        id, req.Name, req.Regions, req.StandardRate, req.ExpressRate, req.FreeShippingThreshold, req.EstimatedDays, req.Active);
}
