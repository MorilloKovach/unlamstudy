using UnlamStudy.Application.Dtos.Subjects;

namespace UnlamStudy.Application.Abstractions.Services;

/// <summary>Casos de uso sobre materias y unidades.</summary>
public interface ISubjectService
{
    /// <summary>
    /// Lista las materias de un año. Si se indica <paramref name="userId"/>, marca con
    /// <c>IsMine</c> las que el usuario registró como "estoy cursando".
    /// </summary>
    Task<IReadOnlyList<SubjectDto>> GetSubjectsByYearAsync(
        int year,
        Guid? userId = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UnitDto>> GetUnitsBySubjectAsync(Guid subjectId, CancellationToken cancellationToken = default);

    /// <summary>Agrega la materia a "Mis materias" del usuario (operación idempotente).</summary>
    Task AddMySubjectAsync(Guid userId, Guid subjectId, CancellationToken cancellationToken = default);

    /// <summary>Quita la materia de "Mis materias" del usuario (operación idempotente).</summary>
    Task RemoveMySubjectAsync(Guid userId, Guid subjectId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Marca la materia como aprobada con su nota final. Si el usuario todavía no
    /// la tenía en "Mis materias", la agrega automáticamente.
    /// </summary>
    Task MarkMySubjectApprovedAsync(
        Guid userId,
        Guid subjectId,
        int grade,
        CancellationToken cancellationToken = default);

    /// <summary>Elimina la aprobación y la nota de una materia del usuario.</summary>
    Task ClearMySubjectApprovalAsync(
        Guid userId,
        Guid subjectId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SubjectDto>> SeedFirstYearSubjectsAsync(CancellationToken cancellationToken = default);
}
