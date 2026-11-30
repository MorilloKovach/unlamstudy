using UnlamStudy.Domain.Entities;

namespace UnlamStudy.Application.Abstractions.Persistence;

/// <summary>Acceso a la persistencia de propuestas de edición de apuntes.</summary>
public interface INoteEditProposalRepository
{
    Task<NoteEditProposal?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<NoteEditProposal>> GetPendingAsync(CancellationToken cancellationToken = default);

    Task<NoteEditProposal?> GetPendingByAuthorAndResourceAsync(
        Guid authorId,
        Guid resourceId,
        CancellationToken cancellationToken = default);

    Task<int> CountCreatedSinceAsync(
        Guid authorId,
        DateTime sinceUtc,
        CancellationToken cancellationToken = default);

    Task AddAsync(NoteEditProposal proposal, CancellationToken cancellationToken = default);

    void Update(NoteEditProposal proposal);
}
