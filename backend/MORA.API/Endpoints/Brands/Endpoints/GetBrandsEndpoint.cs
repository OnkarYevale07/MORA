using MediatR;
using Mora.Application.Features.Catalog;

namespace Mora.API.Endpoints;

public static class GetBrandsEndpoint
{
    public static RouteGroupBuilder MapGetBrandsEndpoint(this RouteGroupBuilder group)
    {
        group.MapGet("/", async (ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(new GetBrandsQuery(), ct)))
        .WithSummary("List all brands")
        .AllowAnonymous();

        return group;
    }
}
