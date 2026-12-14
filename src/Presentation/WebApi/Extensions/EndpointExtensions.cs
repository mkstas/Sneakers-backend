using WebApi.Abstractions;

namespace WebApi.Extensions;

/// <summary>
/// Provides extension methods for the endpoint route builder.
/// </summary>
internal static class EndpointExtensions
{
    /// <summary>
    /// Maps all <see cref="IEndpoint"/> implementations.
    /// </summary>
    /// <param name="builder">Endpoint route builder.</param>
    /// <returns>The same <see cref="IEndpointRouteBuilder"/> instance.</returns>
    public static IEndpointRouteBuilder MapEndpoints(this IEndpointRouteBuilder builder)
    {
        var endpoints = typeof(Program).Assembly
            .GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false}
                && t.IsAssignableTo(typeof(IEndpoint)))
            .Select(Activator.CreateInstance)
            .Cast<IEndpoint>();

        foreach (var endpoint in endpoints)
            endpoint.MapEndpoint(builder);

        return builder;
    }
}
