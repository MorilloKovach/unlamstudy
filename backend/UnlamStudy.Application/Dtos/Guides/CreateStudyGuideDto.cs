namespace UnlamStudy.Application.Dtos.Guides;

/// <summary>Datos para importar una guía de estudio a partir de su JSON.</summary>
public record CreateStudyGuideDto(Guid SubjectId, string Content);
