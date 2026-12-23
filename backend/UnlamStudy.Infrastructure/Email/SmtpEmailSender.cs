using System.Net;
using System.Net.Mail;
using System.Text;
using Microsoft.Extensions.Logging;
using UnlamStudy.Application.Abstractions.Diagnostics;
using UnlamStudy.Application.Abstractions.Services;
using UnlamStudy.Application.Logging;
using UnlamStudy.Domain.Enums;
using UnlamStudy.Domain.Exceptions;

namespace UnlamStudy.Infrastructure.Email;

/// <summary>Envío por SMTP genérico (Brevo, SendGrid, Gmail, etc.).</summary>
public class SmtpEmailSender : IEmailSender
{
    private readonly EmailSettings _settings;
    private readonly ILogger<SmtpEmailSender> _logger;
    private readonly ITraceContext? _traceContext;

    public SmtpEmailSender(
        EmailSettings settings,
        ILogger<SmtpEmailSender> logger,
        ITraceContext? traceContext = null)
    {
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _traceContext = traceContext;
    }

    public async Task SendOtpAsync(
        string email,
        string code,
        DateTime expiresAtUtc,
        AuthChallengePurpose purpose,
        CancellationToken cancellationToken = default)
    {
        var maskedEmail = LogSanitizer.MaskEmail(email);
        var traceId = _traceContext.ResolveTraceId();
        var smtp = _settings.Smtp;
        var timeoutSeconds = Math.Max(5, smtp.TimeoutSeconds);

        _logger.LogInformation(
            "Intento de envío de correo OTP vía SMTP. TraceId={TraceId} Email={Email} Purpose={Purpose} Host={Host} Port={Port} Ssl={EnableSsl} TimeoutSeconds={TimeoutSeconds}",
            traceId,
            maskedEmail,
            purpose,
            smtp.Host,
            smtp.Port,
            smtp.EnableSsl,
            timeoutSeconds);

        var (subject, textBody, htmlBody) = BuildMessage(email, code, expiresAtUtc, purpose);

        using var message = new MailMessage
        {
            From = new MailAddress(_settings.FromAddress, _settings.FromName, Encoding.UTF8),
            Subject = subject,
            SubjectEncoding = Encoding.UTF8,
            Body = htmlBody,
            BodyEncoding = Encoding.UTF8,
            IsBodyHtml = true
        };

        message.To.Add(new MailAddress(email));
        message.AlternateViews.Add(
            AlternateView.CreateAlternateViewFromString(textBody, Encoding.UTF8, "text/plain"));

        using var client = new SmtpClient(smtp.Host, smtp.Port)
        {
            EnableSsl = smtp.EnableSsl,
            DeliveryMethod = SmtpDeliveryMethod.Network,
            UseDefaultCredentials = false,
            Timeout = timeoutSeconds * 1000
        };

        if (!string.IsNullOrWhiteSpace(smtp.UserName))
        {
            client.Credentials = new NetworkCredential(smtp.UserName, smtp.Password);
        }

        try
        {
            await client.SendMailAsync(message, cancellationToken);
            _logger.LogInformation(
                "Correo OTP enviado correctamente. TraceId={TraceId} Email={Email} Purpose={Purpose} Host={Host} Port={Port}",
                traceId,
                maskedEmail,
                purpose,
                smtp.Host,
                smtp.Port);
        }
        catch (Exception exception)
        {
            var smtpErrorCode = (exception as SmtpException)?.StatusCode.ToString()
                ?? (exception.InnerException as SmtpException)?.StatusCode.ToString()
                ?? "SinCodigoSmtp";

            _logger.LogError(
                exception,
                "Fallo el envío de correo OTP vía SMTP. TraceId={TraceId} Email={Email} Purpose={Purpose} Host={Host} Port={Port} ErrorCode={ErrorCode} ExceptionType={ExceptionType}",
                traceId,
                maskedEmail,
                purpose,
                smtp.Host,
                smtp.Port,
                smtpErrorCode,
                exception.GetType().Name);
            throw new EmailDeliveryException(
                "No pudimos enviar el código por correo. Intentá nuevamente en unos minutos.",
                exception);
        }
    }

    private static (string Subject, string TextBody, string HtmlBody) BuildMessage(
        string email,
        string code,
        DateTime expiresAtUtc,
        AuthChallengePurpose purpose)
    {
        var action = purpose == AuthChallengePurpose.Registration
            ? "completar tu registro"
            : "iniciar sesión";
        var subject = $"Tu código para {action} en UNLaM Study";
        var expires = expiresAtUtc.ToString("HH:mm 'UTC'");
        var safeEmail = WebUtility.HtmlEncode(email);
        var safeCode = WebUtility.HtmlEncode(code);

        var textBody = $"""
            UNLaM Study

            Usá este código para {action}: {code}

            El código vence a las {expires} y solo puede usarse una vez.
            Si no solicitaste este código, podés ignorar este correo.

            Cuenta: {email}
            """;

        var htmlBody = $"""
            <!doctype html>
            <html lang="es">
            <body style="margin:0;padding:0;background:#f8fafc;font-family:Arial,Helvetica,sans-serif;color:#0f172a;">
              <table role="presentation" width="100%" cellspacing="0" cellpadding="0" style="background:#f8fafc;padding:32px 16px;">
                <tr>
                  <td align="center">
                    <table role="presentation" width="100%" cellspacing="0" cellpadding="0" style="max-width:520px;background:#ffffff;border:1px solid #e2e8f0;border-radius:16px;overflow:hidden;">
                      <tr>
                        <td style="padding:28px 28px 8px;">
                          <p style="margin:0 0 6px;font-size:12px;font-weight:700;letter-spacing:0.12em;text-transform:uppercase;color:#059669;">UNLaM Study</p>
                          <h1 style="margin:0;font-size:22px;line-height:1.3;color:#0f172a;">Tu código de verificación</h1>
                          <p style="margin:10px 0 0;font-size:14px;line-height:1.6;color:#475569;">
                            Usalo para {action} con la cuenta <strong>{safeEmail}</strong>.
                          </p>
                        </td>
                      </tr>
                      <tr>
                        <td style="padding:18px 28px;">
                          <div style="padding:18px;text-align:center;background:#ecfdf5;border:1px solid #a7f3d0;border-radius:12px;">
                            <span style="font-size:32px;font-weight:700;letter-spacing:0.32em;color:#065f46;">{safeCode}</span>
                          </div>
                          <p style="margin:14px 0 0;font-size:13px;line-height:1.6;color:#64748b;">
                            El código vence a las {expires} y solo puede usarse una vez.
                          </p>
                        </td>
                      </tr>
                      <tr>
                        <td style="padding:0 28px 28px;">
                          <p style="margin:0;font-size:12px;line-height:1.6;color:#94a3b8;">
                            Si no solicitaste este código, podés ignorar este correo. Nunca compartas el código con nadie.
                          </p>
                        </td>
                      </tr>
                    </table>
                  </td>
                </tr>
              </table>
            </body>
            </html>
            """;

        return (subject, textBody, htmlBody);
    }
}
