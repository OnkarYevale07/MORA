using MediatR;
using Mora.Application.Features.Reviews;

namespace Mora.API.Endpoints;

public static class GetProductReviewsEndpoint
{
    public static IEndpointRouteBuilder MapGetProductReviewsEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/products/{productId:long}/reviews", async (long productId, ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(new GetProductReviewsQuery(productId), ct)))
        .WithTags("Reviews")
        .WithSummary("Get published reviews for a product")
        .AllowAnonymous();

        return app;
    }
}
