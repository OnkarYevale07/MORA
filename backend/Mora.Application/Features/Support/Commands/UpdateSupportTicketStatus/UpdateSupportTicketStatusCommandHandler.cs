using MediatR;
using Mora.Application.Common.Extensions;
using Mora.Application.Common.Interfaces;
using Mora.Application.Common.Models;
using Mora.Domain.Enums;
using Mora.Domain.Exceptions;

namespace Mora.Application.Features.AdminAndStore;

public sealed class UpdateSupportTicketStatusCommandHandler(IApplicationDbContext db)
    : IRequestHandler<UpdateSupportTicketStatusCommand, SupportTicketResponse>
{
    public async Task<SupportTicketResponse> Handle(UpdateSupportTicketStatusCommand request, CancellationToken cancellationToken)
    {
        if (!EnumContractMapper.TryParseSnakeEnum<SupportTicketStatus>(request.Status, out var status))
            throw new BusinessRuleException($"Invalid ticket status '{request.Status}'.");

        var ticket = await db.SupportTickets.GetByIdAsync(request.Id, cancellationToken);
        ticket.Status = status;
        await db.SaveChangesAsync(cancellationToken);
        return ticket.ToResponse();
    }
}
