using UnlamStudy.Application.Abstractions.Persistence;
using UnlamStudy.Application.Abstractions.Security;
using UnlamStudy.Application.Abstractions.Services;
using UnlamStudy.Domain.Entities;
using UnlamStudy.Domain.Enums;

namespace UnlamStudy.Application.Services;

/// <inheritdoc cref="IIdentitySeeder" />
public class IdentitySeeder : IIdentitySeeder
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;

    public IdentitySeeder(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        _passwordHasher = passwordHasher ?? throw new ArgumentNullException(nameof(passwordHasher));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<bool> EnsureUserAsync(
        string email,
        string password,
        string fullName,
        UserRole role,
        CancellationToken cancellationToken = default)
    {
        var normalizedEmail = (email ?? string.Empty).Trim().ToLowerInvariant();

        var existing = await _userRepository.GetByEmailAsync(normalizedEmail, cancellationToken);

        if (existing is not null)
        {
            // Nunca se promueve un usuario existente automáticamente: un cambio de rol
            // debe ser una acción administrativa explícita.
            return false;
        }

        var user = new User(
            Guid.NewGuid(),
            normalizedEmail,
            _passwordHasher.Hash(password),
            fullName,
            role);

        await _userRepository.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
