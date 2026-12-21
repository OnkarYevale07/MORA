using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.Catalog;

public sealed record GetProductSuggestionsQuery(string Term, int Limit = 6) : IQuery<IReadOnlyList<ProductResponse>>;
