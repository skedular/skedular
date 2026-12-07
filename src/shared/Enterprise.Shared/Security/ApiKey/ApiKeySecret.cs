using System.Security.Cryptography;
using System.Text;

namespace Enterprise.Shared.Security.ApiKey;

public sealed record GeneratedApiKey(string PublicKeyId, string Secret, string AuthorizationCredential);

public static class ApiKeySecret
{
    private const int PublicIdByteLength = 16;
    private const int SecretByteLength = 32;
    private const string Prefix = "sk_";

    public static GeneratedApiKey Generate()
    {
        var publicKeyId = Prefix + Base64UrlEncode(RandomNumberGenerator.GetBytes(PublicIdByteLength));
        var secret = Base64UrlEncode(RandomNumberGenerator.GetBytes(SecretByteLength));
        return new GeneratedApiKey(publicKeyId, secret, $"{publicKeyId}.{secret}");
    }

    public static bool TryParse(string credential, out string publicKeyId, out string secret)
    {
        publicKeyId = string.Empty;
        secret = string.Empty;
        if (string.IsNullOrWhiteSpace(credential))
        {
            return false;
        }

        var separator = credential.IndexOf('.');
        if (separator <= Prefix.Length || separator != credential.LastIndexOf('.') || separator == credential.Length - 1)
        {
            return false;
        }

        var candidateId = credential[..separator];
        var candidateSecret = credential[(separator + 1)..];
        if (!candidateId.StartsWith(Prefix, StringComparison.Ordinal) || candidateSecret.Length < 40)
        {
            return false;
        }

        try
        {
            if (Base64UrlDecode(candidateId[Prefix.Length..]).Length != PublicIdByteLength ||
                Base64UrlDecode(candidateSecret).Length != SecretByteLength)
            {
                return false;
            }
        }
        catch (FormatException)
        {
            return false;
        }

        publicKeyId = candidateId;
        secret = candidateSecret;
        return true;
    }

    public static string ComputeVerifier(string secret) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(secret)));

    public static bool Verify(string secret, string verifier)
    {
        if (string.IsNullOrWhiteSpace(secret) || verifier.Length != 64)
        {
            return false;
        }

        byte[] actual;
        byte[] expected;
        try
        {
            actual = Convert.FromHexString(ComputeVerifier(secret));
            expected = Convert.FromHexString(verifier);
        }
        catch (FormatException)
        {
            return false;
        }

        return actual.Length == expected.Length && CryptographicOperations.FixedTimeEquals(actual, expected);
    }

    private static string Base64UrlEncode(byte[] bytes) => Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');

    private static byte[] Base64UrlDecode(string value)
    {
        var normalized = value.Replace('-', '+').Replace('_', '/');
        normalized = normalized.PadRight(normalized.Length + (4 - normalized.Length % 4) % 4, '=');
        return Convert.FromBase64String(normalized);
    }
}
