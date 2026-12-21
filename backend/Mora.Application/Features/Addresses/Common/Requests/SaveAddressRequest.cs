namespace Mora.Application.Features.Addresses;

public sealed record SaveAddressRequest(
    string Label,
    string FullName,
    string Phone,
    string Line1,
    string? Line2,
    string City,
    string State,
    string PostalCode,
    string Country,
    bool IsDefault);
