using Mora.Application.Common.Models;
using Mora.Domain.Entities;

namespace Mora.Application.Features.Catalog;

public static class ProductMapperExtensions
{
    public static ProductVariantResponse ToResponse(this ProductVariant v) => new(
        v.Id, v.Sku, v.Name, v.ColorName, v.ColorHex, v.Size, v.Capacity,
        v.Price, v.OriginalPrice, v.ImageUrl, v.Images, v.Stock, v.LowStockThreshold, v.Active);

    public static ProductResponse ToResponse(this Product p) => new(
        p.Id, p.Slug, p.Name, p.BrandId, p.Brand?.Name ?? string.Empty,
        p.CategoryId, p.Category?.Name ?? string.Empty, p.Category?.Slug ?? string.Empty,
        p.ShortDescription, p.Description, p.Price, p.OriginalPrice, p.DiscountPercent,
        p.Rating, p.ReviewCount, p.Images,
        p.Variants.Select(v => v.ToResponse()).ToList(),
        p.Sku, p.Stock, p.Status.ToApiString(), p.Featured, p.IsBestSeller, p.IsNewArrival,
        p.Tags, p.Specifications.Select(s => new ProductSpecificationItem(s.Label, s.Value)).ToList(),
        p.CareInstructions, p.Warranty, p.DeliveryEstimate, p.ReturnWindowDays, p.TaxRatePercent,
        p.SeoTitle, p.SeoDescription, p.CreatedAt);

    public static InventoryAdjustmentResponse ToResponse(this InventoryAdjustment a) => new(
        a.Id, a.ProductId, a.ProductName, a.VariantId, a.Sku, a.VariantLabel,
        a.PreviousStock, a.Change, a.NewStock, a.Reason.ToApiString(), a.Notes, a.PerformedBy, a.CreatedAt);

    public static SaveProductCommand ToCreate(this SaveProductRequest req) => new(
        null, req.Slug, req.Name, req.BrandId, req.CategoryId, req.ShortDescription, req.Description,
        req.Price, req.OriginalPrice, req.DiscountPercent, req.Images, req.Sku, req.Status,
        req.Featured, req.IsBestSeller, req.IsNewArrival, req.Tags, req.Specifications,
        req.CareInstructions, req.Warranty, req.DeliveryEstimate, req.ReturnWindowDays,
        req.TaxRatePercent, req.SeoTitle, req.SeoDescription, req.Variants);

    public static SaveProductCommand ToUpdate(this SaveProductRequest req, long id) => new(
        id, req.Slug, req.Name, req.BrandId, req.CategoryId, req.ShortDescription, req.Description,
        req.Price, req.OriginalPrice, req.DiscountPercent, req.Images, req.Sku, req.Status,
        req.Featured, req.IsBestSeller, req.IsNewArrival, req.Tags, req.Specifications,
        req.CareInstructions, req.Warranty, req.DeliveryEstimate, req.ReturnWindowDays,
        req.TaxRatePercent, req.SeoTitle, req.SeoDescription, req.Variants);

    public static AdjustVariantStockCommand ToCommand(this AdjustVariantStockRequest req, long productId, long variantId) =>
        new(productId, variantId, req.Change, req.Reason, req.Notes);
}
