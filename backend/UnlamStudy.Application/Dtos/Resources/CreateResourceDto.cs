using UnlamStudy.Domain.Enums;

namespace UnlamStudy.Application.Dtos.Resources;

/// <summary>Datos para crear un nuevo recurso de estudio.</summary>
public record CreateResourceDto(
    Guid UnitId,
    string Title,
    string Url,
    ResourceType ResourceType);
