using UnlamStudy.Application.Dtos.Auth;

namespace UnlamStudy.Application.Abstractions.Services;

/// <summary>Casos de uso de autenticación con código de un solo uso.</summary>
public interface IAuthService
{
    /// <summary>Valida los datos y envía un código para completar el registro.</summary>
    Task<AuthChallengeResponseDto> RegisterAsync(
        RegisterRequestDto request,
        string? ipAddress = null,
        CancellationToken cancellationToken = default);

    /// <summary>Verifica el código y crea la cuenta.</summary>
    Task<AuthTokenResultDto> VerifyRegistrationAsync(
        VerifyOtpRequestDto request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Valida email y contraseña. Si la última verificación por correo está dentro
    /// de la ventana configurada emite la sesión directamente; si no, envía un código.
    /// </summary>
    Task<LoginResultDto> LoginAsync(
        LoginRequestDto request,
        string? ipAddress = null,
        CancellationToken cancellationToken = default);

    /// <summary>Verifica el código de inicio de sesión.</summary>
    Task<AuthTokenResultDto> VerifyLoginAsync(
        VerifyOtpRequestDto request,
        CancellationToken cancellationToken = default);

    /// <summary>Reenvía el código de un desafío vigente.</summary>
    Task<AuthChallengeResponseDto> ResendAsync(
        ResendOtpRequestDto request,
        string? ipAddress = null,
        CancellationToken cancellationToken = default);

    /// <summary>Devuelve los datos de la sesión vigente.</summary>
    Task<AuthSessionDto> GetSessionAsync(
        Guid userId,
        string csrfToken,
        CancellationToken cancellationToken = default);
}
