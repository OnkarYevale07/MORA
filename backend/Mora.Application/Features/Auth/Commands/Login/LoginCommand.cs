using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.Auth;

public sealed record LoginCommand(string Email, string Password) : ICommand<AuthResult>;
