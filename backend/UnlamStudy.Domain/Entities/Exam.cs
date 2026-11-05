using UnlamStudy.Domain.Enums;
using UnlamStudy.Domain.Exams;
using UnlamStudy.Domain.Exceptions;

namespace UnlamStudy.Domain.Entities;

/// <summary>
/// Examen (parcial, recuperatorio, final o práctica) de una materia, con su contenido estructurado.
/// Sigue el mismo flujo de moderación que los recursos.
/// </summary>
public class Exam
{
    public Guid Id { get; private set; }

    public Guid SubjectId { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public ExamType ExamType { get; private set; }

    /// <summary>Número de modelo/variante del examen (0 si no aplica).</summary>
    public int Model { get; private set; }

    public ExamStatus Status { get; private set; }

    public Guid UploadedById { get; private set; }

    public DateTime CreatedAt { get; private set; }

    /// <summary>Motivo indicado por el moderador al rechazar el aporte.</summary>
    public string? ReviewNote { get; private set; }

    public DateTime? ReviewedAt { get; private set; }

    public ExamDocument Document { get; private set; } = null!;

    // Constructor requerido por EF Core.
    private Exam()
    {
    }

    public Exam(
        Guid id,
        Guid subjectId,
        string title,
        string description,
        ExamType examType,
        int model,
        Guid uploadedById,
        ExamDocument document,
        DateTime? createdAt = null)
    {
        if (id == Guid.Empty)
        {
            throw new DomainException("El Id del examen no puede ser un Guid vacío.");
        }

        if (subjectId == Guid.Empty)
        {
            throw new DomainException("El examen debe pertenecer a una materia.");
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("El título del examen es obligatorio.");
        }

        if (uploadedById == Guid.Empty)
        {
            throw new DomainException("El examen debe indicar el usuario que lo subió.");
        }

        if (document is null || !document.HasItems)
        {
            throw new DomainException("El examen debe contener al menos un ítem puntuable.");
        }

        Id = id;
        SubjectId = subjectId;
        Title = title.Trim();
        Description = (description ?? string.Empty).Trim();
        ExamType = examType;
        Model = model < 0 ? 0 : model;
        UploadedById = uploadedById;
        Document = document;
        Status = ExamStatus.Pending;
        CreatedAt = createdAt ?? DateTime.UtcNow;
    }

    public int SectionCount => Document.Sections.Count;

    public int ItemCount => Document.ItemCount;

    public bool IsApproved => Status == ExamStatus.Approved;

    /// <summary>Aprueba el examen dejándolo visible para todos.</summary>
    public void Approve(DateTime? reviewedAt = null)
    {
        if (Status == ExamStatus.Approved)
        {
            throw new DomainException("El examen ya se encuentra aprobado.");
        }

        Status = ExamStatus.Approved;
        ReviewNote = null;
        ReviewedAt = reviewedAt ?? DateTime.UtcNow;
    }

    /// <summary>Rechaza el examen dejándolo fuera de la vista pública.</summary>
    public void Reject(string? note = null, DateTime? reviewedAt = null)
    {
        if (Status == ExamStatus.Rejected)
        {
            throw new DomainException("El examen ya se encuentra rechazado.");
        }

        Status = ExamStatus.Rejected;
        ReviewNote = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
        ReviewedAt = reviewedAt ?? DateTime.UtcNow;
    }
}
