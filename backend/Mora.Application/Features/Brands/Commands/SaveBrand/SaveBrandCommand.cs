using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.Catalog;

public sealed record SaveBrandCommand(
    long? Id,
    string Name,
    string Slug,
    string Description,
    string Country,
    bool Active) : ICommand<BrandResponse>;
