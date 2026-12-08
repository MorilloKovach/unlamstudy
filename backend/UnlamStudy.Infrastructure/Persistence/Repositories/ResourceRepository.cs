using Microsoft.EntityFrameworkCore;
using UnlamStudy.Application.Abstractions.Persistence;
using UnlamStudy.Domain.Entities;
using UnlamStudy.Domain.Enums;
using UnlamStudy.Infrastructure.Persistence;

namespace UnlamStudy.Infrastructure.Persistence.Repositories;

public class ResourceRepository : IResourceRepository
{
    private readonly ApplicationDbContext _context;

    public ResourceRepository(ApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public Task<Resource?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _context.Resources.FirstOrDefaultAsync(resource => resource.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Resource>> GetByUnitAsync(Guid unitId, CancellationToken cancellationToken = default) =>
        await _context.Resources
            .Where(resource => resource.UnitId == unitId)
            .OrderByDescending(resource => resource.CreatedAt)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Resource>> GetByStatusAsync(ResourceStatus status, CancellationToken cancellationToken = default) =>
        await _context.Resources
            .Where(resource => resource.Status == status)
            .OrderBy(resource => resource.CreatedAt)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Resource>> GetApprovedBySubjectAsync(
        Guid subjectId,
        CancellationToken cancellationToken = default) =>
        await _context.Resources
            .Where(resource =>
                resource.Status == ResourceStatus.Approved &&
                _context.Units.Any(unit => unit.Id == resource.UnitId && unit.SubjectId == subjectId))
            .OrderByDescending(resource => resource.CreatedAt)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Resource>> GetByUploaderAsync(
        Guid userId,
        CancellationToken cancellationToken = default) =>
        await _context.Resources
            .Where(resource => resource.UploadedById == userId)
            .OrderByDescending(resource => resource.CreatedAt)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public Task<int> CountByStatusAsync(ResourceStatus status, CancellationToken cancellationToken = default) =>
        _context.Resources.CountAsync(resource => resource.Status == status, cancellationToken);

    public Task<int> CountCreatedSinceAsync(
        Guid uploadedById,
        DateTime sinceUtc,
        CancellationToken cancellationToken = default) =>
        _context.Resources.CountAsync(
            resource => resource.UploadedById == uploadedById && resource.CreatedAt >= sinceUtc,
            cancellationToken);

    public async Task AddAsync(Resource resource, CancellationToken cancellationToken = default) =>
        await _context.Resources.AddAsync(resource, cancellationToken);

    public void Update(Resource resource) => _context.Resources.Update(resource);
}
