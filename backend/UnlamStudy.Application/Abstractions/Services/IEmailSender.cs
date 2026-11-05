using UnlamStudy.Domain.Enums;

namespace UnlamStudy.Application.Abstractions.Services;

/// <summary>Envío de correos transaccionales.</summary>
public interface IEmailSender
{
    Task SendOtpAsync(
        string email,
        string code,
        DateTime expiresAtUtc,
        AuthChallengePurpose purpose,
        CancellationToken cancellationToken = default);
}
