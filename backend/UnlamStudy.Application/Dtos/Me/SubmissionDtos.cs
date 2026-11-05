namespace UnlamStudy.Application.Dtos.Me;

/// <summary>Aporte del usuario (recurso, examen o guía) con su estado de moderación.</summary>
public record MySubmissionDto(
    Guid Id,
    string Kind,
    Guid SubjectId,
    string SubjectName,
    string Title,
    string Status,
    DateTime CreatedAt,
    DateTime? ReviewedAt,
    string? ReviewNote);

/// <summary>Listado de aportes del usuario autenticado.</summary>
public record MySubmissionsDto(
    int Approved,
    int Pending,
    int Rejected,
    IReadOnlyList<MySubmissionDto> Items);
