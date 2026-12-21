using MediatR;
using Mora.Application.Features.Catalog;

namespace Mora.API.Endpoints;

public static class GetProductSuggestionsEndpoint
{
    public static RouteGroupBuilder MapGetProductSuggestionsEndpoint(this RouteGroupBuilder group)
    {
        group.MapGet("/suggestions", async (string term, int limit = 6, ISender sender = null!, CancellationToken ct = default) =>
            Results.Ok(await sender.Send(new GetProductSuggestionsQuery(term, limit), ct)))
        .WithSummary("Get search autocomplete suggestions")
        .AllowAnonymous();

        return group;
    }
}
