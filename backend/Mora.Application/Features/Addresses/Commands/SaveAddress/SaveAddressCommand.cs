using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.Addresses;

public sealed record SaveAddressCommand(
    long? Id,
    string Label,
    string FullName,
    string Phone,
    string Line1,
    string? Line2,
    string City,
    string State,
    string PostalCode,
    string Country,
    bool IsDefault) : ICommand<AddressResponse>;
