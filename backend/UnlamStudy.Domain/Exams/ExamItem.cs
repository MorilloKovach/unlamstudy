using UnlamStudy.Domain.Exceptions;

namespace UnlamStudy.Domain.Exams;

/// <summary>
/// Ítem puntuable dentro de una sección (una pregunta, un hueco, una pareja, un turno, etc.).
/// </summary>
public sealed class ExamItem
{
    /// <summary>Clave única global del ítem, con formato "{sección}:{n}". Ej: "a:1".</summary>
    public string Key { get; }

    /// <summary>Enunciado, origen, palabras desordenadas o ayuda a mostrar (opcional).</summary>
    public string? Prompt { get; }

    /// <summary>Opciones a elegir (opción múltiple, cloze con opciones, emparejamiento).</summary>
    public IReadOnlyList<string> Options { get; }

    /// <summary>Respuesta correcta. Para ítems auto-evaluados es la respuesta modelo.</summary>
    public string Expected { get; }

    /// <summary>Puntaje del ítem.</summary>
    public int Points { get; }

    /// <summary>Indica si el alumno se auto-califica (secciones abiertas).</summary>
    public bool SelfAssessed { get; }

    /// <summary>Pasos del desarrollo modelo, para revelarlos de a uno (vacío si no hay pasos).</summary>
    public IReadOnlyList<string> Steps { get; }

    /// <summary>Respuesta final del desarrollo (opcional).</summary>
    public string? Answer { get; }

    public ExamItem(
        string key,
        string? prompt,
        IReadOnlyList<string>? options,
        string expected,
        int points,
        bool selfAssessed = false,
        IReadOnlyList<string>? steps = null,
        string? answer = null)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            throw new DomainException("La clave de un ítem no puede estar vacía.");
        }

        if (points <= 0)
        {
            throw new DomainException($"El puntaje de un ítem debe ser mayor a cero (ítem '{key}').");
        }

        Key = key.Trim();
        Prompt = string.IsNullOrWhiteSpace(prompt) ? null : prompt.Trim();
        Options = options ?? Array.Empty<string>();
        Expected = (expected ?? string.Empty).Trim();
        Points = points;
        SelfAssessed = selfAssessed;
        Steps = (steps ?? Array.Empty<string>())
            .Select(step => step?.Trim() ?? string.Empty)
            .Where(step => step.Length > 0)
            .ToList();
        Answer = string.IsNullOrWhiteSpace(answer) ? null : answer.Trim();
    }
}
