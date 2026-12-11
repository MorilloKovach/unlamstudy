using UnlamStudy.Application.Dtos.Subjects;

namespace UnlamStudy.Application.Abstractions.Services;

/// <summary>Casos de uso de propuestas de estructura de unidades.</summary>
public interface IUnitProposalService
{
    Task<UnitProposalDto> CreateAsync(
        Guid subjectId,
        SaveUnitProposalDto request,
        Guid authorId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UnitProposalDto>> GetMineAsync(
        Guid subjectId,
        Guid authorId,
        CancellationToken cancellationToken = default);

    Task<UnitProposalDto> UpdateAsync(
        Guid subjectId,
        Guid proposalId,
        SaveUnitProposalDto request,
        Guid authorId,
        CancellationToken cancellationToken = default);

    Task CancelAsync(
        Guid subjectId,
        Guid proposalId,
        Guid authorId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UnitProposalDto>> GetPendingAsync(CancellationToken cancellationToken = default);

    Task<UnitProposalDto> ApproveAsync(
        Guid proposalId,
        Guid reviewerId,
        CancellationToken cancellationToken = default);

    Task<UnitProposalDto> RejectAsync(
        Guid proposalId,
        Guid reviewerId,
        string? reason,
        CancellationToken cancellationToken = default);
}
