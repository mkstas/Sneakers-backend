namespace Domain.Exceptions.Product;

/// <summary>
/// Thrown when the specified product already exists.
/// </summary>
/// <param name="name">The product name.</param>
public sealed class ProductAlreadyExistsException(string name)
    : ConflictException($"Product with name: {name} already exists.");
