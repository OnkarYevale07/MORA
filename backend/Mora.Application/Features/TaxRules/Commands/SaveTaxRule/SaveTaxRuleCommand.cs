using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.AdminAndStore;

public sealed record SaveTaxRuleCommand(
    long? Id,
    string Name,
    string Category,
    string HsnCode,
    decimal RatePercent,
    bool Inclusive,
    bool Active) : ICommand<TaxRuleResponse>;
