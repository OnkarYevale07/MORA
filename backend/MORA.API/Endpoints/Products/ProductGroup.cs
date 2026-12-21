namespace Mora.API.Endpoints;

public static class ProductEndpoints
{
    public static IEndpointRouteBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGroup("/api/v1/products")
            .WithTags("Products")
            .MapGetProductsEndpoint()
            .MapGetProductSuggestionsEndpoint()
            .MapGetProductByIdOrSlugEndpoint()
            .MapCreateProductEndpoint()
            .MapUpdateProductEndpoint()
            .MapDeleteProductEndpoint()
            .MapAdjustVariantStockEndpoint();

        app.MapGetInventoryAdjustmentsEndpoint();

        return app;
    }
}
