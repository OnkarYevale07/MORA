namespace Mora.Application.Features.AdminAndStore;

public sealed record SupportTicketResponse(
    long Id,
    string Name,
    string Email,
    string? OrderNumber,
    string Subject,
    string Message,
    string Status,
    DateTime CreatedAt);
