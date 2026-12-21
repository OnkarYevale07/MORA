using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.AdminAndStore;

public sealed record SaveShippingZoneCommand(
    long? Id,
    string Name,
    string Regions,
    decimal StandardRate,
    decimal ExpressRate,
    decimal FreeShippingThreshold,
    string EstimatedDays,
    bool Active) : ICommand<ShippingZoneResponse>;
