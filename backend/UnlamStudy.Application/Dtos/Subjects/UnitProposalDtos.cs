using System.ComponentModel.DataAnnotations;
using UnlamStudy.Domain.Enums;

namespace UnlamStudy.Application.Dtos.Subjects;

/// <summary>Unidad individual dentro de una propuesta de estructura.</summary>
public record UnitProposalItemRequest(
    /// <summary>Unidad existente que se modifica, o null si la unidad es nueva.</summary>
    Guid? ExistingUnitId,
    [Range(1, 999, ErrorMessage = "El número de unidad debe estar entre 1 y 999.")]
    int UnitNumber,
    [Required(ErrorMessage = "El título de la unidad es obligatorio.")]
    [MaxLength(200, ErrorMessage = "El título de la unidad no puede superar los 200 caracteres.")]
    string Title);

/// <summary>
/// Datos para crear o reemplazar una propuesta de unidades. Si se incluyen unidades
/// existentes, se conservan sus Ids; las que no se incluyan y no tengan contenido
/// asociado se quitan al aprobarse.
/// </summary>
public record SaveUnitProposalDto(
    [Required(ErrorMessage = "La propuesta debe incluir al menos una unidad.")]
    [MinLength(1, ErrorMessage = "La propuesta debe incluir al menos una unidad.")]
    List<UnitProposalItemRequest> Units,
    [MaxLength(300, ErrorMessage = "El resumen del cambio no puede superar los 300 caracteres.")]
    string? ChangeSummary);

/// <summary>Unidad propuesta con referencia opcional a la unidad existente.</summary>
public record UnitProposalItemDto(
    Guid? ExistingUnitId,
    int UnitNumber,
    string Title);

/// <summary>Propuesta de estructura de unidades lista para el autor o la moderación.</summary>
public record UnitProposalDto(
    Guid Id,
    Guid SubjectId,
    string SubjectName,
    Guid AuthorId,
    string AuthorName,
    string? ChangeSummary,
    UnitProposalStatus Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    Guid? ReviewedById,
    DateTime? ReviewedAt,
    string? ReviewNote,
    IReadOnlyList<UnitProposalItemDto> Units);
