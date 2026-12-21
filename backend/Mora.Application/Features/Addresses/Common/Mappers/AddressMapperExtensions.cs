using Mora.Domain.Entities;

namespace Mora.Application.Features.Addresses;

public static class AddressMapperExtensions
{
    public static AddressResponse ToResponse(this Address a) => new(
        a.Id, a.Label, a.FullName, a.Phone, a.Line1, a.Line2,
        a.City, a.State, a.PostalCode, a.Country, a.IsDefault);

    public static SaveAddressCommand ToCreate(this SaveAddressRequest req) => new(
        null, req.Label, req.FullName, req.Phone, req.Line1, req.Line2,
        req.City, req.State, req.PostalCode, req.Country, req.IsDefault);

    public static SaveAddressCommand ToUpdate(this SaveAddressRequest req, long id) => new(
        id, req.Label, req.FullName, req.Phone, req.Line1, req.Line2,
        req.City, req.State, req.PostalCode, req.Country, req.IsDefault);
}
