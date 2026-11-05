using System.ComponentModel.DataAnnotations;

namespace UnlamStudy.Application.Dtos.Moderation;

/// <summary>Motivo opcional que el moderador deja al rechazar un aporte.</summary>
public record RejectItemDto(
    [property: MaxLength(500, ErrorMessage = "El motivo no puede superar los 500 caracteres.")]
    string? Reason);
