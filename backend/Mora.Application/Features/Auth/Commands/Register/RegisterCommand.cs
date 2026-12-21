using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.Auth;

public sealed record RegisterCommand(
    string FullName,
    string Email,
    string Phone,
    string Password) : ICommand<AuthResult>;
