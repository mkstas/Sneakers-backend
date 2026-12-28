using Application;
using CacheService;
using Persistence;
using SecurityService;
using WebApi.Middlewares;

namespace WebApi.Extensions;

/// <summary>
/// Provides extension methods for the builder service collection
/// </summary>
internal static class BuilderExtensions
{
    /// <summary>
    /// Configures services via configuration.
    /// </summary>
    /// <param name="services">The service collection to add services to.</param>
    /// <param name="configuration">The builder configuration.</param>
    /// <returns>The same <see cref="IServiceCollection"/> instance.</returns>
    public static IServiceCollection AddServices(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddApplicationService();
        services.AddCacheService(configuration);
        services.AddPersistenceService(configuration);
        services.AddSecurityService(configuration);

        return services;
    }

    /// <summary>
    /// Configures cors policy via configuration.
    /// </summary>
    /// <param name="services">The service collection to add services to.</param>
    /// <param name="configuration">The builder configuration.</param>
    /// <returns>The same <see cref="IServiceCollection"/> instance.</returns>
    public static IServiceCollection AddAllowedOrigins(
        this IServiceCollection services, IConfiguration configuration)
    {
        var allowedOrigins = configuration.GetSection("AllowedOrigins").Get<string[]>() ?? [];

        services.AddCors(options =>
        {
            options.AddPolicy("AllowedOriginsPolicy", policy =>
            {
                policy.WithOrigins(allowedOrigins)
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            });
        });

        return services;
    }

    /// <summary>
    /// Configures middlewares.
    /// </summary>
    /// <param name="services">The service collection to add middlewares to.</param>
    /// <returns>The same <see cref="IServiceCollection"/> instance.</returns>
    public static IServiceCollection AddMiddlewares(this IServiceCollection services)
    {
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();

        return services;
    }
}
