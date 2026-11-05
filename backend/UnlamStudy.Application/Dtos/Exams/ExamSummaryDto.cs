using UnlamStudy.Domain.Enums;

namespace UnlamStudy.Application.Dtos.Exams;

/// <summary>Resumen de un examen para listados.</summary>
public record ExamSummaryDto(
    Guid Id,
    Guid SubjectId,
    string Title,
    string Description,
    ExamType ExamType,
    int Model,
    ExamStatus Status,
    Guid UploadedById,
    DateTime CreatedAt,
    int SectionCount,
    int ItemCount,
    string ScaleName);
