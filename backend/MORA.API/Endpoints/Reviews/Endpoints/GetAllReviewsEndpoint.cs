using MediatR;
using Mora.API.Extensions;
using Mora.Application.Features.Reviews;

namespace Mora.API.Endpoints;

public static class GetAllReviewsEndpoint
{
    public static RouteGroupBuilder MapGetAllReviewsEndpoint(this RouteGroupBuilder group)
    {
        group.MapGet("/", async (ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(new GetAllReviewsQuery(), ct)))
        .WithSummary("List all reviews for moderation")
        .RequireAuthorization(ServiceCollectionExtensions.PolicySupportStaff);

        return group;
    }
}
