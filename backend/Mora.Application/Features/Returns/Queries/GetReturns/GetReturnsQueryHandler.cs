using MediatR;
using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.Exceptions;
using Mora.Application.Common.Extensions;
using Mora.Application.Common.Interfaces;
using Mora.Domain.Entities;
using Mora.Domain.Enums;

namespace Mora.Application.Features.OrdersAndReturns;

public sealed class GetReturnsQueryHandler(
    IApplicationDbContext db,
    ICurrentUserService currentUser) : IRequestHandler<GetReturnsQuery, IReadOnlyList<ReturnRequestResponse>>
{
    public async Task<IReadOnlyList<ReturnRequestResponse>> Handle(GetReturnsQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthorizedException();
        var canViewAllReturns = currentUser.IsInRole(UserRole.Admin, UserRole.Support);

        var query = db.ReturnRequests.AsNoTracking().AsQueryable();
        query = ApplyFilter(query, request, userId, canViewAllReturns);

        var items = await query
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(cancellationToken);

        return items.Select(r => r.ToResponse()).ToList();
    }

    private static IQueryable<ReturnRequest> ApplyFilter(
        IQueryable<ReturnRequest> query,
        GetReturnsQuery request,
        long userId,
        bool isStaff)
        => query.ApplyFilter(!request.AllReturns || !isStaff, r => r.CustomerId == userId);
}
