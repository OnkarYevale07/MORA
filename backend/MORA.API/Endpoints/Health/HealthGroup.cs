namespace Mora.API.Endpoints;

public static class HealthEndpoints
{
    public static IEndpointRouteBuilder MapHealthEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGroup("/api/v1/health")
            .WithTags("System")
            .MapGetHealthEndpoint();

        return app;
    }
}
