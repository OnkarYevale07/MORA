using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.AdminAndStore;

public sealed record GetShippingZonesQuery : IQuery<IReadOnlyList<ShippingZoneResponse>>;
