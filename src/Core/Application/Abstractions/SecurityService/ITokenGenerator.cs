namespace Application.Abstractions.SecurityService;

/// <summary>
/// Generate secure tokens.
/// </summary>
public interface ITokenGenerator
{
    /// <summary>
    /// Generates a random token of the specified byte length.
    /// </summary>
    /// <param name="byteLength">Number of random bytes. Must be positive.</param>
    /// <returns>The generated base64 token.</returns>
    string GenerateToken(uint byteLength);

    /// <summary>
    /// Computes a hash of the token using a secret pepper.
    /// </summary>
    /// <param name="token">The token to hash.</param>
    /// <param name="pepper">The secret pepper value.</param>
    /// <returns>The computed hash string.</returns>
    string ComputeTokenHash(string token, string pepper);
}
