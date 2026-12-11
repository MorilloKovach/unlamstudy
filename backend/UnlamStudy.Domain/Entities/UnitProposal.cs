using UnlamStudy.Domain.Enums;
using UnlamStudy.Domain.Exceptions;

namespace UnlamStudy.Domain.Entities;

/// <summary>
/// Propuesta de estructura de unidades para una materia. Mientras está pendiente,
/// las unidades publicadas no cambian: la estructura se aplica recién al aprobarse.
/// </summary>
public class UnitProposal
{
    public const int MaxItems = 100;
    public const int MaxChangeSummaryLength = 300;
    public const int MaxReviewNoteLength = 500;

    private readonly List<UnitProposalItem> _items = new();

    public Guid Id { get; private set; }

    public Guid SubjectId { get; private set; }

    public Guid AuthorId { get; private set; }

    public string? ChangeSummary { get; private set; }

    public UnitProposalStatus Status { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime? UpdatedAt { get; private set; }

    public Guid? ReviewedById { get; private set; }

    public DateTime? ReviewedAt { get; private set; }

    public string? ReviewNote { get; private set; }

    public IReadOnlyCollection<UnitProposalItem> Items => _items.AsReadOnly();

    // Constructor requerido por EF Core.
    private UnitProposal()
    {
    }

    public UnitProposal(
        Guid id,
        Guid subjectId,
        Guid authorId,
        IEnumerable<UnitProposalItem> items,
        string? changeSummary,
        DateTime? createdAt = null)
    {
        if (id == Guid.Empty)
        {
            throw new DomainException("El Id de la propuesta no puede ser un Guid vacío.");
        }

        if (subjectId == Guid.Empty)
        {
            throw new DomainException("La propuesta debe estar asociada a una materia.");
        }

        if (authorId == Guid.Empty)
        {
            throw new DomainException("La propuesta debe indicar su autor.");
        }

        Id = id;
        SubjectId = subjectId;
        AuthorId = authorId;
        Status = UnitProposalStatus.Pending;
        CreatedAt = createdAt ?? DateTime.UtcNow;
        ChangeSummary = NormalizeChangeSummary(changeSummary);
        ReplaceItems(items);
    }

    /// <summary>
    /// Reemplaza la estructura propuesta mientras la propuesta siga pendiente.
    /// </summary>
    public void Update(
        IEnumerable<UnitProposalItem> items,
        string? changeSummary,
        DateTime? updatedAt = null)
    {
        EnsurePending();

        ChangeSummary = NormalizeChangeSummary(changeSummary);
        ReplaceItems(items);
        UpdatedAt = updatedAt ?? DateTime.UtcNow;
    }

    /// <summary>
    /// Marca la propuesta como aprobada. La aplicación de la estructura a la materia
    /// se realiza en el servicio, después de validar que siga siendo compatible.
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
            throw new DomainException("No podés aprobar tu propia propuesta de unidades.");
        }

        Status = UnitProposalStatus.Approved;
        ReviewedById = reviewerId;
        ReviewedAt = reviewedAt ?? DateTime.UtcNow;
        UpdatedAt = ReviewedAt;
        ReviewNote = null;
    }

    /// <summary>Rechaza la propuesta sin modificar la estructura publicada.</summary>
    public void Reject(Guid reviewerId, string? note = null, DateTime? reviewedAt = null)
    {
        EnsurePending();

        if (reviewerId == Guid.Empty)
        {
            throw new DomainException("La propuesta debe indicar quién la revisó.");
        }

        var trimmedNote = string.IsNullOrWhiteSpace(note) ? null : note.Trim();

        if (trimmedNote is not null && trimmedNote.Length > MaxReviewNoteLength)
        {
            throw new DomainException(
                $"El motivo de rechazo no puede superar los {MaxReviewNoteLength} caracteres.");
        }

        Status = UnitProposalStatus.Rejected;
        ReviewedById = reviewerId;
        ReviewedAt = reviewedAt ?? DateTime.UtcNow;
        UpdatedAt = ReviewedAt;
        ReviewNote = trimmedNote;
    }

    private void ReplaceItems(IEnumerable<UnitProposalItem> items)
    {
        if (items is null)
        {
            throw new DomainException("La propuesta debe incluir al menos una unidad.");
        }

        var proposed = items.ToList();

        if (proposed.Count == 0)
        {
            throw new DomainException("La propuesta debe incluir al menos una unidad.");
        }

        if (proposed.Count > MaxItems)
        {
            throw new DomainException(
                $"La propuesta no puede incluir más de {MaxItems} unidades.");
        }

        if (proposed.Select(item => item.UnitNumber).Distinct().Count() != proposed.Count)
        {
            throw new DomainException("La propuesta no puede repetir números de unidad.");
        }

        if (proposed.Select(item => item.Title).Distinct(StringComparer.OrdinalIgnoreCase).Count() != proposed.Count)
        {
            throw new DomainException("La propuesta no puede repetir títulos de unidad.");
        }

        var existingIds = proposed
            .Where(item => item.ExistingUnitId is not null)
            .Select(item => item.ExistingUnitId!.Value)
            .ToList();

        if (existingIds.Distinct().Count() != existingIds.Count)
        {
            throw new DomainException("La propuesta no puede referenciar dos veces la misma unidad existente.");
        }

        _items.Clear();

        foreach (var item in proposed)
        {
            item.AttachTo(this);
            _items.Add(item);
        }
    }

    private static string? NormalizeChangeSummary(string? changeSummary)
    {
        var trimmed = string.IsNullOrWhiteSpace(changeSummary) ? null : changeSummary.Trim();

        if (trimmed is not null && trimmed.Length > MaxChangeSummaryLength)
        {
            throw new DomainException(
                $"El resumen del cambio no puede superar los {MaxChangeSummaryLength} caracteres.");
        }

        return trimmed;
    }

    private void EnsurePending()
    {
        if (Status != UnitProposalStatus.Pending)
        {
            throw new DomainException("La propuesta ya fue revisada.");
        }
    }
}
