using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.AdminAndStore;

public sealed record UpdateSupportTicketStatusCommand(long Id, string Status) : ICommand<SupportTicketResponse>;
