using UnlamStudy.Application.Dtos.Resources;

namespace UnlamStudy.Application.Abstractions.Services;

/// <summary>Casos de uso de apuntes Markdown colaborativos y sus propuestas de edición.</summary>
public interface INoteService
{
    Task<ResourceDto> CreateNoteAsync(
        CreateNoteDto request,
        Guid authorId,
        CancellationToken cancellationToken = default);

    Task<ResourceDto> GetApprovedNoteAsync(
        Guid resourceId,
        CancellationToken cancellationToken = default);

    Task<NoteEditProposalDto> CreateEditProposalAsync(
        Guid resourceId,
        CreateNoteEditProposalDto request,
        Guid authorId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<NoteEditProposalDto>> GetPendingProposalsAsync(
        CancellationToken cancellationToken = default);

    Task<NoteEditProposalDto> ApproveProposalAsync(
        Guid proposalId,
        Guid reviewerId,
        CancellationToken cancellationToken = default);

    Task<NoteEditProposalDto> RejectProposalAsync(
        Guid proposalId,
        Guid reviewerId,
        string? reason,
        CancellationToken cancellationToken = default);
}
