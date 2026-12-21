using MediatR;
using Mora.Application.Features.OrdersAndReturns;

namespace Mora.API.Endpoints;

public static class CreateOrderEndpoint
{
    public static RouteGroupBuilder MapCreateOrderEndpoint(this RouteGroupBuilder group)
    {
        group.MapPost("/", async (CreateOrderRequest request, ISender sender, CancellationToken ct) =>
        {
            var created = await sender.Send(request.ToCreate(), ct);
            return Results.Created($"/api/v1/orders/{created.OrderNumber}", created);
        })
        .WithSummary("Place a new order");

        return group;
    }
}
