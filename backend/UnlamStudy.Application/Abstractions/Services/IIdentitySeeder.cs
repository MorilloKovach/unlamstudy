using UnlamStudy.Domain.Enums;

namespace UnlamStudy.Application.Abstractions.Services;

/// <summary>
/// Garantiza la existencia de usuarios base (por ejemplo, un moderador) al iniciar la aplicación.
/// </summary>
public interface IIdentitySeeder
{
    /// <summary>
    /// Crea el usuario si no existe. Nunca modifica el rol de una cuenta existente.
    /// Devuelve true solo cuando creó la cuenta.
    /// </summary>
    Task<bool> EnsureUserAsync(
        string email,
        string password,
        string fullName,
        UserRole role,
        CancellationToken cancellationToken = default);
}
