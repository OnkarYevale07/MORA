using MediatR;
using Mora.Application.Common.Extensions;
using Mora.Application.Common.Interfaces;
using Mora.Domain.Entities;

namespace Mora.Application.Features.Catalog;

public sealed class SaveCategoryCommandHandler(IApplicationDbContext db)
    : IRequestHandler<SaveCategoryCommand, CategoryResponse>
{
    public async Task<CategoryResponse> Handle(SaveCategoryCommand request, CancellationToken cancellationToken)
    {
        Category category;
        if (request.Id.HasValue)
        {
            category = await db.Categories.GetByIdAsync(request.Id.Value, cancellationToken);
        }
        else
        {
            category = new Category();
            db.Categories.Add(category);
        }

        category.Name = request.Name.Trim();
        category.Slug = request.Slug.Trim().ToLowerInvariant();
        category.Icon = request.Icon;
        category.Description = request.Description;
        category.ImageUrl = request.ImageUrl;
        category.ParentId = request.ParentId;
        category.Featured = request.Featured;

        await db.SaveChangesAsync(cancellationToken);
        return category.ToResponse();
    }
}
