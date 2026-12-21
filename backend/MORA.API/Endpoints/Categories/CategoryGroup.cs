namespace Mora.API.Endpoints;

public static class CategoryEndpoints
{
    public static IEndpointRouteBuilder MapCategoryEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGroup("/api/v1/categories")
            .WithTags("Categories")
            .MapGetCategoriesEndpoint()
            .MapGetCategoryBySlugEndpoint()
            .MapCreateCategoryEndpoint()
            .MapUpdateCategoryEndpoint()
            .MapDeleteCategoryEndpoint();

        return app;
    }
}
