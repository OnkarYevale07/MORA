namespace Mora.API.Endpoints;

public static class ShippingZoneEndpoints
{
    public static IEndpointRouteBuilder MapShippingZoneEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGroup("/api/v1/shipping-zones")
            .WithTags("Shipping")
            .MapGetShippingZonesEndpoint()
            .MapCreateShippingZoneEndpoint()
            .MapUpdateShippingZoneEndpoint();

        return app;
    }
}
