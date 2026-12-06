namespace Ecommerce.Shared.DomainDesign.Abstraction;

/// <summary>
/// Thrown when a business rule (invariant) of an aggregate is violated,
/// e.g. two variants of a product with the same option combination.
/// ExceptionHandlingMiddleware turns it into a 400 ProblemDetails response.
/// </summary>
public sealed class DomainException(string message) : Exception(message);
