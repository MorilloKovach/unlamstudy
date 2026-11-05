using UnlamStudy.Domain.Enums;
using UnlamStudy.Domain.Guides;

namespace UnlamStudy.Application.Dtos.Guides;

/// <summary>
/// Detalle de una guía tal como lo consume el cliente para estudiarla.
/// No expone las respuestas correctas ni las explicaciones (se obtienen al responder).
/// </summary>
public record StudyGuideDetailDto(
    Guid Id,
    Guid SubjectId,
    string Title,
    string Description,
    GuideStatus Status,
    Guid UploadedById,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    IReadOnlyList<GuideTopicDto> Topics);

/// <summary>Tema de la guía listo para renderizar.</summary>
public record GuideTopicDto(
    int Number,
    string Title,
    IReadOnlyList<GuideBlockDto> Content,
    IReadOnlyList<TrueFalseQuestionDto> TrueFalse,
    IReadOnlyList<MultipleChoiceQuestionDto> MultipleChoice);

/// <summary>Bloque de lectura de un tema.</summary>
public record GuideBlockDto(GuideBlockType Type, string? Text, IReadOnlyList<string> Items);

/// <summary>Pregunta de Verdadero/Falso (sin la respuesta correcta).</summary>
public record TrueFalseQuestionDto(string Statement);

/// <summary>Pregunta de Multiple Choice (sin la opción correcta).</summary>
public record MultipleChoiceQuestionDto(string Prompt, IReadOnlyList<string> Options);
