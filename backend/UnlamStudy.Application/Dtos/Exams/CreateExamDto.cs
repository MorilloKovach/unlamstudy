namespace UnlamStudy.Application.Dtos.Exams;

/// <summary>Datos para importar un examen a partir de su JSON.</summary>
public record CreateExamDto(Guid SubjectId, string Content);
