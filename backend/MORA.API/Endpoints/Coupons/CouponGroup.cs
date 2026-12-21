using Mora.API.Extensions;

namespace Mora.API.Endpoints;

public static class CouponEndpoints
{
    public static IEndpointRouteBuilder MapCouponEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGroup("/api/v1/coupons")
            .WithTags("Coupons")
            .RequireAuthorization(ServiceCollectionExtensions.PolicyCatalogStaff)
            .MapGetCouponsEndpoint()
            .MapCreateCouponEndpoint()
            .MapUpdateCouponEndpoint()
            .MapDeleteCouponEndpoint();

        return app;
    }
}
