using UnlamStudy.Domain.Entities;

namespace UnlamStudy.Application.Dtos.Resources;

/// <summary>Mapeo compartido entre los servicios de recursos y apuntes.</summary>
public static class ResourceMapping
{
    public static ResourceDto ToDto(Resource resource) => new(
        resource.Id,
        resource.UnitId,
        resource.Title,
        resource.Url,
        resource.ResourceType,
        resource.Status,
        resource.UploadedById,
        resource.CreatedAt,
        resource.Content,
        resource.Version,
        resource.UpdatedAt,
        resource.LastEditorId,
        resource.ReviewedAt,
        resource.ReviewNote);
}
