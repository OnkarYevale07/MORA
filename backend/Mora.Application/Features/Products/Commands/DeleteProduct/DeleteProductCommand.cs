using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.Catalog;

public sealed record DeleteProductCommand(long Id) : ICommand;
