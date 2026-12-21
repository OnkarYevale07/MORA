using Mora.Domain.Entities;

namespace Mora.Application.Features.Catalog;

public static class CategoryMapperExtensions
{
    public static CategoryResponse ToResponse(this Category c, int productCount = 0) => new(
        c.Id, c.Name, c.Slug, c.Icon, c.Description, c.ImageUrl, c.ParentId, productCount, c.Featured);

    public static SaveCategoryCommand ToCreate(this SaveCategoryRequest req) => new(
        null, req.Name, req.Slug, req.Icon, req.Description, req.ImageUrl, req.ParentId, req.Featured);

    public static SaveCategoryCommand ToUpdate(this SaveCategoryRequest req, long id) => new(
        id, req.Name, req.Slug, req.Icon, req.Description, req.ImageUrl, req.ParentId, req.Featured);
}
