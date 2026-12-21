using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.AdminAndStore;

public sealed record SaveCouponCommand(
    long? Id,
    string Code,
    string Description,
    string DiscountType,
    decimal Value,
    decimal MinOrderAmount,
    decimal? MaxDiscountAmount,
    DateTime ValidFrom,
    DateTime ValidUntil,
    int UsageLimit,
    bool Active) : ICommand<CouponResponse>;
