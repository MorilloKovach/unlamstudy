using UnlamStudy.Domain.Entities;

namespace UnlamStudy.Application.Abstractions.Persistence;

/// <summary>Acceso a la persistencia de los intentos de examen.</summary>
public interface IExamAttemptRepository
{
    Task AddAsync(ExamAttempt attempt, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ExamAttempt>> GetByUserAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);
}
