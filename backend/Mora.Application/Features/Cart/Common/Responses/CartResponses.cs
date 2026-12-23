namespace Mora.Application.Features.CartAndWishlist;

public sealed record CartItemResponse(
    long Id,
    long ProductId,
    long VariantId,
    string Sku,
    string Name,
    string BrandName,
    string VariantLabel,
    string ImageUrl,
    decimal UnitPrice,
    decimal? OriginalPrice,
    int Quantity,
    int MaxStock,
    decimal TaxRatePercent);

public sealed record CartSummaryResponse(
    int ItemCount,
    decimal Subtotal,
    decimal ProductSavings,
    decimal CouponDiscount,
    decimal ShippingFee,
    decimal TaxAmount,
    decimal Total,
    decimal FreeShippingThreshold,
    decimal AmountToFreeShipping);

public sealed record CartResponse(
    IReadOnlyList<CartItemResponse> Items,
    CartSummaryResponse Summary);

public sealed record CouponValidationResponse(
    bool Valid,
    string Message,
    string? Code,
    decimal DiscountAmount,
    string? DiscountType = null,
    decimal Value = 0,
    decimal MinOrderAmount = 0,
    decimal? MaxDiscountAmount = null);
