using UnlamStudy.Domain.Enums;
using UnlamStudy.Domain.Exceptions;
using UnlamStudy.Domain.Guides;

namespace UnlamStudy.Domain.Entities;

/// <summary>
/// Guía de estudio de una materia: un resumen dividido en temas con rondas
/// de Verdadero/Falso y Multiple Choice. Sigue el mismo flujo de moderación que los recursos.
/// </summary>
public class StudyGuide
{
    public Guid Id { get; private set; }

    public Guid SubjectId { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public GuideStatus Status { get; private set; }

    public Guid UploadedById { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime? UpdatedAt { get; private set; }

    /// <summary>Motivo indicado por el moderador al rechazar el aporte.</summary>
    public string? ReviewNote { get; private set; }

    public DateTime? ReviewedAt { get; private set; }

    public GuideDocument Document { get; private set; } = null!;

    // Constructor requerido por EF Core.
    private StudyGuide()
    {
    }

    public StudyGuide(
        Guid id,
        Guid subjectId,
        string title,
        string description,
        GuideDocument document,
        Guid uploadedById,
        DateTime? createdAt = null)
    {
        if (id == Guid.Empty)
        {
            throw new DomainException("El Id de la guía no puede ser un Guid vacío.");
        }

        if (subjectId == Guid.Empty)
        {
            throw new DomainException("La guía debe pertenecer a una materia.");
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("El título de la guía es obligatorio.");
        }

        if (uploadedById == Guid.Empty)
        {
            throw new DomainException("La guía debe indicar el usuario que la subió.");
        }

        if (document is null || !document.HasTopics)
        {
            throw new DomainException("La guía debe contener al menos un tema.");
        }

        Id = id;
        SubjectId = subjectId;
        Title = title.Trim();
        Description = (description ?? string.Empty).Trim();
        Document = document;
        UploadedById = uploadedById;
        Status = GuideStatus.Pending;
        CreatedAt = createdAt ?? DateTime.UtcNow;
    }

    public int TopicCount => Document.TopicCount;

    public int QuestionCount => Document.QuestionCount;

    public bool IsApproved => Status == GuideStatus.Approved;

    /// <summary>Aprueba la guía dejándola visible para todos.</summary>
    public void Approve(DateTime? reviewedAt = null)
    {
        if (Status == GuideStatus.Approved)
        {
            throw new DomainException("La guía ya se encuentra aprobada.");
        }

        Status = GuideStatus.Approved;
        ReviewNote = null;
        ReviewedAt = reviewedAt ?? DateTime.UtcNow;
    }

    /// <summary>Rechaza la guía dejándola fuera de la vista pública.</summary>
    public void Reject(string? note = null, DateTime? reviewedAt = null)
    {
        if (Status == GuideStatus.Rejected)
        {
            throw new DomainException("La guía ya se encuentra rechazada.");
        }

        Status = GuideStatus.Rejected;
        ReviewNote = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
        ReviewedAt = reviewedAt ?? DateTime.UtcNow;
    }

    /// <summary>Reemplaza el título, la descripción y el contenido de la guía (edición).</summary>
    public void ReplaceDocument(string title, string description, GuideDocument document, DateTime? updatedAt = null)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("El título de la guía es obligatorio.");
        }

        if (document is null || !document.HasTopics)
        {
            throw new DomainException("La guía debe contener al menos un tema.");
        }

        Title = title.Trim();
        Description = (description ?? string.Empty).Trim();
        Document = document;
        UpdatedAt = updatedAt ?? DateTime.UtcNow;
    }
}
