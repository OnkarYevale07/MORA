using MediatR;
using Mora.API.Extensions;
using Mora.Application.Features.Catalog;

namespace Mora.API.Endpoints;

public static class CreateBrandEndpoint
{
    public static RouteGroupBuilder MapCreateBrandEndpoint(this RouteGroupBuilder group)
    {
        group.MapPost("/", async (SaveBrandRequest request, ISender sender, CancellationToken ct) =>
        {
            var created = await sender.Send(request.ToCreate(), ct);
            return Results.Created($"/api/v1/brands/{created.Id}", created);
        })
        .WithSummary("Create a brand")
        .RequireAuthorization(ServiceCollectionExtensions.PolicyCatalogStaff);

        return group;
    }
}
