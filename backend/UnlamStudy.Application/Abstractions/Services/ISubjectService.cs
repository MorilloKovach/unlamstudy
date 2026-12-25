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

    /// <summary>
    /// Lista todas las materias del plan. Si se indica <paramref name="userId"/>,
    /// marca cuáles están en curso y cuáles fueron aprobadas.
    /// </summary>
    Task<IReadOnlyList<SubjectDto>> GetAllSubjectsAsync(
        Guid? userId = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UnitDto>> GetUnitsBySubjectAsync(Guid subjectId, CancellationToken cancellationToken = default);

    /// <summary>Agrega la materia a "Mis materias" del usuario (operación idempotente).</summary>
    Task AddMySubjectAsync(Guid userId, Guid subjectId, CancellationToken cancellationToken = default);

    /// <summary>Quita la materia de "Mis materias" del usuario (operación idempotente).</summary>
    Task RemoveMySubjectAsync(Guid userId, Guid subjectId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Marca la materia como aprobada, con o sin nota final. No hace falta que la
    /// materia esté antes en "Mis materias". Si ya estaba aprobada, actualiza la nota.
    /// </summary>
    Task MarkMySubjectApprovedAsync(
        Guid userId,
        Guid subjectId,
        int? grade,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Elimina la aprobación. La materia queda libre: no pasa automáticamente a
    /// "Mis materias" y debe agregarse explícitamente si se vuelve a cursar.
    /// </summary>
    Task ClearMySubjectApprovalAsync(
        Guid userId,
        Guid subjectId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SubjectDto>> SeedFirstYearSubjectsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Carga de forma idempotente todas las materias del plan vigente (1.º a 5.º año),
    /// insertando únicamente las que todavía no existen según su código.
    /// </summary>
    Task<IReadOnlyList<SubjectDto>> SeedAllSubjectsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Sincroniza de forma idempotente las correlatividades oficiales del plan vigente,
    /// agregando las faltantes y eliminando las que ya no correspondan.
    /// </summary>
    Task<int> SyncPrerequisitesAsync(CancellationToken cancellationToken = default);
}
