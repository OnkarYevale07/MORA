using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.Auth;

public sealed record ChangePasswordCommand(string CurrentPassword, string NewPassword) : ICommand;
