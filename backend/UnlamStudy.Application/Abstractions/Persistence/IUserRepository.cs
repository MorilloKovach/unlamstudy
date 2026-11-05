using UnlamStudy.Domain.Entities;

namespace UnlamStudy.Application.Abstractions.Persistence;

/// <summary>Acceso a la persistencia de usuarios.</summary>
public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

    Task AddAsync(User user, CancellationToken cancellationToken = default);

    void Update(User user);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    /// <summary>Devuelve los usuarios con más reputación, para el ranking.</summary>
    Task<IReadOnlyList<User>> GetTopByReputationAsync(int take, CancellationToken cancellationToken = default);
}
