using UnlamStudy.Domain.Enums;
using UnlamStudy.Domain.Exceptions;
using UnlamStudy.Domain.Notes;

namespace UnlamStudy.Domain.Entities;

/// <summary>
/// Propuesta de edición sobre un apunte aprobado. Mientras está pendiente,
/// el apunte publicado conserva su contenido y versión actuales.
/// </summary>
public class NoteEditProposal
{
    public Guid Id { get; private set; }

    public Guid ResourceId { get; private set; }

    public Guid AuthorId { get; private set; }

    public string ProposedTitle { get; private set; } = string.Empty;

    public string ProposedContent { get; private set; } = string.Empty;

    public string? ChangeSummary { get; private set; }

    public NoteProposalStatus Status { get; private set; }

    /// <summary>Versión del apunte sobre la que se creó la propuesta.</summary>
    public int BaseVersion { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public Guid? ReviewedById { get; private set; }

    public DateTime? ReviewedAt { get; private set; }

    public string? ReviewNote { get; private set; }

    // Constructor requerido por EF Core.
    private NoteEditProposal()
    {
    }

    public NoteEditProposal(
        Guid id,
        Guid resourceId,
        Guid authorId,
        string proposedTitle,
        string proposedContent,
        string? changeSummary,
        int baseVersion,
        DateTime? createdAt = null)
    {
        if (id == Guid.Empty)
        {
            throw new DomainException("El Id de la propuesta no puede ser un Guid vacío.");
        }

        if (resourceId == Guid.Empty)
        {
            throw new DomainException("La propuesta debe estar asociada a un apunte.");
        }

        if (authorId == Guid.Empty)
        {
            throw new DomainException("La propuesta debe indicar su autor.");
        }

        if (baseVersion < 1)
        {
            throw new DomainException("La versión base de la propuesta no es válida.");
        }

        Id = id;
        ResourceId = resourceId;
        AuthorId = authorId;
        ProposedTitle = MarkdownContentValidator.ValidateTitle(proposedTitle);
        ProposedContent = MarkdownContentValidator.ValidateContent(proposedContent);
        ChangeSummary = MarkdownContentValidator.ValidateChangeSummary(changeSummary);
        BaseVersion = baseVersion;
        Status = NoteProposalStatus.Pending;
        CreatedAt = createdAt ?? DateTime.UtcNow;
    }

    /// <summary>Indica si el apunte cambió desde que se creó la propuesta.</summary>
    public bool IsStale(int currentVersion) => currentVersion != BaseVersion;

    /// <summary>
    /// Marca la propuesta como aprobada. La aplicación del contenido al apunte
    /// se hace en el servicio, después de validar la versión.
    /// </summary>
    public void Approve(Guid reviewerId, DateTime? reviewedAt = null)
    {
        EnsurePending();

        if (reviewerId == Guid.Empty)
        {
            throw new DomainException("La propuesta debe indicar quién la revisó.");
        }

        if (reviewerId == AuthorId)
        {
            throw new DomainException("No podés aprobar tu propia propuesta de edición.");
        }

        Status = NoteProposalStatus.Approved;
        ReviewedById = reviewerId;
        ReviewedAt = reviewedAt ?? DateTime.UtcNow;
        ReviewNote = null;
    }

    /// <summary>Rechaza la propuesta sin modificar el apunte publicado.</summary>
    public void Reject(Guid reviewerId, string? note = null, DateTime? reviewedAt = null)
    {
        EnsurePending();

        if (reviewerId == Guid.Empty)
        {
            throw new DomainException("La propuesta debe indicar quién la revisó.");
        }

        var trimmedNote = string.IsNullOrWhiteSpace(note) ? null : note.Trim();

        if (trimmedNote is not null && trimmedNote.Length > MarkdownContentValidator.MaxReviewNoteLength)
        {
            throw new DomainException(
                $"El motivo de rechazo no puede superar los {MarkdownContentValidator.MaxReviewNoteLength} caracteres.");
        }

        Status = NoteProposalStatus.Rejected;
        ReviewedById = reviewerId;
        ReviewedAt = reviewedAt ?? DateTime.UtcNow;
        ReviewNote = trimmedNote;
    }

    private void EnsurePending()
    {
        if (Status != NoteProposalStatus.Pending)
        {
            throw new DomainException("La propuesta ya fue revisada.");
        }
    }
}
