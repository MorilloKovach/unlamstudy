using UnlamStudy.Domain.Exceptions;

namespace UnlamStudy.Domain.Entities;

/// <summary>
/// Materia que un usuario marcó como "estoy cursando" o como aprobada. Ambos
/// estados son excluyentes: una materia aprobada no se muestra como cursando y,
/// si se quita la aprobación, la materia queda libre sin volver a cursando.
/// La nota final es opcional; cuando existe, se usa para calcular el promedio.
/// </summary>
public class UserSubject
{
    public const int MinimumApprovedGrade = 4;
    public const int MaximumGrade = 10;

    public Guid Id { get; private set; }

    public Guid UserId { get; private set; }

    public Guid SubjectId { get; private set; }

    public DateTime CreatedAt { get; private set; }

    /// <summary>Nota final entera con la que se aprobó la materia, o null si aún no se cargó.</summary>
    public int? Grade { get; private set; }

    /// <summary>Fecha en la que se registró la aprobación, o null si la materia está pendiente o en curso.</summary>
    public DateTime? ApprovedAt { get; private set; }

    /// <summary>Indica si la materia fue marcada como aprobada, haya nota o no.</summary>
    public bool IsApproved => ApprovedAt.HasValue;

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

    /// <summary>
    /// Marca la materia como aprobada. La nota es opcional: puede cargarse ahora
    /// o más adelante mediante <see cref="SetGrade"/>.
    /// </summary>
    public void MarkApproved(int? grade = null, DateTime? approvedAt = null)
    {
        EnsureValidGrade(grade);

        var timestamp = approvedAt ?? DateTime.UtcNow;
        if (timestamp.Kind != DateTimeKind.Utc)
        {
            timestamp = timestamp.ToUniversalTime();
        }

        Grade = grade;
        ApprovedAt = timestamp;
    }

    /// <summary>
    /// Actualiza la nota final de una materia ya aprobada sin modificar la fecha
    /// de aprobación. Permite dejarla sin nota pasando <c>null</c>.
    /// </summary>
    public void SetGrade(int? grade)
    {
        if (!IsApproved)
        {
            throw new DomainException("La materia todavía no está marcada como aprobada.");
        }

        EnsureValidGrade(grade);
        Grade = grade;
    }

    private static void EnsureValidGrade(int? grade)
    {
        if (grade is not null && grade is < MinimumApprovedGrade or > MaximumGrade)
        {
            throw new DomainException(
                $"La nota debe ser un número entero entre {MinimumApprovedGrade} y {MaximumGrade}.");
        }
    }
}
