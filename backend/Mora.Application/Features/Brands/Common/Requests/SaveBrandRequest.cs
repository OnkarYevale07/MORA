namespace Mora.Application.Features.Catalog;

public sealed record SaveBrandRequest(
    string Name,
    string Slug,
    string Description,
    string Country,
    bool Active);
