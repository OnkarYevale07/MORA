namespace Mora.API.Endpoints;

public static class ShippingZoneEndpoints
{
    public static IEndpointRouteBuilder MapShippingZoneEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGroup("/api/v1/shipping-zones")
            .WithTags("Shipping")
            .MapGetShippingZonesEndpoint()
            .MapResolvePincodeEndpoint()
            .MapCreateShippingZoneEndpoint()
            .MapUpdateShippingZoneEndpoint();

        return app;
    }
}
