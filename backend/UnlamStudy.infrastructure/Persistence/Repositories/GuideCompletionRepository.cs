using Microsoft.EntityFrameworkCore;
using UnlamStudy.Application.Abstractions.Persistence;
using UnlamStudy.Domain.Entities;

namespace UnlamStudy.Infrastructure.Persistence.Repositories;

public class GuideCompletionRepository : IGuideCompletionRepository
{
    private readonly ApplicationDbContext _context;

    public GuideCompletionRepository(ApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task AddAsync(GuideCompletion completion, CancellationToken cancellationToken = default) =>
        await _context.GuideCompletions.AddAsync(completion, cancellationToken);

    public async Task<IReadOnlyList<GuideCompletion>> GetByUserAsync(
        Guid userId,
        CancellationToken cancellationToken = default) =>
        await _context.GuideCompletions
            .Where(completion => completion.UserId == userId)
            .OrderByDescending(completion => completion.CreatedAt)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public Task<int> CountAsync(CancellationToken cancellationToken = default) =>
        _context.GuideCompletions.CountAsync(cancellationToken);
}
