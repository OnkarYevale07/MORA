namespace Mora.Application.Features.Catalog;

public sealed record BrandResponse(
    long Id,
    string Name,
    string Slug,
    string Description,
    string Country,
    bool Active);
