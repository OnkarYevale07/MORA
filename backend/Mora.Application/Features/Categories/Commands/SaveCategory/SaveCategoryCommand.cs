using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.Catalog;

public sealed record SaveCategoryCommand(
    long? Id,
    string Name,
    string Slug,
    string Icon,
    string Description,
    string ImageUrl,
    long? ParentId,
    bool Featured) : ICommand<CategoryResponse>;
