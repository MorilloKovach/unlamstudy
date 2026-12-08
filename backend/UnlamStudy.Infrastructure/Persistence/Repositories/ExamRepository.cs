using Microsoft.EntityFrameworkCore;
using UnlamStudy.Application.Abstractions.Persistence;
using UnlamStudy.Domain.Entities;
using UnlamStudy.Domain.Enums;
using UnlamStudy.Infrastructure.Persistence;

namespace UnlamStudy.Infrastructure.Persistence.Repositories;

public class ExamRepository : IExamRepository
{
    private readonly ApplicationDbContext _context;

    public ExamRepository(ApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public Task<Exam?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _context.Exams.FirstOrDefaultAsync(exam => exam.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Exam>> GetBySubjectAsync(Guid subjectId, CancellationToken cancellationToken = default) =>
        await _context.Exams
            .Where(exam => exam.SubjectId == subjectId)
            .OrderByDescending(exam => exam.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Exam>> GetByStatusAsync(ExamStatus status, CancellationToken cancellationToken = default) =>
        await _context.Exams
            .Where(exam => exam.Status == status)
            .OrderByDescending(exam => exam.CreatedAt)
            .ToListAsync(cancellationToken);

    public Task<bool> AnyAsync(CancellationToken cancellationToken = default) =>
        _context.Exams.AnyAsync(cancellationToken);

    public async Task<IReadOnlyList<Exam>> GetByUploaderAsync(
        Guid userId,
        CancellationToken cancellationToken = default) =>
        await _context.Exams
            .Where(exam => exam.UploadedById == userId)
            .OrderByDescending(exam => exam.CreatedAt)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public Task<int> CountByStatusAsync(ExamStatus status, CancellationToken cancellationToken = default) =>
        _context.Exams.CountAsync(exam => exam.Status == status, cancellationToken);

    public async Task AddAsync(Exam exam, CancellationToken cancellationToken = default) =>
        await _context.Exams.AddAsync(exam, cancellationToken);

    public void Update(Exam exam) => _context.Exams.Update(exam);
}
