namespace Domain.Exceptions;

/// <summary>
/// Thrown when an entity not found.
/// </summary>
/// <param name="message">The message of the exception.</param>
public abstract class ConflictException(string message) : Exception(message);
