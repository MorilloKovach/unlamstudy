using UnlamStudy.Domain.Enums;
using UnlamStudy.Domain.Exceptions;

namespace UnlamStudy.Domain.Entities;

/// <summary>
/// Recurso de estudio compartido por un alumno, sujeto a moderación.
/// </summary>
public class Resource
{
    public Guid Id { get; private set; }

    public Guid UnitId { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public string Url { get; private set; } = string.Empty;

    public ResourceType ResourceType { get; private set; }

    public Guid UploadedById { get; private set; }

    public ResourceStatus Status { get; private set; }

    public DateTime CreatedAt { get; private set; }

    /// <summary>Motivo indicado por el moderador al rechazar el aporte.</summary>
    public string? ReviewNote { get; private set; }

    public DateTime? ReviewedAt { get; private set; }

    // Constructor requerido por EF Core.
    private Resource()
    {
    }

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
        ResourceType = resourceType;
        UploadedById = uploadedById;
        Status = ResourceStatus.Pending;
        CreatedAt = createdAt ?? DateTime.UtcNow;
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
}
