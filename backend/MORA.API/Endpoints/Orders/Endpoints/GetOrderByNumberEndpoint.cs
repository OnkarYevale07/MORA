using MediatR;
using Mora.Application.Features.OrdersAndReturns;

namespace Mora.API.Endpoints;

public static class GetOrderByNumberEndpoint
{
    public static RouteGroupBuilder MapGetOrderByNumberEndpoint(this RouteGroupBuilder group)
    {
        group.MapGet("/{orderNumber}", async (string orderNumber, ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(new GetOrderByNumberQuery(orderNumber), ct)))
        .WithSummary("Get order details and shipment timeline by order number");

        return group;
    }
}
