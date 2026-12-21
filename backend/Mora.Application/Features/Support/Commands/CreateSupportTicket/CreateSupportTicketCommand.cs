using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.AdminAndStore;

public sealed record CreateSupportTicketCommand(
    string Name,
    string Email,
    string? OrderNumber,
    string Subject,
    string Message) : ICommand<SupportTicketResponse>;
