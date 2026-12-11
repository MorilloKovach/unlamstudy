using UnlamStudy.Domain.Entities;

namespace UnlamStudy.Application.Abstractions.Persistence;

/// <summary>Acceso a la persistencia de propuestas de estructura de unidades.</summary>
public interface IUnitProposalRepository
{
    Task<UnitProposal?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UnitProposal>> GetPendingAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UnitProposal>> GetByAuthorAndSubjectAsync(
        Guid authorId,
        Guid subjectId,
        CancellationToken cancellationToken = default);

    Task<UnitProposal?> GetPendingByAuthorAndSubjectAsync(
        Guid authorId,
        Guid subjectId,
        CancellationToken cancellationToken = default);

    Task AddAsync(UnitProposal proposal, CancellationToken cancellationToken = default);

    void Update(UnitProposal proposal);

    void Remove(UnitProposal proposal);
}
