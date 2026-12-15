using Application.Abstractions.StorageService;
using Microsoft.Extensions.DependencyInjection;

namespace StorageService;

/// <summary>
/// Provides dependency injection for the storage service.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registers storage service dependencies.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to register the storage service dependencies.</param>
    /// <returns>The same service collection.</returns>
    public static IServiceCollection AddStorageService(this IServiceCollection services)
    {
        services.AddSingleton<IStorageService, StorageService>();

        return services;
    }
}
