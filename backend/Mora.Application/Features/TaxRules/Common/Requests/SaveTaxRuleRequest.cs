namespace Mora.Application.Features.AdminAndStore;

public sealed record SaveTaxRuleRequest(
    string Name,
    string Category,
    string HsnCode,
    decimal RatePercent,
    bool Inclusive,
    bool Active);
