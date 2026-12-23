namespace Mora.API.Endpoints;

public static class CustomerEndpoints
{
    public static IEndpointRouteBuilder MapCustomerEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGroup("/api/v1/customers")
            .WithTags("Customers")
            .MapGetCustomersEndpoint()
            .MapImportCustomersEndpoint()
            .MapToggleCustomerStatusEndpoint();

        return app;
    }
}
