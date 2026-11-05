namespace UnlamStudy.Application.Dtos.Subjects;

/// <summary>Unidad temática de una materia.</summary>
public record UnitDto(
    Guid Id,
    Guid SubjectId,
    int UnitNumber,
    string Title);
