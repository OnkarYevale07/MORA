namespace Mora.Application.Features.Catalog;

public sealed record SaveCategoryRequest(
    string Name,
    string Slug,
    string Icon,
    string Description,
    string ImageUrl,
    long? ParentId,
    bool Featured);
