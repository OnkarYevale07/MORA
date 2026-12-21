using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.Auth;

public sealed record RefreshTokenCommand(string RefreshToken) : ICommand<AuthResult>;
