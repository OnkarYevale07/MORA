namespace Mora.API.Endpoints;

public static class OrderEndpoints
{
    public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGroup("/api/v1/orders")
            .WithTags("Orders")
            .RequireAuthorization()
            .MapGetOrdersEndpoint()
            .MapGetOrderByNumberEndpoint()
            .MapCreateOrderEndpoint()
            .MapUpdateOrderStatusEndpoint()
            .MapCancelOrderEndpoint();

        return app;
    }
}
