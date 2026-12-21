using System.Security.Cryptography;
using Application.Abstractions.SecurityService;

namespace SecurityService.Generators;

/// <summary>
/// <see cref="ITokenGenerator"/> implementation.
/// </summary>
internal sealed class TokenGenerator : ITokenGenerator
{
    /// <inheritdoc />
    public string GenerateToken(uint byteLength)
    {
        byte[] bytes = RandomNumberGenerator.GetBytes((int)byteLength);

        return Convert.ToBase64String(bytes);
    }

    /// <inheritdoc />
    public string ComputeTokenHash(string token, string pepper)
    {
        byte[] key = System.Text.Encoding.UTF8.GetBytes(pepper);
        byte[] source = System.Text.Encoding.UTF8.GetBytes(token);
        byte[] hash = HMACSHA256.HashData(key, source);

        return Convert.ToHexString(hash);
    }
}
