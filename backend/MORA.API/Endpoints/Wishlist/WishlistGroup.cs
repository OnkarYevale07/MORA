namespace Mora.API.Endpoints;

public static class WishlistEndpoints
{
    public static IEndpointRouteBuilder MapWishlistEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGroup("/api/v1/wishlist")
            .WithTags("Wishlist")
            .RequireAuthorization()
            .MapGetWishlistEndpoint()
            .MapToggleWishlistEndpoint()
            .MapRemoveWishlistEndpoint();

        return app;
    }
}
