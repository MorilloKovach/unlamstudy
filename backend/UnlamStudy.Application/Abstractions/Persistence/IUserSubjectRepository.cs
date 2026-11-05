using UnlamStudy.Domain.Entities;

namespace UnlamStudy.Application.Abstractions.Persistence;

/// <summary>Acceso a la persistencia de las materias que cursa cada usuario.</summary>
public interface IUserSubjectRepository
{
    /// <summary>Devuelve los Ids de las materias que el usuario marcó como "estoy cursando".</summary>
    Task<IReadOnlyList<Guid>> GetSubjectIdsByUserAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<UserSubject?> GetAsync(Guid userId, Guid subjectId, CancellationToken cancellationToken = default);

    Task AddAsync(UserSubject userSubject, CancellationToken cancellationToken = default);

    Task RemoveAsync(UserSubject userSubject, CancellationToken cancellationToken = default);
}
