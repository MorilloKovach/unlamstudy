using Microsoft.EntityFrameworkCore;
using UnlamStudy.Application.Abstractions.Persistence;
using UnlamStudy.Domain.Entities;
using UnlamStudy.Domain.Enums;
using UnlamStudy.Infrastructure.Persistence;

namespace UnlamStudy.Infrastructure.Persistence.Repositories;

public class StudyGuideRepository : IStudyGuideRepository
{
    private readonly ApplicationDbContext _context;

    public StudyGuideRepository(ApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public Task<StudyGuide?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _context.StudyGuides.FirstOrDefaultAsync(guide => guide.Id == id, cancellationToken);

    public async Task<IReadOnlyList<StudyGuide>> GetBySubjectAsync(
        Guid subjectId,
        CancellationToken cancellationToken = default) =>
        await _context.StudyGuides
            .Where(guide => guide.SubjectId == subjectId)
            .OrderByDescending(guide => guide.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<StudyGuide>> GetByStatusAsync(
        GuideStatus status,
        CancellationToken cancellationToken = default) =>
        await _context.StudyGuides
            .Where(guide => guide.Status == status)
            .OrderByDescending(guide => guide.CreatedAt)
            .ToListAsync(cancellationToken);

    public Task<bool> AnyAsync(CancellationToken cancellationToken = default) =>
        _context.StudyGuides.AnyAsync(cancellationToken);

    public async Task<IReadOnlyList<StudyGuide>> GetByUploaderAsync(
        Guid userId,
        CancellationToken cancellationToken = default) =>
        await _context.StudyGuides
            .Where(guide => guide.UploadedById == userId)
            .OrderByDescending(guide => guide.CreatedAt)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public Task<int> CountByStatusAsync(GuideStatus status, CancellationToken cancellationToken = default) =>
        _context.StudyGuides.CountAsync(guide => guide.Status == status, cancellationToken);

    public async Task AddAsync(StudyGuide guide, CancellationToken cancellationToken = default) =>
        await _context.StudyGuides.AddAsync(guide, cancellationToken);

    public void Update(StudyGuide guide) => _context.StudyGuides.Update(guide);
}
