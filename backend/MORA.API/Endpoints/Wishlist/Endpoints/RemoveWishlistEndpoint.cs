using MediatR;
using Mora.Application.Features.CartAndWishlist;

namespace Mora.API.Endpoints;

public static class RemoveWishlistEndpoint
{
    public static RouteGroupBuilder MapRemoveWishlistEndpoint(this RouteGroupBuilder group)
    {
        group.MapDelete("/{productId:long}", async (long productId, ISender sender, CancellationToken ct) =>
        {
            await sender.Send(new RemoveWishlistCommand(productId), ct);
            return Results.NoContent();
        })
        .WithSummary("Remove a product from the wishlist");

        return group;
    }
}
