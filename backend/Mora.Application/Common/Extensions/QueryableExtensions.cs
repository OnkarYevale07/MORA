using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.Exceptions;
using Mora.Application.Common.Models;
using Mora.Domain.Common;

namespace Mora.Application.Common.Extensions;

/// <summary>
/// Reusable LINQ / EF Core queryable extensions for filtering, single-record lookup, and pagination.
/// </summary>
public static class QueryableExtensions
{
    /// <summary>
    /// Conditionally applies a WHERE predicate when <paramref name="condition"/> is true.
    /// </summary>
    public static IQueryable<T> ApplyFilter<T>(
        this IQueryable<T> query,
        bool condition,
        Expression<Func<T, bool>> predicate)
        => condition ? query.Where(predicate) : query;

    /// <summary>
    /// Fetches an entity by its primary key or throws <see cref="NotFoundException"/>.
    /// </summary>
    public static async Task<T> GetByIdAsync<T>(
        this IQueryable<T> query,
        long id,
        CancellationToken cancellationToken = default) where T : BaseEntity
        => await query.FirstOrDefaultAsync(e => e.Id == id, cancellationToken)
            ?? throw new NotFoundException(typeof(T).Name, id);

    /// <summary>
    /// Fetches a single entity matching <paramref name="predicate"/> or throws <see cref="NotFoundException"/>.
    /// </summary>
    public static async Task<T> GetSingleAsync<T>(
        this IQueryable<T> query,
        Expression<Func<T, bool>> predicate,
        string? resourceKey = null,
        CancellationToken cancellationToken = default) where T : class
        => await query.FirstOrDefaultAsync(predicate, cancellationToken)
            ?? throw new NotFoundException(typeof(T).Name, resourceKey ?? "query");

    /// <summary>
    /// Applies pagination and maps entities to <typeparamref name="TResponse"/> using <paramref name="mapper"/>.
    /// </summary>
    public static async Task<PagedResult<TResponse>> ToPagedResultAsync<TEntity, TResponse>(
        this IQueryable<TEntity> query,
        int page,
        int pageSize,
        Func<TEntity, TResponse> mapper,
        CancellationToken cancellationToken = default)
    {
        var normalizedPage = Math.Max(1, page);
        var normalizedSize = Math.Clamp(pageSize, 1, 100);
        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((normalizedPage - 1) * normalizedSize)
            .Take(normalizedSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<TResponse>(
            items.Select(mapper).ToList(),
            normalizedPage,
            normalizedSize,
            totalCount);
    }
}
