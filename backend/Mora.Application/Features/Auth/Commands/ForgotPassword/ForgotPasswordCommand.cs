using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.Auth;

public sealed record ForgotPasswordCommand(string Email) : ICommand<string>;
