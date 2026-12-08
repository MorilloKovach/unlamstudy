using Microsoft.EntityFrameworkCore;
using UnlamStudy.Application.Abstractions.Persistence;
using UnlamStudy.Domain.Entities;
using UnlamStudy.Domain.Enums;
using UnlamStudy.Infrastructure.Persistence;

namespace UnlamStudy.Infrastructure.Persistence.Repositories;

public class NoteEditProposalRepository : INoteEditProposalRepository
{
    private readonly ApplicationDbContext _context;

    public NoteEditProposalRepository(ApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public Task<NoteEditProposal?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _context.NoteEditProposals.FirstOrDefaultAsync(proposal => proposal.Id == id, cancellationToken);

    public async Task<IReadOnlyList<NoteEditProposal>> GetPendingAsync(
        CancellationToken cancellationToken = default) =>
        await _context.NoteEditProposals
            .Where(proposal => proposal.Status == NoteProposalStatus.Pending)
            .OrderBy(proposal => proposal.CreatedAt)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public Task<NoteEditProposal?> GetPendingByAuthorAndResourceAsync(
        Guid authorId,
        Guid resourceId,
        CancellationToken cancellationToken = default) =>
        _context.NoteEditProposals
            .AsNoTracking()
            .FirstOrDefaultAsync(
                proposal =>
                    proposal.AuthorId == authorId &&
                    proposal.ResourceId == resourceId &&
                    proposal.Status == NoteProposalStatus.Pending,
                cancellationToken);

    public Task<int> CountCreatedSinceAsync(
        Guid authorId,
        DateTime sinceUtc,
        CancellationToken cancellationToken = default) =>
        _context.NoteEditProposals.CountAsync(
            proposal => proposal.AuthorId == authorId && proposal.CreatedAt >= sinceUtc,
            cancellationToken);

    public async Task AddAsync(NoteEditProposal proposal, CancellationToken cancellationToken = default) =>
        await _context.NoteEditProposals.AddAsync(proposal, cancellationToken);

    public void Update(NoteEditProposal proposal) => _context.NoteEditProposals.Update(proposal);
}
