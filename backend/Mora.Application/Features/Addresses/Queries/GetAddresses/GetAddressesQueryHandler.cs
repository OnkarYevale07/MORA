using MediatR;
using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.Exceptions;
using Mora.Application.Common.Interfaces;

namespace Mora.Application.Features.Addresses;

public sealed class GetAddressesQueryHandler(
    IApplicationDbContext db,
    ICurrentUserService currentUser) : IRequestHandler<GetAddressesQuery, IReadOnlyList<AddressResponse>>
{
    public async Task<IReadOnlyList<AddressResponse>> Handle(GetAddressesQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthorizedException();
        var items = await db.Addresses.AsNoTracking()
            .Where(a => a.UserId == userId)
            .OrderByDescending(a => a.IsDefault)
            .ThenByDescending(a => a.CreatedAt)
            .ToListAsync(cancellationToken);

        return items.Select(a => a.ToResponse()).ToList();
    }
}
