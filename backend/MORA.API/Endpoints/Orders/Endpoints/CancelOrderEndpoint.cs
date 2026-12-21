using MediatR;
using Mora.Application.Features.OrdersAndReturns;

namespace Mora.API.Endpoints;

public static class CancelOrderEndpoint
{
    public static RouteGroupBuilder MapCancelOrderEndpoint(this RouteGroupBuilder group)
    {
        group.MapPost("/{orderNumber}/cancel", async (
            string orderNumber, CancelOrderRequest? request, ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(request.ToCommand(orderNumber), ct)))
        .WithSummary("Cancel an eligible order");

        return group;
    }
}
