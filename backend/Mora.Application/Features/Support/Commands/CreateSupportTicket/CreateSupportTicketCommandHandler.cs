using MediatR;
using Mora.Application.Common.Interfaces;
using Mora.Domain.Entities;
using Mora.Domain.Enums;

namespace Mora.Application.Features.AdminAndStore;

public sealed class CreateSupportTicketCommandHandler(IApplicationDbContext db)
    : IRequestHandler<CreateSupportTicketCommand, SupportTicketResponse>
{
    public async Task<SupportTicketResponse> Handle(CreateSupportTicketCommand request, CancellationToken cancellationToken)
    {
        var ticket = new SupportTicket
        {
            Name = request.Name.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            OrderNumber = request.OrderNumber?.Trim(),
            Subject = request.Subject.Trim(),
            Message = request.Message.Trim(),
            Status = SupportTicketStatus.Open
        };

        db.SupportTickets.Add(ticket);
        await db.SaveChangesAsync(cancellationToken);
        return ticket.ToResponse();
    }
}
