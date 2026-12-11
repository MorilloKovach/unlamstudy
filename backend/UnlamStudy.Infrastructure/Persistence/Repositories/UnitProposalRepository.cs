using Microsoft.EntityFrameworkCore;
using UnlamStudy.Application.Abstractions.Persistence;
using UnlamStudy.Domain.Entities;
using UnlamStudy.Domain.Enums;
using UnlamStudy.Infrastructure.Persistence;

namespace UnlamStudy.Infrastructure.Persistence.Repositories;

public class UnitProposalRepository : IUnitProposalRepository
{
    private readonly ApplicationDbContext _context;

    public UnitProposalRepository(ApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public Task<UnitProposal?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _context.UnitProposals
            .Include(proposal => proposal.Items)
            .FirstOrDefaultAsync(proposal => proposal.Id == id, cancellationToken);

    public async Task<IReadOnlyList<UnitProposal>> GetPendingAsync(
        CancellationToken cancellationToken = default) =>
        await _context.UnitProposals
            .Include(proposal => proposal.Items)
            .Where(proposal => proposal.Status == UnitProposalStatus.Pending)
            .OrderBy(proposal => proposal.CreatedAt)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<UnitProposal>> GetByAuthorAndSubjectAsync(
        Guid authorId,
        Guid subjectId,
        CancellationToken cancellationToken = default) =>
        await _context.UnitProposals
            .Include(proposal => proposal.Items)
            .Where(proposal => proposal.AuthorId == authorId && proposal.SubjectId == subjectId)
            .OrderByDescending(proposal => proposal.CreatedAt)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public Task<UnitProposal?> GetPendingByAuthorAndSubjectAsync(
        Guid authorId,
        Guid subjectId,
        CancellationToken cancellationToken = default) =>
        _context.UnitProposals
            .AsNoTracking()
            .FirstOrDefaultAsync(
                proposal =>
                    proposal.AuthorId == authorId &&
                    proposal.SubjectId == subjectId &&
                    proposal.Status == UnitProposalStatus.Pending,
                cancellationToken);

    public async Task AddAsync(UnitProposal proposal, CancellationToken cancellationToken = default) =>
        await _context.UnitProposals.AddAsync(proposal, cancellationToken);

    public void Update(UnitProposal proposal) => _context.UnitProposals.Update(proposal);

    public void Remove(UnitProposal proposal) => _context.UnitProposals.Remove(proposal);
}
