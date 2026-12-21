namespace Mora.Application.Features.AdminAndStore;

public sealed record SavePromotionRequest(
    string Name,
    string Description,
    string DiscountType,
    decimal Value,
    string? TargetCategory,
    decimal? MinSpend,
    DateTime StartsAt,
    DateTime EndsAt,
    bool Active);
