using UnlamStudy.Domain.Exceptions;

namespace UnlamStudy.Domain.Entities;

/// <summary>
/// Unidad temática perteneciente a una materia.
/// </summary>
public class Unit
{
    public Guid Id { get; private set; }

    public Guid SubjectId { get; private set; }

    public int UnitNumber { get; private set; }

    public string Title { get; private set; } = string.Empty;

    // Navegación.
    public Subject? Subject { get; private set; }

    // Constructor requerido por EF Core.
    private Unit()
    {
    }

    public Unit(Guid id, Guid subjectId, int unitNumber, string title)
    {
        if (id == Guid.Empty)
        {
            throw new DomainException("El Id de la unidad no puede ser un Guid vacío.");
        }

        if (subjectId == Guid.Empty)
        {
            throw new DomainException("La unidad debe pertenecer a una materia.");
        }

        if (unitNumber <= 0)
        {
            throw new DomainException("El número de unidad debe ser mayor a cero.");
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("El título de la unidad es obligatorio.");
        }

        Id = id;
        SubjectId = subjectId;
        UnitNumber = unitNumber;
        Title = title.Trim();
    }

    internal void AttachTo(Subject subject)
    {
        Subject = subject ?? throw new DomainException("La materia no puede ser nula.");
        SubjectId = subject.Id;
    }

    /// <summary>
    /// Actualiza el título de la unidad (por ejemplo, al sincronizar con el cronograma de la materia).
    /// </summary>
    public void Rename(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("El título de la unidad es obligatorio.");
        }

        Title = title.Trim();
    }

    /// <summary>
    /// Cambia el número de la unidad. La unicidad dentro de la materia se valida en
    /// el servicio que aplica la estructura completa, porque un reordenamiento puede
    /// necesitar numeraciones temporales.
    /// </summary>
    public void MoveTo(int unitNumber)
    {
        if (unitNumber <= 0)
        {
            throw new DomainException("El número de unidad debe ser mayor a cero.");
        }

        UnitNumber = unitNumber;
    }
}
