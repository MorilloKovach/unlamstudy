using System.ComponentModel.DataAnnotations;

namespace UnlamStudy.Application.Dtos.Me;

/// <summary>Materia aprobada por el usuario, con su nota final opcional.</summary>
public record ApprovedSubjectDto(
    Guid SubjectId,
    string Name,
    string Code,
    int Year,
    int? Grade,
    DateTime ApprovedAt);

/// <summary>Perfil del usuario autenticado con sus datos y el resumen de sus aportes.</summary>
public record UserProfileDto(
    Guid Id,
    string Email,
    string FullName,
    string Role,
    int ReputationPoints,
    DateTime CreatedAt,
    int ApprovedContributions,
    int PendingContributions,
    int RejectedContributions,
    int ApprovedSubjectCount,
    double? AverageSubjectGrade,
    IReadOnlyList<ApprovedSubjectDto> ApprovedSubjects);

/// <summary>Datos editables del perfil.</summary>
public record UpdateProfileRequestDto(
    [Required(ErrorMessage = "El nombre completo es obligatorio.")]
    [MaxLength(200, ErrorMessage = "El nombre completo no puede superar los 200 caracteres.")]
    string FullName);

/// <summary>Solicitud de cambio de contraseña.</summary>
public record ChangePasswordRequestDto(string CurrentPassword, string NewPassword);
