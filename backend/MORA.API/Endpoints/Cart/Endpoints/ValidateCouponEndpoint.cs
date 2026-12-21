using MediatR;
using Mora.Application.Features.CartAndWishlist;

namespace Mora.API.Endpoints;

public static class ValidateCouponEndpoint
{
    public static RouteGroupBuilder MapValidateCouponEndpoint(this RouteGroupBuilder group)
    {
        group.MapPost("/validate-coupon", async (ValidateCouponRequest request, ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(request.ToCommand(), ct)))
        .WithSummary("Validate a coupon code against a subtotal")
        .AllowAnonymous();

        return group;
    }
}
