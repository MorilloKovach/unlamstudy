using UnlamStudy.Domain.Enums;
using UnlamStudy.Domain.Exceptions;
using UnlamStudy.Domain.Notes;

namespace UnlamStudy.Domain.Entities;

/// <summary>
/// Recurso de estudio compartido por un alumno, sujeto a moderación.
/// Puede ser un enlace externo (compatibilidad) o un apunte Markdown colaborativo.
/// </summary>
public class Resource
{
    public Guid Id { get; private set; }

    public Guid UnitId { get; private set; }

    public string Title { get; private set; } = string.Empty;

    /// <summary>Enlace externo. Es null en los apuntes Markdown.</summary>
    public string? Url { get; private set; }

    /// <summary>Contenido Markdown crudo. Es null en los recursos que son enlaces.</summary>
    public string? Content { get; private set; }

    public ResourceType ResourceType { get; private set; }

    public Guid UploadedById { get; private set; }

    public ResourceStatus Status { get; private set; }

    public DateTime CreatedAt { get; private set; }

    /// <summary>Versión del contenido. Se incrementa al aprobar una propuesta de edición.</summary>
    public int Version { get; private set; }

    /// <summary>Última actualización del contenido (no del estado de moderación).</summary>
    public DateTime? UpdatedAt { get; private set; }

    /// <summary>Autor de la última edición aprobada.</summary>
    public Guid? LastEditorId { get; private set; }

    /// <summary>Motivo indicado por el moderador al rechazar el aporte.</summary>
    public string? ReviewNote { get; private set; }

    public DateTime? ReviewedAt { get; private set; }

    // Constructor requerido por EF Core.
    private Resource()
    {
    }

    /// <summary>Crea un recurso que apunta a un enlace externo (flujo heredado).</summary>
    public Resource(
        Guid id,
        Guid unitId,
        string title,
        string url,
        ResourceType resourceType,
        Guid uploadedById,
        DateTime? createdAt = null)
    {
        if (id == Guid.Empty)
        {
            throw new DomainException("El Id del recurso no puede ser un Guid vacío.");
        }

        if (unitId == Guid.Empty)
        {
            throw new DomainException("El recurso debe pertenecer a una unidad.");
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("El título del recurso es obligatorio.");
        }

        if (resourceType == ResourceType.Note)
        {
            throw new DomainException("Los apuntes Markdown deben crearse con CreateNote.");
        }

        if (string.IsNullOrWhiteSpace(url))
        {
            throw new DomainException("La URL del recurso es obligatoria.");
        }

        var trimmedUrl = url.Trim();

        if (trimmedUrl.Length > 1000)
        {
            throw new DomainException("La URL del recurso no puede superar los 1000 caracteres.");
        }

        if (!Uri.TryCreate(trimmedUrl, UriKind.Absolute, out var parsedUrl) ||
            (parsedUrl.Scheme != Uri.UriSchemeHttp && parsedUrl.Scheme != Uri.UriSchemeHttps))
        {
            throw new DomainException("La URL del recurso debe ser un enlace válido que empiece con http:// o https://.");
        }

        if (uploadedById == Guid.Empty)
        {
            throw new DomainException("El recurso debe indicar el usuario que lo subió.");
        }

        Id = id;
        UnitId = unitId;
        Title = title.Trim();
        Url = trimmedUrl;
        Content = null;
        ResourceType = resourceType;
        UploadedById = uploadedById;
        Status = ResourceStatus.Pending;
        CreatedAt = createdAt ?? DateTime.UtcNow;
        Version = 1;
    }

    /// <summary>Crea un apunte colaborativo en Markdown, pendiente de moderación.</summary>
    public static Resource CreateNote(
        Guid id,
        Guid unitId,
        string title,
        string content,
        Guid uploadedById,
        DateTime? createdAt = null)
    {
        if (id == Guid.Empty)
        {
            throw new DomainException("El Id del recurso no puede ser un Guid vacío.");
        }

        if (unitId == Guid.Empty)
        {
            throw new DomainException("El recurso debe pertenecer a una unidad.");
        }

        if (uploadedById == Guid.Empty)
        {
            throw new DomainException("El recurso debe indicar el usuario que lo subió.");
        }

        return new Resource
        {
            Id = id,
            UnitId = unitId,
            Title = MarkdownContentValidator.ValidateTitle(title),
            Url = null,
            Content = MarkdownContentValidator.ValidateContent(content),
            ResourceType = ResourceType.Note,
            UploadedById = uploadedById,
            Status = ResourceStatus.Pending,
            CreatedAt = createdAt ?? DateTime.UtcNow,
            Version = 1
        };
    }

    /// <summary>
    /// Aplica una edición aprobada al apunte. Solo está permitido sobre apuntes
    /// Markdown ya aprobados y la validación de versión se hace antes, en el servicio.
    /// </summary>
    public void ApplyEdit(
        string title,
        string content,
        Guid editorId,
        DateTime? updatedAt = null)
    {
        if (ResourceType != ResourceType.Note)
        {
            throw new DomainException("Solo los apuntes Markdown pueden recibir propuestas de edición.");
        }

        if (Status != ResourceStatus.Approved)
        {
            throw new DomainException("Solo se puede editar un apunte aprobado.");
        }

        if (editorId == Guid.Empty)
        {
            throw new DomainException("La edición debe indicar su autor.");
        }

        Title = MarkdownContentValidator.ValidateTitle(title);
        Content = MarkdownContentValidator.ValidateContent(content);
        LastEditorId = editorId;
        UpdatedAt = updatedAt ?? DateTime.UtcNow;
        Version++;
    }

    /// <summary>
    /// Aprueba el recurso. No puede aprobarse dos veces (evita duplicar reputación).
    /// </summary>
    public void Approve(DateTime? reviewedAt = null)
    {
        if (Status == ResourceStatus.Approved)
        {
            throw new DomainException("El recurso ya se encuentra aprobado.");
        }

        Status = ResourceStatus.Approved;
        ReviewNote = null;
        ReviewedAt = reviewedAt ?? DateTime.UtcNow;
    }

    /// <summary>
    /// Rechaza el recurso dejándolo fuera de la vista pública. El motivo es opcional
    /// y queda visible para el autor en "Mis aportes".
    /// </summary>
    public void Reject(string? note = null, DateTime? reviewedAt = null)
    {
        if (Status == ResourceStatus.Rejected)
        {
            throw new DomainException("El recurso ya se encuentra rechazado.");
        }

        Status = ResourceStatus.Rejected;
        ReviewNote = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
        ReviewedAt = reviewedAt ?? DateTime.UtcNow;
    }

    public bool IsApproved => Status == ResourceStatus.Approved;

    public bool IsNote => ResourceType == ResourceType.Note;
}
