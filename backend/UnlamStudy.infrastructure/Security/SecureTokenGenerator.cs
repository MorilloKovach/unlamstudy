using System.Security.Cryptography;
using System.Text;
using UnlamStudy.Application.Abstractions.Security;
using UnlamStudy.Application.Settings;

namespace UnlamStudy.Infrastructure.Security;

/// <inheritdoc cref="ISecureTokenGenerator" />
public class SecureTokenGenerator : ISecureTokenGenerator
{
    private readonly byte[] _hmacKey;

    public SecureTokenGenerator(OtpSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        if (string.IsNullOrWhiteSpace(settings.HmacKey) || settings.HmacKey.Length < 32)
        {
            throw new InvalidOperationException(
                "La configuración 'Otp:HmacKey' debe tener al menos 32 caracteres.");
        }

        _hmacKey = Encoding.UTF8.GetBytes(settings.HmacKey);
    }

    public string GenerateNumericCode(int length = 6)
    {
        if (length is < 4 or > 10)
        {
            throw new ArgumentOutOfRangeException(nameof(length), "El código debe tener entre 4 y 10 dígitos.");
        }

        var chars = new char[length];
        for (var index = 0; index < chars.Length; index++)
        {
            chars[index] = (char)('0' + RandomNumberGenerator.GetInt32(10));
        }

        return new string(chars);
    }

    public string GenerateToken(int byteLength = 32)
    {
        if (byteLength < 16)
        {
            throw new ArgumentOutOfRangeException(nameof(byteLength), "El token debe tener al menos 16 bytes.");
        }

        return Base64UrlEncode(RandomNumberGenerator.GetBytes(byteLength));
    }

    public string ComputeOtpHash(string challengeId, string code)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(challengeId);
        ArgumentException.ThrowIfNullOrWhiteSpace(code);

        using var hmac = new HMACSHA256(_hmacKey);
        var payload = Encoding.UTF8.GetBytes($"{challengeId}:{code}");
        return Convert.ToBase64String(hmac.ComputeHash(payload));
    }

    public bool VerifyOtp(string challengeId, string code, string expectedHash)
    {
        if (string.IsNullOrWhiteSpace(challengeId) ||
            string.IsNullOrWhiteSpace(code) ||
            string.IsNullOrWhiteSpace(expectedHash))
        {
            return false;
        }

        try
        {
            var expected = Convert.FromBase64String(expectedHash);
            var actual = Convert.FromBase64String(ComputeOtpHash(challengeId, code));
            return CryptographicOperations.FixedTimeEquals(actual, expected);
        }
        catch (FormatException)
        {
            return false;
        }
    }

    private static string Base64UrlEncode(byte[] bytes) =>
        Convert.ToBase64String(bytes)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
}
