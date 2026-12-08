namespace UnlamStudy.Application.Dtos.Subjects;

/// <summary>Materia con sus unidades temáticas y el estado del usuario autenticado.</summary>
public record SubjectDto(
    Guid Id,
    string Name,
    string Code,
    int Year,
    IReadOnlyList<UnitDto> Units,
    /// <summary>Indica si el usuario autenticado la marcó como "estoy cursando".</summary>
    bool IsMine = false,
    /// <summary>Indica si el usuario autenticado la marcó como aprobada.</summary>
    bool IsApproved = false,
    /// <summary>Nota final con la que se aprobó la materia, si corresponde.</summary>
    int? Grade = null);
