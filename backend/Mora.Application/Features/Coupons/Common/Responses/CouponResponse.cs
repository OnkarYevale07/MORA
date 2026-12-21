namespace Mora.Application.Features.AdminAndStore;

public sealed record CouponResponse(
    long Id,
    string Code,
    string Description,
    string DiscountType,
    decimal Value,
    decimal MinOrderAmount,
    decimal? MaxDiscountAmount,
    DateTime ValidFrom,
    DateTime ValidUntil,
    int UsageLimit,
    int UsedCount,
    bool Active);
