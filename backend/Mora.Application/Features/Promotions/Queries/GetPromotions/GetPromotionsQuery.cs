using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.AdminAndStore;

public sealed record GetPromotionsQuery(bool ActiveOnly = false) : IQuery<IReadOnlyList<PromotionResponse>>;
