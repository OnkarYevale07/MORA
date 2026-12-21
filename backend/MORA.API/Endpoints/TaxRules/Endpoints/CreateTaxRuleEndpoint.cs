using MediatR;
using Mora.API.Extensions;
using Mora.Application.Features.AdminAndStore;

namespace Mora.API.Endpoints;

public static class CreateTaxRuleEndpoint
{
    public static RouteGroupBuilder MapCreateTaxRuleEndpoint(this RouteGroupBuilder group)
    {
        group.MapPost("/", async (SaveTaxRuleRequest request, ISender sender, CancellationToken ct) =>
        {
            var created = await sender.Send(request.ToCreate(), ct);
            return Results.Created($"/api/v1/tax-rules/{created.Id}", created);
        })
        .WithSummary("Create a tax rule")
        .RequireAuthorization(ServiceCollectionExtensions.PolicyAdminOnly);

        return group;
    }
}
