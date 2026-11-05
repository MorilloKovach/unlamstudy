using UnlamStudy.Domain.Enums;
using UnlamStudy.Domain.Exceptions;

namespace UnlamStudy.Domain.Entities;

/// <summary>
/// Registro de envíos de códigos, usado para aplicar límites por email e IP.
/// No guarda el código ni el hash.
/// </summary>
public class OtpRequestLog
{
    public Guid Id { get; private set; }

    public string ChallengeId { get; private set; } = string.Empty;

    public string Email { get; private set; } = string.Empty;

    public AuthChallengePurpose Purpose { get; private set; }

    public string? IpAddress { get; private set; }

    public DateTime CreatedAt { get; private set; }

    // Constructor requerido por EF Core.
    private OtpRequestLog()
    {
    }

    public OtpRequestLog(
        Guid id,
        string challengeId,
        string email,
        AuthChallengePurpose purpose,
        string? ipAddress,
        DateTime createdAt)
    {
        if (id == Guid.Empty)
        {
            throw new DomainException("El Id del registro de envío no puede ser vacío.");
        }

        if (string.IsNullOrWhiteSpace(challengeId))
        {
            throw new DomainException("El desafío del envío es obligatorio.");
        }

        Id = id;
        ChallengeId = challengeId.Trim();
        Email = User.NormalizeInstitutionalEmail(email);
        Purpose = purpose;
        IpAddress = string.IsNullOrWhiteSpace(ipAddress) ? null : ipAddress.Trim();
        CreatedAt = createdAt;
    }
}
