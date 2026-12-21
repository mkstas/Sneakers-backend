using System.Security.Cryptography;
using Application.Abstractions.SecurityService;
using Microsoft.Extensions.Options;

namespace SecurityService.Generators;

/// <summary>
/// <see cref="ITokenGenerator"/> implementation.
/// </summary>
internal sealed class TokenGenerator(
    IOptions<SecurityOptions> options
) : ITokenGenerator
{
    private readonly SecurityOptions _options = options.Value;

    /// <inheritdoc />
    public string GenerateToken(uint byteLength = 32)
    {
        byte[] bytes = RandomNumberGenerator.GetBytes((int)byteLength);

        return Convert.ToBase64String(bytes);
    }

    /// <inheritdoc />
    public string ComputeTokenHash(string token)
    {
        byte[] key = System.Text.Encoding.UTF8.GetBytes(_options.Pepper);
        byte[] source = System.Text.Encoding.UTF8.GetBytes(token);
        byte[] hash = HMACSHA256.HashData(key, source);

        return Convert.ToHexString(hash);
    }
}
