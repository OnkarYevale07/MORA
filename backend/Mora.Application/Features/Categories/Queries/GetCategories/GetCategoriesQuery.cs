using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.Catalog;

public sealed record GetCategoriesQuery : IQuery<IReadOnlyList<CategoryResponse>>;
