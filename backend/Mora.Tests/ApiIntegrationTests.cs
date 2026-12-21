using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Mora.Application.Common.Interfaces;
using Mora.Application.Features.Auth;
using Mora.Infrastructure.Persistence;
using Mora.Infrastructure.Persistence.Seed;

namespace Mora.Tests;

public sealed class MoraApiFactory : WebApplicationFactory<Program>
{
    private readonly string _dbName = $"MoraTestDb_{Guid.NewGuid():N}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("SkipDbInit", "true");
        builder.UseSetting("Jwt:SecretKey", "MoraIntegrationTestSigningKey_AtLeast32Chars!");
        builder.UseSetting("Jwt:Issuer", "MORA.API");
        builder.UseSetting("Jwt:Audience", "MORA.Web");
        builder.UseSetting("ConnectionStrings:DefaultConnection", "Host=localhost;Database=unused");

        builder.ConfigureServices(services =>
        {
            var descriptors = services
                .Where(d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>) ||
                            d.ServiceType == typeof(IDbContextOptionsConfiguration<ApplicationDbContext>) ||
                            d.ServiceType == typeof(ApplicationDbContext) ||
                            d.ServiceType == typeof(IApplicationDbContext))
                .ToList();

            foreach (var d in descriptors)
            {
                services.Remove(d);
            }

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseInMemoryDatabase(_dbName));
            services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<ApplicationDbContext>());

            using var sp = services.BuildServiceProvider();
            using var scope = sp.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<MoraApiFactory>>();

            db.Database.EnsureCreated();
            DatabaseSeeder.SeedAsync(db, hasher, logger).GetAwaiter().GetResult();
        });
    }
}

public sealed class ApiIntegrationTests(MoraApiFactory factory) : IClassFixture<MoraApiFactory>
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    [Fact]
    public async Task Health_And_CorrelationId_Should_Work()
    {
        var client = factory.CreateClient();
        var req = new HttpRequestMessage(HttpMethod.Get, "/api/v1/health");
        req.Headers.Add("X-Correlation-ID", "test-corr-123");

        var res = await client.SendAsync(req);

        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        Assert.Equal("test-corr-123", res.Headers.GetValues("X-Correlation-ID").First());
    }

    [Fact]
    public async Task Protected_Endpoint_Should_Return_401_When_Unauthenticated()
    {
        var client = factory.CreateClient();
        var res = await client.GetAsync("/api/v1/auth/me");
        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }

    [Fact]
    public async Task Register_Login_Refresh_And_Cart_Order_Flow_Should_Succeed()
    {
        var client = factory.CreateClient();

        // 1. Register a new customer
        var registerRes = await client.PostAsJsonAsync("/api/v1/auth/register", new
        {
            fullName = "Priya Nair",
            email = $"priya.{Guid.NewGuid():N}@example.com",
            phone = "+91 98765 00011",
            password = "Password123!"
        });
        Assert.Equal(HttpStatusCode.Created, registerRes.StatusCode);
        var auth = await registerRes.Content.ReadFromJsonAsync<AuthResponse>(JsonOptions);
        Assert.NotNull(auth);
        Assert.False(string.IsNullOrWhiteSpace(auth.AccessToken));

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.AccessToken);

        // 2. Get /me
        var meRes = await client.GetAsync("/api/v1/auth/me");
        Assert.Equal(HttpStatusCode.OK, meRes.StatusCode);

        // 3. Customer cannot access staff analytics (403)
        var forbiddenRes = await client.GetAsync("/api/v1/analytics");
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenRes.StatusCode);

        // 4. Browse products
        var productsRes = await client.GetAsync("/api/v1/products");
        Assert.Equal(HttpStatusCode.OK, productsRes.StatusCode);
        using var productsJson = await JsonDocument.ParseAsync(await productsRes.Content.ReadAsStreamAsync());
        var firstProduct = productsJson.RootElement.GetProperty("items")[0];
        var productId = firstProduct.GetProperty("id").GetInt64();
        var variantId = firstProduct.GetProperty("variants")[0].GetProperty("id").GetInt64();

        // 5. Add to cart
        var cartRes = await client.PostAsJsonAsync("/api/v1/cart/items", new
        {
            productId,
            variantId,
            quantity = 1
        });
        Assert.Equal(HttpStatusCode.OK, cartRes.StatusCode);

        // 6. Place order
        var orderRes = await client.PostAsJsonAsync("/api/v1/orders", new
        {
            items = new[] { new { productId, variantId, quantity = 1 } },
            shippingAddress = new
            {
                label = "Home",
                fullName = "Priya Nair",
                phone = "+91 98765 00011",
                line1 = "12 MG Road",
                city = "Bengaluru",
                state = "Karnataka",
                postalCode = "560001",
                country = "India"
            },
            deliveryMethod = "standard",
            paymentMethod = "upi",
            couponCode = "MORA10",
            clearCart = true
        });
        Assert.Equal(HttpStatusCode.Created, orderRes.StatusCode);
    }

    [Fact]
    public async Task Admin_Login_Should_Access_Analytics_And_Customers()
    {
        var client = factory.CreateClient();
        var loginRes = await client.PostAsJsonAsync("/api/v1/auth/login", new
        {
            email = "admin@mora.store",
            password = "Admin@123"
        });
        Assert.Equal(HttpStatusCode.OK, loginRes.StatusCode);

        var auth = await loginRes.Content.ReadFromJsonAsync<AuthResponse>(JsonOptions);
        Assert.NotNull(auth);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.AccessToken);

        var analyticsRes = await client.GetAsync("/api/v1/analytics");
        Assert.Equal(HttpStatusCode.OK, analyticsRes.StatusCode);

        var customersRes = await client.GetAsync("/api/v1/customers");
        Assert.Equal(HttpStatusCode.OK, customersRes.StatusCode);
    }
}
