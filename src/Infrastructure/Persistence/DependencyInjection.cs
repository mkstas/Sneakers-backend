using Application.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Persistence;

/// <summary>
/// Provides dependency injection for the persistence services.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registers persistence dependencies.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to register the persistence dependencies.</param>
    /// <param name="configuration">The <see cref="IConfiguration"/> to get connection string.</param>
    /// <returns>The same service collection.</returns>
    /// <exception cref="InvalidOperationException">Throw when PostgreSQL connection string not configured.</exception>
    public static IServiceCollection AddPersistenceService(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<PersistenceContext>(options =>
        {
            var connectionString = configuration.GetConnectionString("PostgreSQL")
                ?? throw new InvalidOperationException($"PostgreSQL connection string not configured.");

            options.UseNpgsql(connectionString);
        });

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<PersistenceContext>());

        return services;
    }
}
