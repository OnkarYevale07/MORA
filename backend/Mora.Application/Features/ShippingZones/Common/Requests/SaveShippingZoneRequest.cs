namespace Mora.Application.Features.AdminAndStore;

public sealed record SaveShippingZoneRequest(
    string Name,
    string Regions,
    decimal StandardRate,
    decimal ExpressRate,
    decimal FreeShippingThreshold,
    string EstimatedDays,
    bool Active);
