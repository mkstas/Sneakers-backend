namespace Application.Abstractions.SecurityService;

/// <summary>
/// Represents security options used by security service.
/// </summary>
public sealed class SecurityOptions
{
    /// <summary>
    /// The pepper to add to hashes.
    /// </summary>
    public string Pepper { get; init; } = string.Empty;
}
