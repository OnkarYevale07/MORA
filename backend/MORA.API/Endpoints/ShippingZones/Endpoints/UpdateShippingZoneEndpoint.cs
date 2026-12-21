using MediatR;
using Mora.API.Extensions;
using Mora.Application.Features.AdminAndStore;

namespace Mora.API.Endpoints;

public static class UpdateShippingZoneEndpoint
{
    public static RouteGroupBuilder MapUpdateShippingZoneEndpoint(this RouteGroupBuilder group)
    {
        group.MapPut("/{id:long}", async (long id, SaveShippingZoneRequest request, ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(request.ToUpdate(id), ct)))
        .WithSummary("Update a shipping zone")
        .RequireAuthorization(ServiceCollectionExtensions.PolicyAdminOnly);

        return group;
    }
}
