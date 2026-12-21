namespace Mora.Application.Features.AdminAndStore;

public sealed record CreateSupportTicketRequest(
    string Name,
    string Email,
    string? OrderNumber,
    string Subject,
    string Message);

public sealed record UpdateTicketStatusRequest(string Status);
