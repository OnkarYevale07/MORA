using MediatR;
using Mora.API.Extensions;
using Mora.Application.Features.Catalog;

namespace Mora.API.Endpoints;

public static class CreateCategoryEndpoint
{
    public static RouteGroupBuilder MapCreateCategoryEndpoint(this RouteGroupBuilder group)
    {
        group.MapPost("/", async (SaveCategoryRequest request, ISender sender, CancellationToken ct) =>
        {
            var created = await sender.Send(request.ToCreate(), ct);
            return Results.Created($"/api/v1/categories/{created.Slug}", created);
        })
        .WithSummary("Create a category")
        .RequireAuthorization(ServiceCollectionExtensions.PolicyCatalogStaff);

        return group;
    }
}
