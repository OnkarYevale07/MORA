namespace Mora.Application.Features.AdminAndStore;

public sealed record TaxRuleResponse(
    long Id,
    string Name,
    string Category,
    string HsnCode,
    decimal RatePercent,
    bool Inclusive,
    bool Active);
