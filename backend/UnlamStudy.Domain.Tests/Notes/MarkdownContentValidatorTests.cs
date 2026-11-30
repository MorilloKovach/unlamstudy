using FluentAssertions;
using UnlamStudy.Domain.Exceptions;
using UnlamStudy.Domain.Notes;

namespace UnlamStudy.Domain.Tests.Notes;

public class MarkdownContentValidatorTests
{
    private const string ValidContent =
        "# Tema\n\nContenido suficientemente largo para superar el mínimo de cincuenta caracteres.";

    [Fact]
    public void ValidateContent_WithValidMarkdown_ShouldReturnTrimmedContent()
    {
        var result = MarkdownContentValidator.ValidateContent($"  {ValidContent}  ");

        result.Should().Be(ValidContent);
    }

    [Fact]
    public void ValidateContent_WhenTooShort_ShouldThrow()
    {
        var act = () => MarkdownContentValidator.ValidateContent("Texto corto");

        act.Should().Throw<DomainException>().WithMessage("*al menos*");
    }

    [Fact]
    public void ValidateContent_WhenTooLong_ShouldThrow()
    {
        var content = new string('a', MarkdownContentValidator.MaxContentLength + 1);

        var act = () => MarkdownContentValidator.ValidateContent(content);

        act.Should().Throw<DomainException>().WithMessage("*superar*");
    }

    [Theory]
    [InlineData("<script>alert('xss')</script>")]
    [InlineData("<iframe src=\"https://evil.example\"></iframe>")]
    [InlineData("<img src=x onerror=alert(1)>")]
    [InlineData("[hacé clic](javascript:alert(1))")]
    [InlineData("[hacé clic](data:text/html;base64,PHNjcmlwdD4=)")]
    [InlineData("<svg onload=alert(1)></svg>")]
    [InlineData("<!-- comentario oculto -->")]
    public void ValidateContent_WithDangerousHtmlOrScheme_ShouldThrow(string payload)
    {
        var content = $"{payload}\n\n{ValidContent}";

        var act = () => MarkdownContentValidator.ValidateContent(content);

        act.Should().Throw<DomainException>().WithMessage("*HTML o enlaces no permitidos*");
    }

    [Fact]
    public void ValidateContent_WithControlCharacters_ShouldThrow()
    {
        var content = $"{ValidContent}\u0000";

        var act = () => MarkdownContentValidator.ValidateContent(content);

        act.Should().Throw<DomainException>().WithMessage("*caracteres no permitidos*");
    }

    [Fact]
    public void ValidateTitle_WithValidTitle_ShouldTrim()
    {
        var result = MarkdownContentValidator.ValidateTitle("  Límites y continuidad  ");

        result.Should().Be("Límites y continuidad");
    }

    [Theory]
    [InlineData("")]
    [InlineData("Cort")]
    public void ValidateTitle_WhenTooShort_ShouldThrow(string title)
    {
        var act = () => MarkdownContentValidator.ValidateTitle(title);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void ValidateTitle_WhenTooLong_ShouldThrow()
    {
        var title = new string('a', MarkdownContentValidator.MaxTitleLength + 1);

        var act = () => MarkdownContentValidator.ValidateTitle(title);

        act.Should().Throw<DomainException>().WithMessage("*superar*");
    }

    [Fact]
    public void ValidateChangeSummary_WhenEmpty_ShouldReturnNull()
    {
        MarkdownContentValidator.ValidateChangeSummary("   ").Should().BeNull();
    }

    [Fact]
    public void ValidateChangeSummary_WhenTooLong_ShouldThrow()
    {
        var summary = new string('a', MarkdownContentValidator.MaxChangeSummaryLength + 1);

        var act = () => MarkdownContentValidator.ValidateChangeSummary(summary);

        act.Should().Throw<DomainException>().WithMessage("*superar*");
    }
}
