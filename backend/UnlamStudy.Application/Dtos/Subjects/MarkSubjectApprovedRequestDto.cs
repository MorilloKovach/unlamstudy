using System.ComponentModel.DataAnnotations;

namespace UnlamStudy.Application.Dtos.Subjects;

/// <summary>Nota final con la que el usuario aprobó una materia.</summary>
public record MarkSubjectApprovedRequestDto(
    [Range(4, 10, ErrorMessage = "La nota debe estar entre 4 y 10.")]
    int Grade);
