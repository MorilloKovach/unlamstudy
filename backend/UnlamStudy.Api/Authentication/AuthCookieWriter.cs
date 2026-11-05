using Microsoft.Extensions.Options;
using UnlamStudy.Api.Configuration;
using UnlamStudy.Infrastructure.Security;

namespace UnlamStudy.Api.Authentication;

/// <summary>Escribe y elimina la cookie HttpOnly que transporta el JWT.</summary>
public class AuthCookieWriter
{
    private readonly AuthCookieSettings _settings;
    private readonly JwtSettings _jwtSettings;

    public AuthCookieWriter(
        IOptions<AuthCookieSettings> settings,
        IOptions<JwtSettings> jwtSettings)
    {
        _settings = settings?.Value ?? throw new ArgumentNullException(nameof(settings));
        _jwtSettings = jwtSettings?.Value ?? throw new ArgumentNullException(nameof(jwtSettings));
    }

    public void Write(HttpResponse response, string token)
    {
        ArgumentNullException.ThrowIfNull(response);
        ArgumentException.ThrowIfNullOrWhiteSpace(token);

        response.Cookies.Append(_settings.Name, token, BuildOptions());
    }

    public void Delete(HttpResponse response)
    {
        ArgumentNullException.ThrowIfNull(response);

        response.Cookies.Delete(_settings.Name, BuildOptions(DateTimeOffset.UnixEpoch));
    }

    private CookieOptions BuildOptions(DateTimeOffset? expires = null)
    {
        var maxAge = TimeSpan.FromMinutes(_jwtSettings.ExpiryMinutes);
        return new CookieOptions
        {
            HttpOnly = true,
            Secure = _settings.Secure,
            SameSite = _settings.GetSameSiteMode(),
            Path = "/",
            IsEssential = true,
            Expires = expires ?? DateTimeOffset.UtcNow.Add(maxAge),
            MaxAge = expires.HasValue ? null : maxAge
        };
    }
}
