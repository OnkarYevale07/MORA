namespace Mora.API.Endpoints;

public static class PromotionEndpoints
{
    public static IEndpointRouteBuilder MapPromotionEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGroup("/api/v1/promotions")
            .WithTags("Promotions")
            .MapGetPromotionsEndpoint()
            .MapCreatePromotionEndpoint()
            .MapUpdatePromotionEndpoint()
            .MapTogglePromotionEndpoint();

        return app;
    }
}
