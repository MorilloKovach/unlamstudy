using System.ComponentModel.DataAnnotations;
using UnlamStudy.Domain.Notes;

namespace UnlamStudy.Application.Dtos.Resources;

/// <summary>Datos para crear un apunte colaborativo en Markdown.</summary>
public record CreateNoteDto(
    Guid UnitId,
    [Required(ErrorMessage = "El título del apunte es obligatorio.")]
    [MinLength(MarkdownContentValidator.MinTitleLength, ErrorMessage = "El título del apunte es demasiado corto.")]
    [MaxLength(MarkdownContentValidator.MaxTitleLength, ErrorMessage = "El título del apunte es demasiado largo.")]
    string Title,
    [Required(ErrorMessage = "El contenido del apunte es obligatorio.")]
    [MinLength(MarkdownContentValidator.MinContentLength, ErrorMessage = "El contenido del apunte es demasiado corto.")]
    [MaxLength(MarkdownContentValidator.MaxContentLength, ErrorMessage = "El contenido del apunte es demasiado largo.")]
    string Content);
