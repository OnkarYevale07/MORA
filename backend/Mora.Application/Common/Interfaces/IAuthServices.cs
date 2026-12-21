using Mora.Domain.Entities;

namespace Mora.Application.Common.Interfaces;

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string passwordHash);
}

public interface IJwtTokenService
{
    (string AccessToken, DateTime ExpiresAtUtc) GenerateAccessToken(User user);
    RefreshToken GenerateRefreshToken(long userId, string? clientIp);
}
