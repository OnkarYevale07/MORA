using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.Catalog;

public sealed record SaveProductCommand(
    long? Id,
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
    List<SaveProductVariantRequest> Variants) : ICommand<ProductResponse>;
