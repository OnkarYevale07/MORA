using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.Catalog;

public sealed record DeleteCategoryCommand(long Id) : ICommand;
