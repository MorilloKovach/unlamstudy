using UnlamStudy.Application.Abstractions.Persistence;
using UnlamStudy.Application.Abstractions.Services;
using UnlamStudy.Application.Dtos.Resources;
using UnlamStudy.Domain.Entities;
using UnlamStudy.Domain.Enums;
using UnlamStudy.Domain.Exceptions;

namespace UnlamStudy.Application.Services;

/// <inheritdoc cref="IResourceService" />
public class ResourceService : IResourceService
{
    /// <summary>Puntos de reputación otorgados al autor de un recurso aprobado.</summary>
    public const int ReputationPointsPerApprovedResource = 10;

    private readonly IResourceRepository _resourceRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ResourceService(
        IResourceRepository resourceRepository,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork)
    {
        _resourceRepository = resourceRepository ?? throw new ArgumentNullException(nameof(resourceRepository));
        _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<ResourceDto> CreateResourceAsync(
        CreateResourceDto request,
        Guid uploadedById,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        // Evita cargar dos veces el mismo enlace en la misma unidad.
        var existing = await _resourceRepository.GetByUnitAsync(request.UnitId, cancellationToken);
        var normalizedUrl = (request.Url ?? string.Empty).Trim();
        if (existing.Any(item =>
                string.Equals(item.Url, normalizedUrl, StringComparison.OrdinalIgnoreCase)))
        {
            throw new DomainException("Ya existe un recurso con ese enlace en la unidad seleccionada.");
        }

        var resource = new Resource(
            Guid.NewGuid(),
            request.UnitId,
            request.Title,
            normalizedUrl,
            request.ResourceType,
            uploadedById);

        await _resourceRepository.AddAsync(resource, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(resource);
    }

    public async Task<ResourceDto> ApproveResourceAsync(Guid resourceId, CancellationToken cancellationToken = default)
    {
        var resource = await GetResourceOrThrowAsync(resourceId, cancellationToken);

        // Lanza DomainException si ya estaba aprobado, evitando duplicar reputación.
        resource.Approve();

        var uploader = await _userRepository.GetByIdAsync(resource.UploadedById, cancellationToken);
        uploader?.AddReputationPoints(ReputationPointsPerApprovedResource);

        _resourceRepository.Update(resource);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(resource);
    }

    public Task<ResourceDto> RejectResourceAsync(Guid resourceId, CancellationToken cancellationToken = default) =>
        RejectResourceAsync(resourceId, null, cancellationToken);

    public async Task<ResourceDto> RejectResourceAsync(
        Guid resourceId,
        string? reason,
        CancellationToken cancellationToken = default)
    {
        var resource = await GetResourceOrThrowAsync(resourceId, cancellationToken);

        resource.Reject(reason);

        _resourceRepository.Update(resource);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(resource);
    }

    public async Task<IReadOnlyList<ResourceDto>> GetApprovedResourcesByUnitAsync(
        Guid unitId,
        CancellationToken cancellationToken = default)
    {
        var resources = await _resourceRepository.GetByUnitAsync(unitId, cancellationToken);

        return resources
            .Where(r => r.Status == ResourceStatus.Approved)
            .Select(MapToDto)
            .ToList();
    }

    public async Task<IReadOnlyList<ResourceDto>> GetPendingResourcesAsync(CancellationToken cancellationToken = default)
    {
        var resources = await _resourceRepository.GetByStatusAsync(ResourceStatus.Pending, cancellationToken);

        return resources.Select(MapToDto).ToList();
    }

    private async Task<Resource> GetResourceOrThrowAsync(Guid resourceId, CancellationToken cancellationToken)
    {
        var resource = await _resourceRepository.GetByIdAsync(resourceId, cancellationToken);

        return resource ?? throw new KeyNotFoundException($"No se encontró el recurso con Id '{resourceId}'.");
    }

    private static ResourceDto MapToDto(Resource resource) => new(
        resource.Id,
        resource.UnitId,
        resource.Title,
        resource.Url,
        resource.ResourceType,
        resource.Status,
        resource.UploadedById,
        resource.CreatedAt);
}
