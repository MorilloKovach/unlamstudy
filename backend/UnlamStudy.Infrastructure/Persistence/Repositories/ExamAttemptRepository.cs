using Microsoft.EntityFrameworkCore;
using UnlamStudy.Application.Abstractions.Persistence;
using UnlamStudy.Domain.Entities;

namespace UnlamStudy.Infrastructure.Persistence.Repositories;

public class ExamAttemptRepository : IExamAttemptRepository
{
    private readonly ApplicationDbContext _context;

    public ExamAttemptRepository(ApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task AddAsync(ExamAttempt attempt, CancellationToken cancellationToken = default) =>
        await _context.ExamAttempts.AddAsync(attempt, cancellationToken);

    public async Task<IReadOnlyList<ExamAttempt>> GetByUserAsync(
        Guid userId,
        CancellationToken cancellationToken = default) =>
        await _context.ExamAttempts
            .Where(attempt => attempt.UserId == userId)
            .OrderByDescending(attempt => attempt.CreatedAt)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public Task<int> CountAsync(CancellationToken cancellationToken = default) =>
        _context.ExamAttempts.CountAsync(cancellationToken);
}
