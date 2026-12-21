using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Mora.Application.Common.Exceptions;
using Mora.Application.Common.Extensions;
using Mora.Application.Common.Interfaces;
using Mora.Application.Common.Models;
using Mora.Domain.Entities;
using Mora.Domain.Enums;

namespace Mora.Application.Features.Catalog;

public sealed class SaveProductCommandHandler(
    IApplicationDbContext db,
    ILogger<SaveProductCommandHandler> logger) : IRequestHandler<SaveProductCommand, ProductResponse>
{
    public async Task<ProductResponse> Handle(SaveProductCommand request, CancellationToken cancellationToken)
    {
        if (!await db.Brands.AnyAsync(b => b.Id == request.BrandId, cancellationToken))
            throw new NotFoundException(nameof(Brand), request.BrandId);
        if (!await db.Categories.AnyAsync(c => c.Id == request.CategoryId, cancellationToken))
            throw new NotFoundException(nameof(Category), request.CategoryId);

        if (!EnumContractMapper.TryParseSnakeEnum<ProductStatus>(request.Status, out var status))
            status = ProductStatus.Active;

        Product product;
        if (request.Id.HasValue)
        {
            product = await db.Products.Include(p => p.Variants).GetByIdAsync(request.Id.Value, cancellationToken);
        }
        else
        {
            product = new Product();
            db.Products.Add(product);
        }

        product.Slug = request.Slug.Trim().ToLowerInvariant();
        product.Name = request.Name.Trim();
        product.BrandId = request.BrandId;
        product.CategoryId = request.CategoryId;
        product.ShortDescription = request.ShortDescription.Trim();
        product.Description = request.Description.Trim();
        product.Price = request.Price;
        product.OriginalPrice = request.OriginalPrice;
        product.DiscountPercent = request.DiscountPercent;
        product.Images = request.Images ?? [];
        product.Sku = request.Sku.Trim();
        product.Status = status;
        product.Featured = request.Featured;
        product.IsBestSeller = request.IsBestSeller;
        product.IsNewArrival = request.IsNewArrival;
        product.Tags = request.Tags ?? [];
        product.Specifications = request.Specifications.Select(s => new ProductSpecification(s.Label, s.Value)).ToList();
        product.CareInstructions = request.CareInstructions;
        product.Warranty = request.Warranty;
        product.DeliveryEstimate = request.DeliveryEstimate;
        product.ReturnWindowDays = request.ReturnWindowDays;
        product.TaxRatePercent = request.TaxRatePercent;
        product.SeoTitle = request.SeoTitle;
        product.SeoDescription = request.SeoDescription;

        var incomingIds = request.Variants.Where(v => v.Id.HasValue).Select(v => v.Id!.Value).ToHashSet();
        foreach (var rem in product.Variants.Where(v => !incomingIds.Contains(v.Id)).ToList())
            product.Variants.Remove(rem);

        foreach (var vIn in request.Variants)
        {
            var variant = vIn.Id.HasValue ? product.Variants.FirstOrDefault(v => v.Id == vIn.Id.Value) : null;
            if (variant is null)
            {
                variant = new ProductVariant { ProductId = product.Id };
                product.Variants.Add(variant);
            }

            variant.Sku = vIn.Sku.Trim();
            variant.Name = vIn.Name.Trim();
            variant.ColorName = vIn.ColorName;
            variant.ColorHex = vIn.ColorHex;
            variant.Size = vIn.Size;
            variant.Capacity = vIn.Capacity;
            variant.Price = vIn.Price;
            variant.OriginalPrice = vIn.OriginalPrice;
            variant.ImageUrl = vIn.ImageUrl;
            variant.Images = vIn.Images ?? [];
            variant.Stock = vIn.Stock;
            variant.LowStockThreshold = vIn.LowStockThreshold;
            variant.Active = vIn.Active;
        }

        product.RecalculateStock();
        await db.SaveChangesAsync(cancellationToken);

        var loaded = await db.Products
            .AsNoTracking()
            .Include(p => p.Brand)
            .Include(p => p.Category)
            .Include(p => p.Variants)
            .GetByIdAsync(product.Id, cancellationToken);

        logger.LogInformation("Saved product {ProductId} ({Sku})", product.Id, product.Sku);
        return loaded.ToResponse();
    }
}
