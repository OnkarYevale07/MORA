using MediatR;
using Mora.Application.Features.Catalog;

namespace Mora.API.Endpoints;

public static class GetCategoriesEndpoint
{
    public static RouteGroupBuilder MapGetCategoriesEndpoint(this RouteGroupBuilder group)
    {
        group.MapGet("/", async (ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(new GetCategoriesQuery(), ct)))
        .WithSummary("List all categories with active product counts")
        .AllowAnonymous();

        return group;
    }
}
