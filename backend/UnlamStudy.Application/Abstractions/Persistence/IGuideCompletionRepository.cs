using UnlamStudy.Domain.Entities;

namespace UnlamStudy.Application.Abstractions.Persistence;

/// <summary>Acceso a la persistencia de las guías completadas por los alumnos.</summary>
public interface IGuideCompletionRepository
{
    Task AddAsync(GuideCompletion completion, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<GuideCompletion>> GetByUserAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);
}
