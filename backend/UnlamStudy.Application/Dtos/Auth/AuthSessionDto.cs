using UnlamStudy.Domain.Entities;

namespace UnlamStudy.Application.Dtos.Auth;

/// <summary>Datos públicos de la cuenta autenticada.</summary>
public record AuthUserDto(
    Guid UserId,
    string Email,
    string FullName,
    string Role,
    int ReputationPoints);

/// <summary>Respuesta segura de sesión: nunca incluye el JWT.</summary>
public record AuthSessionDto(AuthUserDto User, string CsrfToken);

/// <summary>Resultado interno usado por el controlador para escribir la cookie de sesión.</summary>
public record AuthTokenResultDto(AuthUserDto User, string Token, string CsrfToken);

/// <summary>
/// Resultado del login con credenciales: o bien hace falta un código, o bien la
/// última verificación es reciente y se emite la sesión directamente.
/// </summary>
public record LoginResultDto(AuthChallengeResponseDto? Challenge, AuthTokenResultDto? Session);

/// <summary>Respuesta al iniciar un registro o login: se envió un código por correo.</summary>
public record AuthChallengeResponseDto(
    string ChallengeId,
    string Email,
    DateTime ExpiresAt,
    int ResendAfterSeconds);

/// <summary>Código ingresado por el usuario para completar un desafío.</summary>
public record VerifyOtpRequestDto(string ChallengeId, string Code);

/// <summary>Pedido de reenvío de un código existente.</summary>
public record ResendOtpRequestDto(string ChallengeId);
