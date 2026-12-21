namespace Mora.API.Endpoints;

public static class AddressEndpoints
{
    public static IEndpointRouteBuilder MapAddressEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGroup("/api/v1/addresses")
            .WithTags("Addresses")
            .RequireAuthorization()
            .MapGetAddressesEndpoint()
            .MapCreateAddressEndpoint()
            .MapUpdateAddressEndpoint()
            .MapDeleteAddressEndpoint()
            .MapSetDefaultAddressEndpoint();

        return app;
    }
}
