using MediatR;
using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.Exceptions;
using Mora.Application.Common.Interfaces;
using Mora.Domain.Entities;

namespace Mora.Application.Features.Addresses;

public sealed class SetDefaultAddressCommandHandler(
    IApplicationDbContext db,
    ICurrentUserService currentUser) : IRequestHandler<SetDefaultAddressCommand>
{
    public async Task Handle(SetDefaultAddressCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthorizedException();
        var addresses = await db.Addresses.Where(a => a.UserId == userId).ToListAsync(cancellationToken);
        var target = addresses.FirstOrDefault(a => a.Id == request.Id)
            ?? throw new NotFoundException(nameof(Address), request.Id);

        foreach (var a in addresses)
            a.IsDefault = a.Id == target.Id;

        await db.SaveChangesAsync(cancellationToken);
    }
}
