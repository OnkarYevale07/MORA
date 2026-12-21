namespace Mora.Application.Features.Catalog;

public sealed record CategoryResponse(
    long Id,
    string Name,
    string Slug,
    string Icon,
    string Description,
    string ImageUrl,
    long? ParentId,
    int ProductCount,
    bool Featured);
