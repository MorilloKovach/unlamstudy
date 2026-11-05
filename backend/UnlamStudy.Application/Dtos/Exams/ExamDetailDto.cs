using UnlamStudy.Domain.Enums;
using UnlamStudy.Domain.Exams;

namespace UnlamStudy.Application.Dtos.Exams;

/// <summary>
/// Detalle de un examen tal como lo consume el cliente para rendirlo.
/// No expone las respuestas correctas de los ítems con corrección automática (se obtienen al
/// corregir); los ítems de autoevaluación sí incluyen su resolución modelo (los corrige el alumno).
/// </summary>
public record ExamDetailDto(
    Guid Id,
    Guid SubjectId,
    string Title,
    string Description,
    ExamType ExamType,
    int Model,
    ExamStatus Status,
    Guid UploadedById,
    DateTime CreatedAt,
    string ScaleName,
    IReadOnlyList<ExamSectionDto> Sections);

/// <summary>Sección de un examen lista para renderizar.</summary>
public record ExamSectionDto(
    string Id,
    ExamSectionType Type,
    string Instruction,
    int PointsPerItem,
    string? Passage,
    IReadOnlyList<string> Options,
    IReadOnlyList<ExamItemDto> Items,
    IReadOnlyList<DialogueTurnDto> Script);

/// <summary>
/// Ítem puntuable. La resolución (pasos, respuesta final y texto modelo) solo viaja como
/// <see cref="Model"/>, <see cref="Steps"/> y <see cref="Answer"/> en ítems de autoevaluación.
/// </summary>
public record ExamItemDto(
    string Key,
    string? Prompt,
    IReadOnlyList<string> Options,
    bool SelfAssessed,
    int Points,
    string? Model,
    IReadOnlyList<string> Steps,
    string? Answer);

/// <summary>Turno del guion de un diálogo.</summary>
public record DialogueTurnDto(string Speaker, string Text, string? ItemKey);
