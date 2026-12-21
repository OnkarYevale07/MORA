namespace Mora.Application.Features.AdminAndStore;

public sealed record SaveCouponRequest(
    string Code,
    string Description,
    string DiscountType,
    decimal Value,
    decimal MinOrderAmount,
    decimal? MaxDiscountAmount,
    DateTime ValidFrom,
    DateTime ValidUntil,
    int UsageLimit,
    bool Active);
