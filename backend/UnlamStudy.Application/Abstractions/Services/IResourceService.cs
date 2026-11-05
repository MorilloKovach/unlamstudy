using UnlamStudy.Application.Dtos.Resources;

namespace UnlamStudy.Application.Abstractions.Services;

/// <summary>Casos de uso sobre recursos de estudio y su moderación.</summary>
public interface IResourceService
{
    Task<ResourceDto> CreateResourceAsync(CreateResourceDto request, Guid uploadedById, CancellationToken cancellationToken = default);

    Task<ResourceDto> ApproveResourceAsync(Guid resourceId, CancellationToken cancellationToken = default);

    Task<ResourceDto> RejectResourceAsync(Guid resourceId, CancellationToken cancellationToken = default);

    /// <summary>Rechaza el recurso dejando un motivo visible para su autor.</summary>
    Task<ResourceDto> RejectResourceAsync(
        Guid resourceId,
        string? reason,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ResourceDto>> GetApprovedResourcesByUnitAsync(Guid unitId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ResourceDto>> GetPendingResourcesAsync(CancellationToken cancellationToken = default);
}
