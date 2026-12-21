namespace Mora.API.Endpoints;

public static class ReviewEndpoints
{
    public static IEndpointRouteBuilder MapReviewEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGetProductReviewsEndpoint();
        app.MapCreateReviewEndpoint();

        app.MapGroup("/api/v1/reviews")
            .WithTags("Reviews")
            .MapMarkReviewHelpfulEndpoint()
            .MapGetAllReviewsEndpoint()
            .MapUpdateReviewStatusEndpoint();

        return app;
    }
}
