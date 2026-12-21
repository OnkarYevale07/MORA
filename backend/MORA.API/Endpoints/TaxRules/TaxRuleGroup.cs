namespace Mora.API.Endpoints;

public static class TaxRuleEndpoints
{
    public static IEndpointRouteBuilder MapTaxRuleEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGroup("/api/v1/tax-rules")
            .WithTags("Tax")
            .MapGetTaxRulesEndpoint()
            .MapCreateTaxRuleEndpoint()
            .MapUpdateTaxRuleEndpoint();

        return app;
    }
}
