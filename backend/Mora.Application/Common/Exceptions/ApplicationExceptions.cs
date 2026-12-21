namespace Mora.Application.Common.Exceptions;

/// <summary>
/// Exception thrown when a requested resource cannot be found.
/// </summary>
public sealed class NotFoundException(string name, object key)
    : Exception($"Resource '{name}' ({key}) was not found.");

/// <summary>
/// Exception thrown when the current user lacks permission to access a resource.
/// </summary>
public sealed class ForbiddenAccessException(string message = "You do not have permission to perform this action.")
    : Exception(message);

/// <summary>
/// Exception thrown when authentication fails or credentials are invalid.
/// </summary>
public sealed class UnauthorizedException(string message = "Authentication is required.")
    : Exception(message);

/// <summary>
/// Exception thrown when an operation conflicts with existing state (e.g., duplicate email or SKU).
/// </summary>
public sealed class ConflictException(string message)
    : Exception(message);
