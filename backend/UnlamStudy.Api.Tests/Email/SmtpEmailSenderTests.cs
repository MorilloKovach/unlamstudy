using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using UnlamStudy.Api.Tests.TestDoubles;
using UnlamStudy.Application.Abstractions.Diagnostics;
using UnlamStudy.Domain.Enums;
using UnlamStudy.Domain.Exceptions;
using UnlamStudy.Infrastructure.Email;

namespace UnlamStudy.Api.Tests.Email;

public class SmtpEmailSenderTests
{
    [Fact]
    public async Task SendOtpAsync_WhenSmtpFails_ShouldLogAttemptAndFailureWithoutSecrets()
    {
        var settings = new EmailSettings
        {
            Provider = "Smtp",
            FromAddress = "no-reply@unlamstudy.test",
            FromName = "UNLaM Study",
            Smtp = new SmtpSettings
            {
                Host = "127.0.0.1",
                Port = 1,
                UserName = "smtp-user-secret",
                Password = "smtp-password-secret",
                EnableSsl = false,
                TimeoutSeconds = 1
            }
        };
        var logger = new CapturingLogger<SmtpEmailSender>();
        var traceContext = new Mock<ITraceContext>();
        traceContext.SetupGet(context => context.TraceId).Returns("trace-smtp-fail");
        var sender = new SmtpEmailSender(settings, logger, traceContext.Object);

        var act = async () => await sender.SendOtpAsync(
            "marcos@alumno.unlam.edu.ar",
            "654321",
            DateTime.UtcNow.AddMinutes(10),
            AuthChallengePurpose.Login);

        await act.Should().ThrowAsync<EmailDeliveryException>();

        var messages = logger.Entries.Select(entry => entry.Message).ToList();
        messages.Should().Contain(message => message.Contains("Intento de envío de correo OTP vía SMTP"));
        messages.Should().Contain(message =>
            message.Contains("Host=127.0.0.1") &&
            message.Contains("Port=1") &&
            message.Contains("TraceId=trace-smtp-fail") &&
            message.Contains("Email=m***@alumno.unlam.edu.ar"));
        messages.Should().Contain(message => message.Contains("Fallo el envío de correo OTP vía SMTP"));
        logger.Entries.Should().Contain(entry => entry.Level == LogLevel.Error && entry.Exception != null);

        var allText = string.Join(Environment.NewLine, messages);
        allText.Should().NotContain("marcos@alumno.unlam.edu.ar");
        allText.Should().NotContain("654321");
        allText.Should().NotContain("smtp-user-secret");
        allText.Should().NotContain("smtp-password-secret");
    }
}
