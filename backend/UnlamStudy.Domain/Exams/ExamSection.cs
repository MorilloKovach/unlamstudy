using UnlamStudy.Domain.Exceptions;

namespace UnlamStudy.Domain.Exams;

/// <summary>
/// Sección de un examen. Agrupa ítems puntuables y datos para renderizarlos.
/// </summary>
public sealed class ExamSection
{
    public string Id { get; }

    public ExamSectionType Type { get; }

    public string Instruction { get; }

    /// <summary>Texto de apoyo (por ejemplo, el texto con huecos de un cloze).</summary>
    public string? Passage { get; }

    /// <summary>Opciones globales de la sección (destinos del matching o banco del diálogo).</summary>
    public IReadOnlyList<string> Options { get; }

    public IReadOnlyList<ExamItem> Items { get; }

    /// <summary>Guion del diálogo (solo para secciones de tipo <see cref="ExamSectionType.Dialogue"/>).</summary>
    public IReadOnlyList<DialogueTurn> Script { get; }

    public ExamSection(
        string id,
        ExamSectionType type,
        string instruction,
        IReadOnlyList<ExamItem> items,
        string? passage = null,
        IReadOnlyList<string>? options = null,
        IReadOnlyList<DialogueTurn>? script = null)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new DomainException("Una sección debe tener un identificador.");
        }

        if (items is null || items.Count == 0)
        {
            throw new DomainException($"La sección '{id}' debe contener al menos un ítem.");
        }

        Id = id.Trim();
        Type = type;
        Instruction = (instruction ?? string.Empty).Trim();
        Items = items;
        Passage = string.IsNullOrWhiteSpace(passage) ? null : passage;
        Options = options ?? Array.Empty<string>();
        Script = script ?? Array.Empty<DialogueTurn>();
    }
}
