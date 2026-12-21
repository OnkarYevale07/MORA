using MediatR;
using Mora.Application.Common.Extensions;
using Mora.Application.Common.Interfaces;
using Mora.Domain.Entities;

namespace Mora.Application.Features.Catalog;

public sealed class SaveBrandCommandHandler(IApplicationDbContext db) : IRequestHandler<SaveBrandCommand, BrandResponse>
{
    public async Task<BrandResponse> Handle(SaveBrandCommand request, CancellationToken cancellationToken)
    {
        Brand brand;
        if (request.Id.HasValue)
        {
            brand = await db.Brands.GetByIdAsync(request.Id.Value, cancellationToken);
        }
        else
        {
            brand = new Brand();
            db.Brands.Add(brand);
        }

        brand.Name = request.Name.Trim();
        brand.Slug = request.Slug.Trim().ToLowerInvariant();
        brand.Description = request.Description;
        brand.Country = request.Country;
        brand.Active = request.Active;

        await db.SaveChangesAsync(cancellationToken);
        return brand.ToResponse();
    }
}
