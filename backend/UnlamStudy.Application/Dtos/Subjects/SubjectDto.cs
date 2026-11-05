namespace UnlamStudy.Application.Dtos.Subjects;

/// <summary>Materia con sus unidades temáticas.</summary>
public record SubjectDto(
    Guid Id,
    string Name,
    string Code,
    int Year,
    IReadOnlyList<UnitDto> Units,
    /// <summary>Indica si el usuario autenticado la marcó como "estoy cursando".</summary>
    bool IsMine = false);
