using System.ComponentModel.DataAnnotations;
using UnlamStudy.Domain.Notes;

namespace UnlamStudy.Application.Dtos.Resources;

/// <summary>Datos para proponer una edición sobre un apunte aprobado.</summary>
public record CreateNoteEditProposalDto(
    [Required(ErrorMessage = "El título propuesto es obligatorio.")]
    [MinLength(MarkdownContentValidator.MinTitleLength, ErrorMessage = "El título propuesto es demasiado corto.")]
    [MaxLength(MarkdownContentValidator.MaxTitleLength, ErrorMessage = "El título propuesto es demasiado largo.")]
    string Title,
    [Required(ErrorMessage = "El contenido propuesto es obligatorio.")]
    [MinLength(MarkdownContentValidator.MinContentLength, ErrorMessage = "El contenido propuesto es demasiado corto.")]
    [MaxLength(MarkdownContentValidator.MaxContentLength, ErrorMessage = "El contenido propuesto es demasiado largo.")]
    string Content,
    [MaxLength(MarkdownContentValidator.MaxChangeSummaryLength, ErrorMessage = "El resumen del cambio es demasiado largo.")]
    string? ChangeSummary);
