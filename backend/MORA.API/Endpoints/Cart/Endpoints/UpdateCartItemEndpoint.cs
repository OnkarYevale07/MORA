using MediatR;
using Mora.Application.Features.CartAndWishlist;

namespace Mora.API.Endpoints;

public static class UpdateCartItemEndpoint
{
    public static RouteGroupBuilder MapUpdateCartItemEndpoint(this RouteGroupBuilder group)
    {
        group.MapPut("/items/{id:long}", async (long id, UpdateCartItemRequest request, ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(request.ToUpdate(id), ct)))
        .WithSummary("Update cart item quantity");

        return group;
    }
}
