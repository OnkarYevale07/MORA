namespace Mora.API.Endpoints;

public static class BrandEndpoints
{
    public static IEndpointRouteBuilder MapBrandEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGroup("/api/v1/brands")
            .WithTags("Brands")
            .MapGetBrandsEndpoint()
            .MapCreateBrandEndpoint()
            .MapUpdateBrandEndpoint()
            .MapDeleteBrandEndpoint();

        return app;
    }
}
