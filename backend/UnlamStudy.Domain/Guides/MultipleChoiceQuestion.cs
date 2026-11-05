using UnlamStudy.Domain.Exceptions;
using UnlamStudy.Domain.Exams;

namespace UnlamStudy.Domain.Guides;

/// <summary>Pregunta de Multiple Choice con su explicación para el estudiante.</summary>
public sealed class MultipleChoiceQuestion
{
    public string Prompt { get; }

    public IReadOnlyList<string> Options { get; }

    /// <summary>Índice (base cero) de la opción correcta dentro de <see cref="Options"/>.</summary>
    public int CorrectIndex { get; }

    /// <summary>Explicación breve que se muestra cuando el estudiante responde mal.</summary>
    public string Explanation { get; }

    public MultipleChoiceQuestion(
        string prompt,
        IReadOnlyList<string> options,
        int correctIndex,
        string? explanation = null)
    {
        if (string.IsNullOrWhiteSpace(prompt))
        {
            throw new DomainException("Cada pregunta de Multiple Choice debe tener un enunciado.");
        }

        var cleanOptions = (options ?? Array.Empty<string>())
            .Where(option => !string.IsNullOrWhiteSpace(option))
            .Select(option => option.Trim())
            .ToList();

        if (cleanOptions.Count < 2)
        {
            throw new DomainException("Cada pregunta de Multiple Choice debe tener al menos dos opciones.");
        }

        var duplicate = cleanOptions
            .GroupBy(option => AnswerNormalizer.Normalize(option))
            .FirstOrDefault(group => group.Count() > 1);

        if (duplicate is not null)
        {
            throw new DomainException($"La pregunta '{prompt.Trim()}' tiene opciones repetidas.");
        }

        if (correctIndex < 0 || correctIndex >= cleanOptions.Count)
        {
            throw new DomainException("La opción correcta indicada no existe entre las opciones de la pregunta.");
        }

        Prompt = prompt.Trim();
        Options = cleanOptions;
        CorrectIndex = correctIndex;
        Explanation = (explanation ?? string.Empty).Trim();
    }

    /// <summary>Texto de la opción correcta.</summary>
    public string CorrectOption => Options[CorrectIndex];
}
