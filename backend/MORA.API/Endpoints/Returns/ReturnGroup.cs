namespace Mora.API.Endpoints;

public static class ReturnEndpoints
{
    public static IEndpointRouteBuilder MapReturnEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGroup("/api/v1/returns")
            .WithTags("Returns")
            .RequireAuthorization()
            .MapGetReturnsEndpoint()
            .MapCreateReturnEndpoint()
            .MapUpdateReturnStatusEndpoint();

        return app;
    }
}
