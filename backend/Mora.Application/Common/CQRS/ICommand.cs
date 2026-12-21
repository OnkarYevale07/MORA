using MediatR;

namespace Mora.Application.Common.CQRS;

/// <summary>
/// Marker interface for commands that do not return a value.
/// </summary>
public interface ICommand : IRequest;

/// <summary>
/// Marker interface for commands that return a typed response.
/// </summary>
public interface ICommand<out TResponse> : IRequest<TResponse>;
