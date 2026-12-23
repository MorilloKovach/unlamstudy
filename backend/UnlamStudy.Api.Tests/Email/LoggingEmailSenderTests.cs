using FluentAssertions;
using Moq;
using UnlamStudy.Api.Tests.TestDoubles;
using UnlamStudy.Application.Abstractions.Diagnostics;
using UnlamStudy.Domain.Enums;
using UnlamStudy.Infrastructure.Email;

namespace UnlamStudy.Api.Tests.Email;

public class LoggingEmailSenderTests
{
    [Fact]
    public async Task SendOtpAsync_ShouldLogMaskedEmailAndTraceIdButNeverCodeOrFullEmail()
    {
        var logger = new CapturingLogger<LoggingEmailSender>();
        var traceContext = new Mock<ITraceContext>();
        traceContext.SetupGet(context => context.TraceId).Returns("trace-mail-log");
        var sender = new LoggingEmailSender(logger, traceContext.Object);

        await sender.SendOtpAsync(
            "marcos@alumno.unlam.edu.ar",
            "654321",
            DateTime.UtcNow.AddMinutes(10),
            AuthChallengePurpose.Login);

        var messages = logger.Entries.Select(entry => entry.Message).ToList();
        messages.Should().Contain(message => message.Contains("Intento de envío de correo OTP"));
        messages.Should().Contain(message => message.Contains("TraceId=trace-mail-log"));
        messages.Should().Contain(message => message.Contains("Email=m***@alumno.unlam.edu.ar"));
        messages.Should().Contain(message => message.Contains("Purpose=Login"));
        messages.Should().NotContain(message => message.Contains("marcos@alumno.unlam.edu.ar"));
        messages.Should().NotContain(message => message.Contains("654321"));
    }
}
