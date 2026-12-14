namespace Application.Abstractions.CacheService;

/// <summary>
/// Provides the cache keys.
/// </summary>
internal sealed class CacheKeys
{
    public const string ProductsAll = "products:all";
    public static string ProductById(Guid productId) => $"products:by-id:{productId}";
}
