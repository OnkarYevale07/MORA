using MediatR;
using Mora.Application.Features.CartAndWishlist;

namespace Mora.API.Endpoints;

public static class GetWishlistEndpoint
{
    public static RouteGroupBuilder MapGetWishlistEndpoint(this RouteGroupBuilder group)
    {
        group.MapGet("/", async (ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(new GetWishlistQuery(), ct)))
        .WithSummary("Get current user's wishlisted products");

        return group;
    }
}
