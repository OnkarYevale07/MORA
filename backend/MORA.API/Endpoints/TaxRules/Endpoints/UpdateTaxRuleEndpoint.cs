using MediatR;
using Mora.API.Extensions;
using Mora.Application.Features.AdminAndStore;

namespace Mora.API.Endpoints;

public static class UpdateTaxRuleEndpoint
{
    public static RouteGroupBuilder MapUpdateTaxRuleEndpoint(this RouteGroupBuilder group)
    {
        group.MapPut("/{id:long}", async (long id, SaveTaxRuleRequest request, ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(request.ToUpdate(id), ct)))
        .WithSummary("Update a tax rule")
        .RequireAuthorization(ServiceCollectionExtensions.PolicyAdminOnly);

        return group;
    }
}
