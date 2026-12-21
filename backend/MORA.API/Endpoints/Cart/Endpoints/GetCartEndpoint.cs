using MediatR;
using Mora.Application.Features.CartAndWishlist;

namespace Mora.API.Endpoints;

public static class GetCartEndpoint
{
    public static RouteGroupBuilder MapGetCartEndpoint(this RouteGroupBuilder group)
    {
        group.MapGet("/", async (string? couponCode, ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(new GetCartQuery(couponCode), ct)))
        .WithSummary("Get current user's cart items and summary");

        return group;
    }
}
