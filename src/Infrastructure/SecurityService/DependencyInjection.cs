using Application.Abstractions.SecurityService;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SecurityService.Generators;

namespace SecurityService;

/// <summary>
/// Provides dependency injection for the security service.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registers security service dependencies.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to register the security service dependencies.</param>
    /// <param name="configuration">The <see cref="IConfiguration"/> to get security options.</param>
    /// <returns>The same service collection.</returns>
    /// <exception cref="InvalidOperationException">Throw when security options not configured.</exception>
    public static IServiceCollection AddSecurityService(
        this IServiceCollection services, IConfiguration configuration)
    {
        var securityOptions = configuration.GetSection("SecurityOptions")
            ?? throw new InvalidOperationException("SecurityOptions not configured.");

        services.Configure<SecurityOptions>(securityOptions);

        services.AddSingleton<ITokenGenerator, TokenGenerator>();

        return services;
    }
}
