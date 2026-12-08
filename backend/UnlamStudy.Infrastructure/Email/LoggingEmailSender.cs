using Microsoft.Extensions.Logging;
using UnlamStudy.Application.Abstractions.Services;
using UnlamStudy.Domain.Enums;

namespace UnlamStudy.Infrastructure.Email;

/// <summary>
/// Envío simulado para desarrollo: escribe el código en el log de la API.
/// Nunca debe usarse en producción.
/// </summary>
public class LoggingEmailSender : IEmailSender
{
    private readonly ILogger<LoggingEmailSender> _logger;

    public LoggingEmailSender(ILogger<LoggingEmailSender> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public Task SendOtpAsync(
        string email,
        string code,
        DateTime expiresAtUtc,
        AuthChallengePurpose purpose,
        CancellationToken cancellationToken = default)
    {
        _logger.LogWarning(
            "OTP de desarrollo para {Email} ({Purpose}): {Code}. Vence {ExpiresAt:u}.",
            email,
            purpose,
            code,
            expiresAtUtc);

        return Task.CompletedTask;
    }
}
