using Mora.Domain.Entities;

namespace Mora.Application.Features.Catalog;

public static class BrandMapperExtensions
{
    public static BrandResponse ToResponse(this Brand b) => new(
        b.Id, b.Name, b.Slug, b.Description, b.Country, b.Active);

    public static SaveBrandCommand ToCreate(this SaveBrandRequest req) => new(
        null, req.Name, req.Slug, req.Description, req.Country, req.Active);

    public static SaveBrandCommand ToUpdate(this SaveBrandRequest req, long id) => new(
        id, req.Name, req.Slug, req.Description, req.Country, req.Active);
}
