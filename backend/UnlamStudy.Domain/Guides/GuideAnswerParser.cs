using UnlamStudy.Domain.Exceptions;
using UnlamStudy.Domain.Exams;

namespace UnlamStudy.Domain.Guides;

/// <summary>
/// Interpreta las respuestas del estudiante de forma tolerante
/// (mayúsculas, acentos y variantes de "verdadero"/"falso").
/// </summary>
public static class GuideAnswerParser
{
    /// <summary>Interpreta una respuesta booleana ("true", "verdadero", "sí", "1", …).</summary>
    public static bool? TryParseTrueFalse(string? answer) => AnswerNormalizer.Normalize(answer) switch
    {
        "true" or "verdadero" or "v" or "si" or "1" => true,
        "false" or "falso" or "f" or "no" or "0" => false,
        _ => null
    };

    /// <summary>Interpreta una respuesta booleana o lanza si no es válida.</summary>
    public static bool ParseTrueFalse(string? answer) =>
        TryParseTrueFalse(answer)
        ?? throw new DomainException("Respuesta inválida: se esperaba Verdadero o Falso.");

    /// <summary>
    /// Interpreta la opción elegida: acepta el índice (base cero) o el texto de una de las opciones.
    /// </summary>
    public static int ParseOptionIndex(IReadOnlyList<string> options, string? answer)
    {
        for (var index = 0; index < options.Count; index++)
        {
            if (AnswerNormalizer.Matches(options[index], answer))
            {
                return index;
            }
        }

        if (int.TryParse(answer?.Trim(), out var numeric))
        {
            return numeric;
        }

        throw new DomainException("La opción respondida no pertenece a las opciones de la pregunta.");
    }
}
