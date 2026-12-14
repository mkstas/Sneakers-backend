using Application.Abstractions.CacheService;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace CacheService;

/// <summary>
/// Provides dependency injection for the cache service.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registers cache service dependencies.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to register the cache service dependencies.</param>
    /// <param name="configuration">The <see cref="IConfiguration"/> to get connection string.</param>
    /// <returns>The same service collection.</returns>
    /// <exception cref="InvalidOperationException">Throw when Redis connection string not configured.</exception>
    public static IServiceCollection AddCacheService(
        this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Redis")
            ?? throw new InvalidOperationException($"Redis connection string not configured.");

        services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(connectionString));
        services.AddSingleton<ICacheService, CacheService>();

        return services;
    }
}
