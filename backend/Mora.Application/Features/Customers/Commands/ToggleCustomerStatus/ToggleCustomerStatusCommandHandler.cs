using MediatR;
using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.Extensions;
using Mora.Application.Common.Interfaces;
using Mora.Domain.Enums;

namespace Mora.Application.Features.AdminAndStore;

public sealed class ToggleCustomerStatusCommandHandler(IApplicationDbContext db)
    : IRequestHandler<ToggleCustomerStatusCommand, CustomerSummaryResponse>
{
    public async Task<CustomerSummaryResponse> Handle(ToggleCustomerStatusCommand request, CancellationToken cancellationToken)
    {
        var user = await db.Users
            .Include(u => u.Orders)
            .Where(u => u.Role == UserRole.Customer)
            .GetByIdAsync(request.CustomerId, cancellationToken);

        user.Status = user.Status == UserStatus.Active ? UserStatus.Suspended : UserStatus.Active;
        await db.SaveChangesAsync(cancellationToken);

        return user.ToCustomerSummaryResponse();
    }
}
