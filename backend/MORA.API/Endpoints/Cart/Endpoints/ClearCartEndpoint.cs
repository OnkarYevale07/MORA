using MediatR;
using Mora.Application.Features.CartAndWishlist;

namespace Mora.API.Endpoints;

public static class ClearCartEndpoint
{
    public static RouteGroupBuilder MapClearCartEndpoint(this RouteGroupBuilder group)
    {
        group.MapDelete("/", async (ISender sender, CancellationToken ct) =>
        {
            await sender.Send(new ClearCartCommand(), ct);
            return Results.NoContent();
        })
        .WithSummary("Clear all items from the cart");

        return group;
    }
}
