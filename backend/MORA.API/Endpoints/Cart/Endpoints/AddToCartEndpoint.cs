using MediatR;
using Mora.Application.Features.CartAndWishlist;

namespace Mora.API.Endpoints;

public static class AddToCartEndpoint
{
    public static RouteGroupBuilder MapAddToCartEndpoint(this RouteGroupBuilder group)
    {
        group.MapPost("/items", async (AddToCartRequest request, ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(request.ToCreate(), ct)))
        .WithSummary("Add an item to the cart");

        return group;
    }
}
