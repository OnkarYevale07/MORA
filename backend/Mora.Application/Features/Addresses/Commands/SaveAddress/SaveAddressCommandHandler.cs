using MediatR;
using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.Exceptions;
using Mora.Application.Common.Extensions;
using Mora.Application.Common.Interfaces;
using Mora.Domain.Entities;

namespace Mora.Application.Features.Addresses;

public sealed class SaveAddressCommandHandler(
    IApplicationDbContext db,
    ICurrentUserService currentUser) : IRequestHandler<SaveAddressCommand, AddressResponse>
{
    public async Task<AddressResponse> Handle(SaveAddressCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthorizedException();

        if (request.IsDefault)
        {
            var existingDefaults = await db.Addresses
                .Where(a => a.UserId == userId && a.IsDefault)
                .ToListAsync(cancellationToken);
            foreach (var addr in existingDefaults)
                addr.IsDefault = false;
        }

        Address entity;
        if (request.Id.HasValue)
        {
            entity = await db.Addresses
                .Where(a => a.UserId == userId)
                .GetByIdAsync(request.Id.Value, cancellationToken);
        }
        else
        {
            entity = new Address { UserId = userId };
            db.Addresses.Add(entity);
        }

        entity.Label = request.Label.Trim();
        entity.FullName = request.FullName.Trim();
        entity.Phone = request.Phone.Trim();
        entity.Line1 = request.Line1.Trim();
        entity.Line2 = request.Line2?.Trim();
        entity.City = request.City.Trim();
        entity.State = request.State.Trim();
        entity.PostalCode = request.PostalCode.Trim();
        entity.Country = request.Country.Trim();
        entity.IsDefault = request.IsDefault;

        await db.SaveChangesAsync(cancellationToken);
        return entity.ToResponse();
    }
}
