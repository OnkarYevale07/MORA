using MediatR;
using Mora.Application.Features.OrdersAndReturns;

namespace Mora.API.Endpoints;

public static class GetOrdersEndpoint
{
    public static RouteGroupBuilder MapGetOrdersEndpoint(this RouteGroupBuilder group)
    {
        group.MapGet("/", async (bool all = false, ISender sender = null!, CancellationToken ct = default) =>
            Results.Ok(await sender.Send(new GetOrdersQuery(all), ct)))
        .WithSummary("List orders (customer's own, or all for staff when all=true)");

        return group;
    }
}
