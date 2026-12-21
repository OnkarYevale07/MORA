using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.Extensions.Options;
using Mora.Domain.Entities;
using Mora.Domain.Enums;
using Mora.Infrastructure.Options;
using Mora.Infrastructure.Security;

namespace Mora.Tests;

public sealed class SecurityTests
{
    [Fact]
    public void PasswordHasher_Should_Hash_And_Verify_Correctly()
    {
        var hasher = new PasswordHasher();
        var hash = hasher.Hash("Mora@2026!");

        Assert.NotEqual("Mora@2026!", hash);
        Assert.True(hasher.Verify("Mora@2026!", hash));
        Assert.False(hasher.Verify("WrongPassword", hash));
    }

    [Fact]
    public void JwtTokenService_Should_Include_Role_And_Subject_Claims()
    {
        var options = Options.Create(new JwtOptions
        {
            SecretKey = "MoraTestSuperSecretKey_AtLeast32CharactersLong!",
            Issuer = "MORA.API",
            Audience = "MORA.Web",
            AccessTokenExpirationMinutes = 30,
            RefreshTokenExpirationDays = 7
        });

        var service = new JwtTokenService(options);
        var user = new User
        {
            FullName = "Vikram Rao",
            Email = "catalog@mora.store",
            Role = UserRole.CatalogManager
        };

        var (token, expiresAtUtc) = service.GenerateAccessToken(user);
        Assert.True(expiresAtUtc > DateTime.UtcNow);

        var parsed = new JwtSecurityTokenHandler().ReadJwtToken(token);
        Assert.Equal(user.Id.ToString(), parsed.Subject);
        Assert.Equal("catalog_manager", parsed.Claims.First(c => c.Type == ClaimTypes.Role).Value);
    }
}
