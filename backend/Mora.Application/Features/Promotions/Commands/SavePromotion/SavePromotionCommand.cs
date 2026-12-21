using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.AdminAndStore;

public sealed record SavePromotionCommand(
    long? Id,
    string Name,
    string Description,
    string DiscountType,
    decimal Value,
    string? TargetCategory,
    decimal? MinSpend,
    DateTime StartsAt,
    DateTime EndsAt,
    bool Active) : ICommand<PromotionResponse>;
