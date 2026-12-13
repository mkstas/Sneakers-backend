namespace Domain.Exceptions;

/// <summary>
/// Thrown when an entity already exists.
/// </summary>
/// <param name="message">The message of the exception.</param>
public abstract class NotFoundException(string message) : Exception(message);
