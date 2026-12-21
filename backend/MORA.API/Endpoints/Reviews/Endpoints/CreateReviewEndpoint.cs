using MediatR;
using Mora.Application.Features.Reviews;

namespace Mora.API.Endpoints;

public static class CreateReviewEndpoint
{
    public static IEndpointRouteBuilder MapCreateReviewEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/products/{productId:long}/reviews", async (
            long productId, CreateReviewRequest request, ISender sender, CancellationToken ct) =>
        {
            var created = await sender.Send(request.ToCreate(productId), ct);
            return Results.Created($"/api/v1/reviews/{created.Id}", created);
        })
        .WithTags("Reviews")
        .WithSummary("Submit a product review")
        .RequireAuthorization();

        return app;
    }
}
