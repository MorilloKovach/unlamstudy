using Microsoft.Extensions.Logging;
using UnlamStudy.Application.Abstractions.Diagnostics;
using UnlamStudy.Application.Abstractions.Services;
using UnlamStudy.Application.Logging;
using UnlamStudy.Domain.Enums;

namespace UnlamStudy.Infrastructure.Email;

/// <summary>
/// Envío simulado para desarrollo: registra el intento sin escribir el código OTP en los logs.
/// Nunca debe usarse en producción.
/// </summary>
public class LoggingEmailSender : IEmailSender
{
    private readonly ILogger<LoggingEmailSender> _logger;
    private readonly ITraceContext? _traceContext;

    public LoggingEmailSender(ILogger<LoggingEmailSender> logger, ITraceContext? traceContext = null)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _traceContext = traceContext;
    }

    public Task SendOtpAsync(
        string email,
        string code,
        DateTime expiresAtUtc,
        AuthChallengePurpose purpose,
        CancellationToken cancellationToken = default)
    {
        var maskedEmail = LogSanitizer.MaskEmail(email);
        var traceId = _traceContext.ResolveTraceId();

        _logger.LogInformation(
            "Intento de envío de correo OTP (proveedor Logging de desarrollo). TraceId={TraceId} Email={Email} Purpose={Purpose} ExpiresAtUtc={ExpiresAtUtc:u}",
            traceId,
            maskedEmail,
            purpose,
            expiresAtUtc);

        _logger.LogInformation(
            "Correo OTP procesado por proveedor Logging de desarrollo; el código no se escribe en logs. TraceId={TraceId} Email={Email} Purpose={Purpose}",
            traceId,
            maskedEmail,
            purpose);

        return Task.CompletedTask;
    }
}
