using UnlamStudy.Domain.Entities;
using UnlamStudy.Domain.Enums;

namespace UnlamStudy.Application.Abstractions.Persistence;

/// <summary>Acceso a la persistencia de exámenes.</summary>
public interface IExamRepository
{
    Task<Exam?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Exam>> GetBySubjectAsync(Guid subjectId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Exam>> GetByStatusAsync(ExamStatus status, CancellationToken cancellationToken = default);

    Task<bool> AnyAsync(CancellationToken cancellationToken = default);

    /// <summary>Aportes cargados por un usuario, en cualquier estado.</summary>
    Task<IReadOnlyList<Exam>> GetByUploaderAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<int> CountByStatusAsync(ExamStatus status, CancellationToken cancellationToken = default);

    Task AddAsync(Exam exam, CancellationToken cancellationToken = default);

    void Update(Exam exam);
}
