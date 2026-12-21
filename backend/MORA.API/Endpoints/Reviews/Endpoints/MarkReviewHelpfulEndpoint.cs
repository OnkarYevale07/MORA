using MediatR;
using Mora.Application.Features.Reviews;

namespace Mora.API.Endpoints;

public static class MarkReviewHelpfulEndpoint
{
    public static RouteGroupBuilder MapMarkReviewHelpfulEndpoint(this RouteGroupBuilder group)
    {
        group.MapPost("/{id:long}/helpful", async (long id, ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(new MarkReviewHelpfulCommand(id), ct)))
        .WithSummary("Increment helpful vote count on a review")
        .AllowAnonymous();

        return group;
    }
}
