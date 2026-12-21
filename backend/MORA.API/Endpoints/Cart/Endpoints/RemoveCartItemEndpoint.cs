using MediatR;
using Mora.Application.Features.CartAndWishlist;

namespace Mora.API.Endpoints;

public static class RemoveCartItemEndpoint
{
    public static RouteGroupBuilder MapRemoveCartItemEndpoint(this RouteGroupBuilder group)
    {
        group.MapDelete("/items/{id:long}", async (long id, ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(new RemoveCartItemCommand(id), ct)))
        .WithSummary("Remove an item from the cart");

        return group;
    }
}
