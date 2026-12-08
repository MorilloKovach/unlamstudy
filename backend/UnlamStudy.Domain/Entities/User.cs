using UnlamStudy.Domain.Enums;
using UnlamStudy.Domain.Exceptions;

namespace UnlamStudy.Domain.Entities;

/// <summary>
/// Usuario de la plataforma. Solo se admiten cuentas institucionales de la UNLaM.
/// </summary>
public class User
{
    /// <summary>Dominio institucional requerido para el email.</summary>
    public const string InstitutionalDomain = "alumno.unlam.edu.ar";

    /// <summary>Dominio institucional requerido (incluyendo el arroba).</summary>
    public const string RequiredEmailDomain = "@" + InstitutionalDomain;

    public Guid Id { get; private set; }

    public string Email { get; private set; } = string.Empty;

    public string PasswordHash { get; private set; } = string.Empty;

    public string FullName { get; private set; } = string.Empty;

    public UserRole Role { get; private set; }

    public int ReputationPoints { get; private set; }

    public DateTime CreatedAt { get; private set; }

    /// <summary>Fecha en la que se verificó el correo institucional, o null si aún no se verificó.</summary>
    public DateTime? EmailVerifiedAt { get; private set; }

    /// <summary>Indica si el correo fue verificado mediante un código.</summary>
    public bool IsEmailVerified => EmailVerifiedAt.HasValue;

    // Constructor requerido por EF Core.
    private User()
    {
    }

    public User(
        Guid id,
        string email,
        string passwordHash,
        string fullName,
        UserRole role = UserRole.Student,
        DateTime? createdAt = null,
        DateTime? emailVerifiedAt = null)
    {
        if (id == Guid.Empty)
        {
            throw new DomainException("El Id del usuario no puede ser un Guid vacío.");
        }

        var normalizedEmail = NormalizeInstitutionalEmail(email);

        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new DomainException("El hash de la contraseña es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new DomainException("El nombre completo es obligatorio.");
        }

        var trimmedName = fullName.Trim();

        if (trimmedName.Length > 200)
        {
            throw new DomainException("El nombre completo no puede superar los 200 caracteres.");
        }

        Id = id;
        Email = normalizedEmail;
        PasswordHash = passwordHash;
        FullName = trimmedName;
        Role = role;
        ReputationPoints = 0;
        CreatedAt = createdAt ?? DateTime.UtcNow;
        EmailVerifiedAt = emailVerifiedAt;
    }

    /// <summary>
    /// Suma puntos de reputación al usuario por aportes aprobados.
    /// </summary>
    public void AddReputationPoints(int points)
    {
        if (points <= 0)
        {
            throw new DomainException("Los puntos de reputación a sumar deben ser mayores a cero.");
        }

        ReputationPoints += points;
    }

    public void ChangeRole(UserRole role) => Role = role;

    /// <summary>
    /// Registra la última verificación del correo institucional. Se actualiza en
    /// cada re-verificación para reiniciar la ventana de confianza del login.
    /// </summary>
    public void MarkEmailVerified(DateTime verifiedAt)
    {
        if (verifiedAt.Kind != DateTimeKind.Utc)
        {
            verifiedAt = verifiedAt.ToUniversalTime();
        }

        EmailVerifiedAt = verifiedAt;
    }

    /// <summary>Actualiza el nombre visible del usuario.</summary>
    public void Rename(string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new DomainException("El nombre completo es obligatorio.");
        }

        var trimmed = fullName.Trim();

        if (trimmed.Length > 200)
        {
            throw new DomainException("El nombre completo no puede superar los 200 caracteres.");
        }

        FullName = trimmed;
    }

    /// <summary>Reemplaza el hash de la contraseña (cambio de clave).</summary>
    public void ChangePasswordHash(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new DomainException("El hash de la contraseña es obligatorio.");
        }

        PasswordHash = passwordHash;
    }

    /// <summary>
    /// Valida y normaliza un email institucional. Devuelve el valor en minúsculas.
    /// </summary>
    public static string NormalizeInstitutionalEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new DomainException("El email es obligatorio.");
        }

        var trimmed = email.Trim().ToLowerInvariant();
        var atIndex = trimmed.LastIndexOf('@');

        if (atIndex <= 0 ||
            atIndex == trimmed.Length - 1 ||
            trimmed.Length > 150 ||
            trimmed.IndexOf('@') != atIndex ||
            trimmed.Any(char.IsWhiteSpace))
        {
            throw new DomainException("El email no tiene un formato válido.");
        }

        var domain = trimmed[(atIndex + 1)..];

        if (!domain.Equals(InstitutionalDomain, StringComparison.Ordinal))
        {
            throw new DomainException(
                $"El email debe pertenecer al dominio institucional {RequiredEmailDomain}.");
        }

        return trimmed;
    }
}
