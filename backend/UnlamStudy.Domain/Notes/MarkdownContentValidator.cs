using System.Text.RegularExpressions;
using UnlamStudy.Domain.Exceptions;

namespace UnlamStudy.Domain.Notes;

/// <summary>
/// Validaciones compartidas para apuntes colaborativos en Markdown.
/// El contenido se guarda siempre como texto plano: nunca se acepta HTML.
/// </summary>
public static class MarkdownContentValidator
{
    public const int MinTitleLength = 5;
    public const int MaxTitleLength = 150;
    public const int MinContentLength = 50;
    public const int MaxContentLength = 30_000;
    public const int MaxChangeSummaryLength = 300;
    public const int MaxReviewNoteLength = 500;

    // Defensa en profundidad: aunque el frontend renderiza Markdown sin HTML crudo,
    // rechazamos etiquetas y atributos que podrían ejecutar código si algún cliente
    // los interpretara como HTML.
    private static readonly Regex DangerousHtml = new(
        @"<\s*/?\s*(script|iframe|object|embed|style|link|meta|form|input|button|textarea|select|option|svg|math|base|applet|frame|frameset|template|video|audio|source|track|canvas|marquee)\b",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);

    private static readonly Regex EventHandler = new(
        @"\bon[a-z]{3,}\s*=",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);

    private static readonly Regex DangerousScheme = new(
        @"(javascript|vbscript)\s*:|data\s*:\s*(text/html|image/svg\+xml|application/xhtml\+xml|text/javascript|application/javascript)",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);

    private static readonly Regex DangerousAttribute = new(
        @"\b(srcdoc|formaction)\s*=|expression\s*\(|<!--|-->",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);

    /// <summary>Valida y normaliza el título de un apunte.</summary>
    public static string ValidateTitle(string? title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("El título del apunte es obligatorio.");
        }

        var trimmed = title.Trim();
        EnsureNoControlCharacters(trimmed, "El título");

        if (trimmed.Length < MinTitleLength)
        {
            throw new DomainException(
                $"El título del apunte debe tener al menos {MinTitleLength} caracteres.");
        }

        if (trimmed.Length > MaxTitleLength)
        {
            throw new DomainException(
                $"El título del apunte no puede superar los {MaxTitleLength} caracteres.");
        }

        return trimmed;
    }

    /// <summary>Valida y normaliza el contenido Markdown de un apunte.</summary>
    public static string ValidateContent(string? content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            throw new DomainException("El contenido del apunte es obligatorio.");
        }

        var trimmed = content.Trim();
        EnsureNoControlCharacters(trimmed, "El contenido");

        if (trimmed.Length < MinContentLength)
        {
            throw new DomainException(
                $"El contenido del apunte debe tener al menos {MinContentLength} caracteres.");
        }

        if (trimmed.Length > MaxContentLength)
        {
            throw new DomainException(
                $"El contenido del apunte no puede superar los {MaxContentLength} caracteres.");
        }

        if (DangerousHtml.IsMatch(trimmed) ||
            EventHandler.IsMatch(trimmed) ||
            DangerousScheme.IsMatch(trimmed) ||
            DangerousAttribute.IsMatch(trimmed))
        {
            throw new DomainException(
                "El contenido contiene HTML o enlaces no permitidos. " +
                "Escribí el apunte en Markdown sin etiquetas ni scripts.");
        }

        return trimmed;
    }

    /// <summary>Valida el resumen opcional que explica el cambio propuesto.</summary>
    public static string? ValidateChangeSummary(string? summary)
    {
        if (string.IsNullOrWhiteSpace(summary))
        {
            return null;
        }

        var trimmed = summary.Trim();
        EnsureNoControlCharacters(trimmed, "El resumen del cambio");

        if (trimmed.Length > MaxChangeSummaryLength)
        {
            throw new DomainException(
                $"El resumen del cambio no puede superar los {MaxChangeSummaryLength} caracteres.");
        }

        return trimmed;
    }

    private static void EnsureNoControlCharacters(string value, string fieldName)
    {
        foreach (var character in value)
        {
            if (char.IsControl(character) &&
                character is not '\n' and not '\r' and not '\t')
            {
                throw new DomainException($"{fieldName} contiene caracteres no permitidos.");
            }
        }
    }
}
