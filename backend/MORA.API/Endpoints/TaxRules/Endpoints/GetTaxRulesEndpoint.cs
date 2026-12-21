using MediatR;
using Mora.API.Extensions;
using Mora.Application.Features.AdminAndStore;

namespace Mora.API.Endpoints;

public static class GetTaxRulesEndpoint
{
    public static RouteGroupBuilder MapGetTaxRulesEndpoint(this RouteGroupBuilder group)
    {
        group.MapGet("/", async (ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(new GetTaxRulesQuery(), ct)))
        .WithSummary("List tax rules")
        .RequireAuthorization(ServiceCollectionExtensions.PolicyCatalogStaff);

        return group;
    }
}
