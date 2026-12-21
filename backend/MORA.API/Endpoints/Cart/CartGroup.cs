namespace Mora.API.Endpoints;

public static class CartEndpoints
{
    public static IEndpointRouteBuilder MapCartEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGroup("/api/v1/cart")
            .WithTags("Cart")
            .RequireAuthorization()
            .MapGetCartEndpoint()
            .MapAddToCartEndpoint()
            .MapUpdateCartItemEndpoint()
            .MapRemoveCartItemEndpoint()
            .MapClearCartEndpoint()
            .MapValidateCouponEndpoint();

        return app;
    }
}
