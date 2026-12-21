using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.Auth;

public sealed record LogoutCommand(string? RefreshToken) : ICommand;
