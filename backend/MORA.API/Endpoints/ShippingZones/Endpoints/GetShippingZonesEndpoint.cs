using MediatR;
using Mora.Application.Features.AdminAndStore;

namespace Mora.API.Endpoints;

public static class GetShippingZonesEndpoint
{
    public static RouteGroupBuilder MapGetShippingZonesEndpoint(this RouteGroupBuilder group)
    {
        group.MapGet("/", async (ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(new GetShippingZonesQuery(), ct)))
        .WithSummary("List shipping zones")
        .AllowAnonymous();

        return group;
    }
}
