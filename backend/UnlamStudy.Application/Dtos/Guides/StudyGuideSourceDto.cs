using UnlamStudy.Domain.Enums;

namespace UnlamStudy.Application.Dtos.Guides;

/// <summary>Forma canónica del JSON de una guía, lista para editar y volver a subir.</summary>
public record StudyGuideSourceDto(
    Guid Id,
    Guid SubjectId,
    string Title,
    string Description,
    GuideStatus Status,
    string Content);
