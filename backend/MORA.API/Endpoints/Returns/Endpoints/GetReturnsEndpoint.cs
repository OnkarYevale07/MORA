using MediatR;
using Mora.Application.Features.OrdersAndReturns;

namespace Mora.API.Endpoints;

public static class GetReturnsEndpoint
{
    public static RouteGroupBuilder MapGetReturnsEndpoint(this RouteGroupBuilder group)
    {
        group.MapGet("/", async (bool all = false, ISender sender = null!, CancellationToken ct = default) =>
            Results.Ok(await sender.Send(new GetReturnsQuery(all), ct)))
        .WithSummary("List return requests");

        return group;
    }
}
