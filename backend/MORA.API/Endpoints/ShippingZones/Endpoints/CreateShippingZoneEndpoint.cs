using MediatR;
using Mora.API.Extensions;
using Mora.Application.Features.AdminAndStore;

namespace Mora.API.Endpoints;

public static class CreateShippingZoneEndpoint
{
    public static RouteGroupBuilder MapCreateShippingZoneEndpoint(this RouteGroupBuilder group)
    {
        group.MapPost("/", async (SaveShippingZoneRequest request, ISender sender, CancellationToken ct) =>
        {
            var created = await sender.Send(request.ToCreate(), ct);
            return Results.Created($"/api/v1/shipping-zones/{created.Id}", created);
        })
        .WithSummary("Create a shipping zone")
        .RequireAuthorization(ServiceCollectionExtensions.PolicyAdminOnly);

        return group;
    }
}
