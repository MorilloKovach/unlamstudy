using UnlamStudy.Domain.Enums;

namespace UnlamStudy.Application.Dtos.Resources;

/// <summary>Recurso de estudio listo para exponerse por la API.</summary>
public record ResourceDto(
    Guid Id,
    Guid UnitId,
    string Title,
    string? Url,
    ResourceType ResourceType,
    ResourceStatus Status,
    Guid UploadedById,
    DateTime CreatedAt,
    string? Content = null,
    int Version = 1,
    DateTime? UpdatedAt = null,
    Guid? LastEditorId = null,
    DateTime? ReviewedAt = null,
    string? ReviewNote = null);
