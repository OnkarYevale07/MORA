using MediatR;

namespace Mora.Application.Common.CQRS;

/// <summary>
/// Marker interface for read-only queries returning a typed response.
/// </summary>
public interface IQuery<out TResponse> : IRequest<TResponse>;
