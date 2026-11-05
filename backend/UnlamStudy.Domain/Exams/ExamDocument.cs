using System.Globalization;
using System.Text;
using UnlamStudy.Domain.Exceptions;

namespace UnlamStudy.Domain.Exams;

/// <summary>
/// Documento de un examen: sus secciones y la escala de notas. Sabe corregir respuestas.
/// </summary>
public sealed class ExamDocument
{
    private readonly IReadOnlyList<ExamSection> _sections;

    public IReadOnlyList<ExamSection> Sections => _sections;

    public GradeScale Scale { get; }

    public ExamDocument(IReadOnlyList<ExamSection> sections, GradeScale? scale = null)
    {
        if (sections is null || sections.Count == 0)
        {
            throw new DomainException("El examen debe contener al menos una sección.");
        }

        var duplicate = sections
            .SelectMany(section => section.Items)
            .GroupBy(item => item.Key, StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault(group => group.Count() > 1);

        if (duplicate is not null)
        {
            throw new DomainException($"La clave de ítem '{duplicate.Key}' está repetida en el examen.");
        }

        _sections = sections;
        Scale = scale ?? GradeScale.Percentage;
    }

    public IEnumerable<ExamItem> Items => _sections.SelectMany(section => section.Items);

    public bool HasItems => Items.Any();

    public int ItemCount => Items.Count();

    public ExamDocument WithScale(GradeScale scale) => new(_sections, scale);

    /// <summary>
    /// Corrige el examen contra las respuestas recibidas. Los ítems no respondidos no se cuentan.
    /// Los ítems auto-evaluados usan la marca del alumno ("correct"/"partial"/"incorrect").
    /// </summary>
    public ExamGradeResult Grade(IEnumerable<ExamAnswer>? answers, GradeScale? scaleOverride = null)
    {
        var scale = scaleOverride ?? Scale;
        var lookup = (answers ?? Enumerable.Empty<ExamAnswer>())
            .Where(answer => !string.IsNullOrWhiteSpace(answer.ItemKey))
            .GroupBy(answer => answer.ItemKey.Trim(), StringComparer.OrdinalIgnoreCase)
            .ToDictionary(group => group.Key, group => group.Last().Value ?? string.Empty, StringComparer.OrdinalIgnoreCase);

        var results = new List<ExamItemResult>();
        var score = 0;
        var total = 0;

        foreach (var item in Items)
        {
            if (!lookup.TryGetValue(item.Key, out var given))
            {
                continue;
            }

            total += item.Points;

            int earned;
            bool correct;

            if (item.SelfAssessed)
            {
                earned = SelfAssessedPoints(given, item.Points);
                correct = earned == item.Points;
            }
            else
            {
                correct = AnswerNormalizer.Matches(given, item.Expected);
                earned = correct ? item.Points : 0;
            }

            score += earned;
            results.Add(new ExamItemResult(item.Key, correct, item.Expected, given, item.Points, earned));
        }

        if (total == 0)
        {
            return ExamGradeResult.Empty;
        }

        var percentage = (int)Math.Round(score * 100.0 / total, MidpointRounding.AwayFromZero);

        return new ExamGradeResult(score, total, percentage, scale.GradeFor(percentage), results);
    }

    private static int SelfAssessedPoints(string value, int points)
    {
        var normalized = (value ?? string.Empty).Trim().ToLowerInvariant();

        return normalized switch
        {
            "correct" or "bien" or "full" or "completo" or "ok" => points,
            "partial" or "parcial" or "half" or "a medias" or "medio" => points / 2,
            _ => 0
        };
    }
}

/// <summary>
/// Normaliza respuestas de texto para compararlas de forma tolerante
/// (mayúsculas, acentos, puntuación y espacios).
/// </summary>
public static class AnswerNormalizer
{
    public static bool Matches(string? given, string? expected) =>
        string.Equals(Normalize(given), Normalize(expected), StringComparison.Ordinal);

    public static string Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        var decomposed = value.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(decomposed.Length);

        foreach (var character in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) == UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            var mapped = character switch
            {
                '’' or '‘' or '`' or '´' => '\'',
                '“' or '”' => '"',
                _ => character
            };

            if (char.IsPunctuation(mapped) || char.IsSymbol(mapped))
            {
                builder.Append(' ');
                continue;
            }

            builder.Append(mapped);
        }

        var collapsed = string.Join(' ', builder.ToString().Split(' ', StringSplitOptions.RemoveEmptyEntries));

        return collapsed;
    }
}
