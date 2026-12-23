using Mora.API.Endpoints;
using Mora.API.Extensions;
using Mora.API.Middleware;
using Mora.Application;
using Mora.Application.Common.Interfaces;
using Mora.Infrastructure;
using Mora.Infrastructure.Persistence;
using Mora.Infrastructure.Persistence.Seed;
using Scalar.AspNetCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration)
    .ReadFrom.Services(services)
    .Enrich.FromLogContext()
    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] [{CorrelationId}] {Message:lj}{NewLine}{Exception}")
    .WriteTo.File(
        path: "logs/mora-.log",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 14,
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] [{CorrelationId}] [User:{UserId}] {Message:lj}{NewLine}{Exception}"));

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddApiServices(builder.Configuration);

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseExceptionHandler();
app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseHttpsRedirection();
app.UseCors(ServiceCollectionExtensions.FrontendCorsPolicy);
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<CorrelationIdMiddleware>();
app.UseSerilogRequestLogging(options =>
{
    options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
    {
        diagnosticContext.Set("CorrelationId", httpContext.TraceIdentifier);
        diagnosticContext.Set("ClientIp", httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown");
        diagnosticContext.Set("UserAgent", httpContext.Request.Headers.UserAgent.ToString());
    };
});

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.WithTitle("MORA E-Commerce API");
    });
    app.MapGet("/", () => Results.Redirect("/scalar")).ExcludeFromDescription();
}

app.MapHealthEndpoints();
app.MapAuthEndpoints();
app.MapAddressEndpoints();
app.MapProductEndpoints();
app.MapCategoryEndpoints();
app.MapBrandEndpoints();
app.MapReviewEndpoints();
app.MapCartEndpoints();
app.MapWishlistEndpoints();
app.MapOrderEndpoints();
app.MapReturnEndpoints();
app.MapCustomerEndpoints();
app.MapRoleEndpoints();
app.MapCouponEndpoints();
app.MapPromotionEndpoints();
app.MapShippingZoneEndpoints();
app.MapTaxRuleEndpoints();
app.MapHomepageEndpoints();
app.MapSupportEndpoints();
app.MapAnalyticsEndpoints();
app.MapAiEndpoints();

if (!builder.Configuration.GetValue<bool>("SkipDbInit"))
{
    using var scope = app.Services.CreateScope();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        await db.Database.EnsureCreatedAsync();
        await DatabaseSchemaUpgrade.EnsureUpToDateAsync(db);
        await DatabaseSeeder.SeedAsync(db, hasher, logger);
    }
    catch (Exception ex)
    {
        logger.LogWarning(ex, "Database initialization/seeding skipped or failed at startup.");
    }
}

app.Run();

public partial class Program;
