namespace UnlamStudy.Application.Dtos.Auth;

/// <summary>Datos necesarios para registrar un nuevo alumno.</summary>
public record RegisterRequestDto(string Email, string Password, string FullName);
