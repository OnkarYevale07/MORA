using MediatR;
using Mora.Application.Features.Catalog;

namespace Mora.API.Endpoints;

public static class GetProductByIdOrSlugEndpoint
{
    public static RouteGroupBuilder MapGetProductByIdOrSlugEndpoint(this RouteGroupBuilder group)
    {
        group.MapGet("/{idOrSlug}", async (string idOrSlug, ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(new GetProductByIdOrSlugQuery(idOrSlug), ct)))
        .WithSummary("Get product details by ID or slug")
        .AllowAnonymous();

        return group;
    }
}
