using System.ComponentModel.DataAnnotations;

namespace UnlamStudy.Application.Dtos.Subjects;

/// <summary>Nota final entera con la que el usuario aprobó una materia. Es opcional.</summary>
public record MarkSubjectApprovedRequestDto(
    [property: Range(4, 10, ErrorMessage = "La nota debe ser un número entero entre 4 y 10.")]
    int? Grade = null);
