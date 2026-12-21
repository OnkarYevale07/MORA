namespace Mora.Domain.Exceptions;

/// <summary>
/// Base exception for domain rule violations.
/// </summary>
public abstract class DomainException(string message) : Exception(message);

/// <summary>
/// Exception thrown when a domain business rule or invariant is violated.
/// </summary>
public sealed class BusinessRuleException(string message) : DomainException(message);
