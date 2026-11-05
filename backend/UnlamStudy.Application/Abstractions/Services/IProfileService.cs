using UnlamStudy.Application.Dtos.Me;

namespace UnlamStudy.Application.Abstractions.Services;

/// <summary>Casos de uso del perfil del usuario autenticado.</summary>
public interface IProfileService
{
    Task<UserProfileDto> GetProfileAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<UserProfileDto> UpdateProfileAsync(
        Guid userId,
        UpdateProfileRequestDto request,
        CancellationToken cancellationToken = default);

    Task ChangePasswordAsync(
        Guid userId,
        ChangePasswordRequestDto request,
        CancellationToken cancellationToken = default);

    /// <summary>Devuelve todos los aportes del usuario con su estado de moderación.</summary>
    Task<MySubmissionsDto> GetMySubmissionsAsync(Guid userId, CancellationToken cancellationToken = default);
}
