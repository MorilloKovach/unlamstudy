using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using UnlamStudy.Domain.Enums;
using UnlamStudy.Infrastructure.Security;

namespace UnlamStudy.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    /// <summary>
    /// Indica si el usuario autenticado tiene rol de moderador o administrador.
    /// </summary>
    public static bool IsModeratorOrAdmin(this ClaimsPrincipal principal) =>
        principal.IsInRole(nameof(UserRole.Moderator)) || principal.IsInRole(nameof(UserRole.Admin));

    /// <summary>
    /// Obtiene el Id del usuario autenticado a partir de los claims del token JWT.
    /// </summary>
    public static Guid GetUserId(this ClaimsPrincipal principal) =>
        principal.GetUserIdOrNull()
        ?? throw new UnauthorizedAccessException("El token no contiene un identificador de usuario válido.");

    /// <summary>
    /// Obtiene el Id del usuario autenticado, o <c>null</c> si la petición es anónima.
    /// </summary>
    public static Guid? GetUserIdOrNull(this ClaimsPrincipal principal)
    {
        var rawValue =
            principal.FindFirst(JwtTokenGenerator.UserIdClaim)?.Value
            ?? principal.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

        return Guid.TryParse(rawValue, out var userId) ? userId : null;
    }
}
