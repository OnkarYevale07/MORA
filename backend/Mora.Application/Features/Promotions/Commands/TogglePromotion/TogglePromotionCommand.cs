using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.AdminAndStore;

public sealed record TogglePromotionCommand(long Id) : ICommand<PromotionResponse>;
