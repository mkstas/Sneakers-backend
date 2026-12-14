using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

/// <summary>
/// Provides dependency injection for the application service.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registers application service dependencies.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to register the application service dependencies.</param>
    /// <returns>The same service collection.</returns>
    public static IServiceCollection AddApplicationService(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly, includeInternalTypes: true);

        services.AddMediator(options =>
        {
            options.ServiceLifetime = ServiceLifetime.Scoped;
        });

        return services;
    }
}
