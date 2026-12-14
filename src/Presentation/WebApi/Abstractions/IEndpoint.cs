namespace WebApi.Abstractions;

/// <summary>
/// Represents an HTTP endpoint.
/// </summary>
internal interface IEndpoint
{
    /// <summary>
    /// Registers endpoint route.
    /// </summary>
    /// <param name="builder">Endpoint route builder.</param>
    void MapEndpoint(IEndpointRouteBuilder builder);
}
