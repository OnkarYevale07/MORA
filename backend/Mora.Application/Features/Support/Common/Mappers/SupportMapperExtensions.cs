using Mora.Application.Common.Models;
using Mora.Domain.Entities;

namespace Mora.Application.Features.AdminAndStore;

public static class SupportMapperExtensions
{
    public static SupportTicketResponse ToResponse(this SupportTicket t) => new(
        t.Id, t.Name, t.Email, t.OrderNumber, t.Subject, t.Message, t.Status.ToApiString(), t.CreatedAt);

    public static CreateSupportTicketCommand ToCreate(this CreateSupportTicketRequest req) =>
        new(req.Name, req.Email, req.OrderNumber, req.Subject, req.Message);

    public static UpdateSupportTicketStatusCommand ToUpdate(this UpdateTicketStatusRequest req, long id) =>
        new(id, req.Status);
}
