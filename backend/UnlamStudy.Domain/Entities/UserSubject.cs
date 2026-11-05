using UnlamStudy.Domain.Exceptions;

namespace UnlamStudy.Domain.Entities;

/// <summary>
/// Materia que un usuario marcó como "estoy cursando". Le permite destacarla
/// primero en su listado personal ("Mis materias").
/// </summary>
public class UserSubject
{
    public Guid Id { get; private set; }

    public Guid UserId { get; private set; }

    public Guid SubjectId { get; private set; }

    public DateTime CreatedAt { get; private set; }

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
}
