namespace Domain.Exceptions;

/// <summary>
/// Thrown when an operation have incorrect data.
/// </summary>
/// <param name="message">The exception message.</param>
public abstract class BadRequestException(string message) : Exception(message);
