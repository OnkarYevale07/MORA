using MediatR;
using Mora.Application.Features.Catalog;

namespace Mora.API.Endpoints;

public static class GetCategoryBySlugEndpoint
{
    public static RouteGroupBuilder MapGetCategoryBySlugEndpoint(this RouteGroupBuilder group)
    {
        group.MapGet("/{slug}", async (string slug, ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(new GetCategoryBySlugQuery(slug), ct)))
        .WithSummary("Get category by slug")
        .AllowAnonymous();

        return group;
    }
}
