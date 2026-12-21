using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.Addresses;

public sealed record SetDefaultAddressCommand(long Id) : ICommand;
