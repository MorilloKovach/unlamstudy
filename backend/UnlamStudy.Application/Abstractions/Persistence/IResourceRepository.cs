using UnlamStudy.Domain.Entities;
using UnlamStudy.Domain.Enums;

namespace UnlamStudy.Application.Abstractions.Persistence;

/// <summary>Acceso a la persistencia de recursos de estudio.</summary>
public interface IResourceRepository
{
    Task<Resource?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Resource>> GetByUnitAsync(Guid unitId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Resource>> GetByStatusAsync(ResourceStatus status, CancellationToken cancellationToken = default);

    /// <summary>Recursos aprobados de una materia (a través de sus unidades).</summary>
    Task<IReadOnlyList<Resource>> GetApprovedBySubjectAsync(Guid subjectId, CancellationToken cancellationToken = default);

    /// <summary>Aportes cargados por un usuario, en cualquier estado.</summary>
    Task<IReadOnlyList<Resource>> GetByUploaderAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<int> CountByStatusAsync(ResourceStatus status, CancellationToken cancellationToken = default);

    /// <summary>Aportes creados por un usuario desde una fecha (para límites diarios).</summary>
    Task<int> CountCreatedSinceAsync(
        Guid uploadedById,
        DateTime sinceUtc,
        CancellationToken cancellationToken = default);

    Task AddAsync(Resource resource, CancellationToken cancellationToken = default);

    void Update(Resource resource);
}
