using MediatR;
using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.Exceptions;
using Mora.Application.Common.Interfaces;
using Mora.Domain.Entities;

namespace Mora.Application.Features.Addresses;

public sealed class DeleteAddressCommandHandler(
    IApplicationDbContext db,
    ICurrentUserService currentUser) : IRequestHandler<DeleteAddressCommand>
{
    public async Task Handle(DeleteAddressCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthorizedException();
        var entity = await db.Addresses
            .FirstOrDefaultAsync(a => a.Id == request.Id && a.UserId == userId, cancellationToken)
            ?? throw new NotFoundException(nameof(Address), request.Id);

        db.Addresses.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
    }
}
