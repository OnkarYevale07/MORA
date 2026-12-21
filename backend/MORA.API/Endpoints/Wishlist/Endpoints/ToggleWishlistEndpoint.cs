using MediatR;
using Mora.Application.Features.CartAndWishlist;

namespace Mora.API.Endpoints;

public static class ToggleWishlistEndpoint
{
    public static RouteGroupBuilder MapToggleWishlistEndpoint(this RouteGroupBuilder group)
    {
        group.MapPost("/{productId:long}/toggle", async (long productId, ISender sender, CancellationToken ct) =>
        {
            var saved = await sender.Send(new ToggleWishlistCommand(productId), ct);
            return Results.Ok(new { wishlisted = saved });
        })
        .WithSummary("Toggle a product in the wishlist");

        return group;
    }
}
