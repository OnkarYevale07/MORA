using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.AdminAndStore;

public sealed record GetSupportTicketsQuery : IQuery<IReadOnlyList<SupportTicketResponse>>;
