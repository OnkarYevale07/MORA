using MediatR;
using Mora.Application.Features.Addresses;

namespace Mora.API.Endpoints;

public static class GetAddressesEndpoint
{
    public static RouteGroupBuilder MapGetAddressesEndpoint(this RouteGroupBuilder group)
    {
        group.MapGet("/", async (ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(new GetAddressesQuery(), ct)))
        .WithSummary("List saved addresses for current user");

        return group;
    }
}
