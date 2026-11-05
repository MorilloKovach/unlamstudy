using UnlamStudy.Domain.Entities;
using UnlamStudy.Domain.Enums;

namespace UnlamStudy.Application.Abstractions.Persistence;

/// <summary>Acceso a la persistencia de guías de estudio.</summary>
public interface IStudyGuideRepository
{
    Task<StudyGuide?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<StudyGuide>> GetBySubjectAsync(Guid subjectId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<StudyGuide>> GetByStatusAsync(GuideStatus status, CancellationToken cancellationToken = default);

    Task<bool> AnyAsync(CancellationToken cancellationToken = default);

    /// <summary>Aportes cargados por un usuario, en cualquier estado.</summary>
    Task<IReadOnlyList<StudyGuide>> GetByUploaderAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<int> CountByStatusAsync(GuideStatus status, CancellationToken cancellationToken = default);

    Task AddAsync(StudyGuide guide, CancellationToken cancellationToken = default);

    void Update(StudyGuide guide);
}
