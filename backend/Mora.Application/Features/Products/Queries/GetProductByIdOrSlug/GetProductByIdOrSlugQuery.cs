using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.Catalog;

public sealed record GetProductByIdOrSlugQuery(string IdOrSlug) : IQuery<ProductResponse>;
