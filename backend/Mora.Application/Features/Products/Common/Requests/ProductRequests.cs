namespace Mora.Application.Features.Catalog;

public sealed record SaveProductVariantRequest(
    long? Id,
    string Sku,
    string Name,
    string? ColorName,
    string? ColorHex,
    string? Size,
    string? Capacity,
    decimal Price,
    decimal? OriginalPrice,
    string? ImageUrl,
    List<string>? Images,
    int Stock,
    int LowStockThreshold = 5,
    bool Active = true);

public sealed record SaveProductRequest(
    string Slug,
    string Name,
    long BrandId,
    long CategoryId,
    string ShortDescription,
    string Description,
    decimal Price,
    decimal? OriginalPrice,
    int? DiscountPercent,
    List<string> Images,
    string Sku,
    string Status,
    bool Featured,
    bool IsBestSeller,
    bool IsNewArrival,
    List<string> Tags,
    List<ProductSpecificationItem> Specifications,
    string? CareInstructions,
    string? Warranty,
    string DeliveryEstimate,
    int ReturnWindowDays,
    decimal TaxRatePercent,
    string? SeoTitle,
    string? SeoDescription,
    List<SaveProductVariantRequest> Variants);

public sealed record AdjustVariantStockRequest(int Change, string Reason, string Notes);
