namespace Domain.Exceptions;

/// <summary>
/// Thrown when an entity not found.
/// </summary>
/// <param name="message">The exception message.</param>
public abstract class NotFoundException(string message) : Exception(message);
