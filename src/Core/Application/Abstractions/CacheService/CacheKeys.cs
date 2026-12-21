namespace Application.Abstractions.CacheService;

/// <summary>
/// Provides the cache keys.
/// </summary>
internal sealed class CacheKeys
{
    public const string ProductsAll = "products:all";

    /// <summary>
    /// Builds a cache key for a product by its identifier.
    /// </summary>
    /// <param name="productId">The product identifier.</param>
    /// <returns>The cache key for the specified product.</returns>
    public static string ProductById(Guid productId) => $"products:by-id:{productId}";

    /// <summary>
    /// Builds a cache key for a cart by its anonymous token.
    /// </summary>
    /// <param name="token">The cart anonymous token.</param>
    /// <returns>The cache key for the specified cart.</returns>
    public static string CartByToken(string token) => $"cart:by-token:{token}";
}
