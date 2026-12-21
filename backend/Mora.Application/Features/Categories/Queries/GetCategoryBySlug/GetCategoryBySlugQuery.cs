using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.Catalog;

public sealed record GetCategoryBySlugQuery(string Slug) : IQuery<CategoryResponse>;
