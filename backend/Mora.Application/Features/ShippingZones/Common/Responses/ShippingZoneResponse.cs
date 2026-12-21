namespace Mora.Application.Features.AdminAndStore;

public sealed record ShippingZoneResponse(
    long Id,
    string Name,
    string Regions,
    decimal StandardRate,
    decimal ExpressRate,
    decimal FreeShippingThreshold,
    string EstimatedDays,
    bool Active);
