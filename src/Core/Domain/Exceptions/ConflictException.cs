namespace Domain.Exceptions;

/// <summary>
/// Thrown when an operation conflicts with existing data.
/// </summary>
/// <param name="message">The exception message.</param>
public abstract class ConflictException(string message) : Exception(message);
