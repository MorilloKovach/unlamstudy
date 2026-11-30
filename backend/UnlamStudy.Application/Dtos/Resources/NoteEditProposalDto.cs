using UnlamStudy.Domain.Enums;

namespace UnlamStudy.Application.Dtos.Resources;

/// <summary>
/// Propuesta de edición lista para la cola de moderación. Incluye el contenido
/// actual y el propuesto para que el moderador pueda compararlos.
/// </summary>
public record NoteEditProposalDto(
    Guid Id,
    Guid ResourceId,
    Guid UnitId,
    Guid SubjectId,
    string SubjectName,
    int UnitNumber,
    string UnitTitle,
    string CurrentTitle,
    string CurrentContent,
    int CurrentVersion,
    string ProposedTitle,
    string ProposedContent,
    string? ChangeSummary,
    Guid AuthorId,
    string AuthorName,
    DateTime CreatedAt,
    int BaseVersion,
    bool IsStale,
    NoteProposalStatus Status,
    Guid? ReviewedById = null,
    DateTime? ReviewedAt = null,
    string? ReviewNote = null);
