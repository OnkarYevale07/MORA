using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.Addresses;

public sealed record DeleteAddressCommand(long Id) : ICommand;
