using UnlamStudy.Domain.Enums;

namespace UnlamStudy.Application.Dtos.Guides;

/// <summary>Resumen de una guía de estudio para listados.</summary>
public record StudyGuideSummaryDto(
    Guid Id,
    Guid SubjectId,
    string Title,
    string Description,
    GuideStatus Status,
    Guid UploadedById,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    int TopicCount,
    int QuestionCount);
