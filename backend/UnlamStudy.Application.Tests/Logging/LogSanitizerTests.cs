using FluentAssertions;
using UnlamStudy.Application.Logging;

namespace UnlamStudy.Application.Tests.Logging;

public class LogSanitizerTests
{
    [Theory]
    [InlineData("marcos@alumno.unlam.edu.ar", "m***@alumno.unlam.edu.ar")]
    [InlineData("  juan.perez@alumno.unlam.edu.ar  ", "j***@alumno.unlam.edu.ar")]
    [InlineData("A@dominio.com", "A***@dominio.com")]
    public void MaskEmail_WithValidEmail_ShouldKeepFirstCharacterAndDomain(string email, string expected)
    {
        LogSanitizer.MaskEmail(email).Should().Be(expected);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void MaskEmail_WithMissingValue_ShouldReturnPlaceholder(string? email)
    {
        LogSanitizer.MaskEmail(email).Should().Be(LogSanitizer.MissingEmail);
    }

    [Theory]
    [InlineData("sin-arroba")]
    [InlineData("@alumno.unlam.edu.ar")]
    [InlineData("marcos@")]
    [InlineData("a@b@c")]
    [InlineData("marcos @alumno.unlam.edu.ar")]
    public void MaskEmail_WithInvalidValue_ShouldNotLeakInput(string email)
    {
        var masked = LogSanitizer.MaskEmail(email);

        masked.Should().Be("***");
        masked.Should().NotContain(email);
    }
}
