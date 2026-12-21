using MediatR;
using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.Interfaces;

namespace Mora.Application.Features.AdminAndStore;

public sealed class GetSupportTicketsQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetSupportTicketsQuery, IReadOnlyList<SupportTicketResponse>>
{
    public async Task<IReadOnlyList<SupportTicketResponse>> Handle(GetSupportTicketsQuery request, CancellationToken cancellationToken)
    {
        var items = await db.SupportTickets.AsNoTracking().OrderByDescending(t => t.CreatedAt).ToListAsync(cancellationToken);
        return items.Select(t => t.ToResponse()).ToList();
    }
}
