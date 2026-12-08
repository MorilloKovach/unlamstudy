using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using UnlamStudy.Application.Abstractions.Security;
using UnlamStudy.Domain.Entities;

namespace UnlamStudy.Infrastructure.Security;

/// <inheritdoc cref="IJwtTokenGenerator" />
public class JwtTokenGenerator : IJwtTokenGenerator
{
    public const string UserIdClaim = "UserId";
    public const string EmailClaim = "Email";
    public const string RoleClaim = "Role";
    public const string CsrfClaim = "csrf";

    private readonly JwtSettings _settings;

    public JwtTokenGenerator(IOptions<JwtSettings> settings)
    {
        _settings = settings?.Value ?? throw new ArgumentNullException(nameof(settings));
    }

    public string GenerateToken(User user, string csrfToken)
    {
        ArgumentNullException.ThrowIfNull(user);
        ArgumentException.ThrowIfNullOrWhiteSpace(csrfToken);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(UserIdClaim, user.Id.ToString()),
            new(EmailClaim, user.Email),
            new(RoleClaim, user.Role.ToString()),
            new(CsrfClaim, csrfToken)
        };

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Key));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: DateTime.UtcNow.AddMinutes(_settings.ExpiryMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
