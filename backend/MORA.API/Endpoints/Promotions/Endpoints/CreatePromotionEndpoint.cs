using MediatR;
using Mora.API.Extensions;
using Mora.Application.Features.AdminAndStore;

namespace Mora.API.Endpoints;

public static class CreatePromotionEndpoint
{
    public static RouteGroupBuilder MapCreatePromotionEndpoint(this RouteGroupBuilder group)
    {
        group.MapPost("/", async (SavePromotionRequest request, ISender sender, CancellationToken ct) =>
        {
            var created = await sender.Send(request.ToCreate(), ct);
            return Results.Created($"/api/v1/promotions/{created.Id}", created);
        })
        .WithSummary("Create a promotion")
        .RequireAuthorization(ServiceCollectionExtensions.PolicyCatalogStaff);

        return group;
    }
}
