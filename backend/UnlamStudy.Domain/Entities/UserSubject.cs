using UnlamStudy.Domain.Exceptions;

namespace UnlamStudy.Domain.Entities;

/// <summary>
/// Materia que un usuario marcó como "estoy cursando". Le permite destacarla
/// primero en su listado personal ("Mis materias") y, cuando la aprueba,
/// guardar la nota obtenida para calcular su promedio.
/// </summary>
public class UserSubject
{
    public const int MinimumApprovedGrade = 4;
    public const int MaximumGrade = 10;

    public Guid Id { get; private set; }

    public Guid UserId { get; private set; }

    public Guid SubjectId { get; private set; }

    public DateTime CreatedAt { get; private set; }

    /// <summary>Nota final con la que se aprobó la materia, o null si sigue pendiente.</summary>
    public int? Grade { get; private set; }

    /// <summary>Fecha en la que se registró la aprobación, o null si sigue pendiente.</summary>
    public DateTime? ApprovedAt { get; private set; }

    /// <summary>Indica si la materia fue marcada como aprobada.</summary>
    public bool IsApproved => Grade.HasValue;

    // Constructor requerido por EF Core.
    private UserSubject()
    {
    }

    public UserSubject(Guid id, Guid userId, Guid subjectId, DateTime? createdAt = null)
    {
        if (id == Guid.Empty)
        {
            throw new DomainException("El Id de la materia del usuario no puede ser un Guid vacío.");
        }

        if (userId == Guid.Empty)
        {
            throw new DomainException("El Id del usuario no puede ser un Guid vacío.");
        }

        if (subjectId == Guid.Empty)
        {
            throw new DomainException("El Id de la materia no puede ser un Guid vacío.");
        }

        Id = id;
        UserId = userId;
        SubjectId = subjectId;
        CreatedAt = createdAt ?? DateTime.UtcNow;
    }

    /// <summary>Marca la materia como aprobada con la nota final obtenida.</summary>
    public void MarkApproved(int grade, DateTime? approvedAt = null)
    {
        if (grade is < MinimumApprovedGrade or > MaximumGrade)
        {
            throw new DomainException(
                $"La nota debe estar entre {MinimumApprovedGrade} y {MaximumGrade}.");
        }

        var timestamp = approvedAt ?? DateTime.UtcNow;
        if (timestamp.Kind != DateTimeKind.Utc)
        {
            timestamp = timestamp.ToUniversalTime();
        }

        Grade = grade;
        ApprovedAt = timestamp;
    }

    /// <summary>Vuelve la materia al estado pendiente y elimina la nota guardada.</summary>
    public void ClearApproval()
    {
        Grade = null;
        ApprovedAt = null;
    }
}
