namespace Mora.API.Endpoints;

public static class HomepageEndpoints
{
    public static IEndpointRouteBuilder MapHomepageEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGetHomepageContentEndpoint();
        app.MapUpdateHomepageContentEndpoint();

        return app;
    }
}
