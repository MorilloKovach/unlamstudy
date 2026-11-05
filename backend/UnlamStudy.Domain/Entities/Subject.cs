using UnlamStudy.Domain.Exceptions;

namespace UnlamStudy.Domain.Entities;

/// <summary>
/// Materia de la carrera. Agrupa unidades temáticas.
/// </summary>
public class Subject
{
    private readonly List<Unit> _units = new();

    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Code { get; private set; } = string.Empty;

    /// <summary>Año de la carrera en la que se cursa la materia.</summary>
    public int Year { get; private set; }

    public IReadOnlyCollection<Unit> Units => _units.AsReadOnly();

    // Constructor requerido por EF Core.
    private Subject()
    {
    }

    public Subject(Guid id, string name, string code, int year)
    {
        if (id == Guid.Empty)
        {
            throw new DomainException("El Id de la materia no puede ser un Guid vacío.");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("El nombre de la materia es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(code))
        {
            throw new DomainException("El código de la materia es obligatorio.");
        }

        if (year <= 0)
        {
            throw new DomainException("El año de la materia debe ser mayor a cero.");
        }

        Id = id;
        Name = name.Trim();
        Code = code.Trim().ToUpperInvariant();
        Year = year;
    }

    /// <summary>
    /// Agrega una unidad temática a la materia validando que no se repita el número.
    /// </summary>
    public Unit AddUnit(int unitNumber, string title)
    {
        if (_units.Any(u => u.UnitNumber == unitNumber))
        {
            throw new DomainException(
                $"La materia '{Name}' ya contiene la unidad número {unitNumber}.");
        }

        var unit = new Unit(Guid.NewGuid(), Id, unitNumber, title);
        unit.AttachTo(this);
        _units.Add(unit);
        return unit;
    }

    /// <summary>
    /// Quita una unidad temática de la materia (por ejemplo, al sincronizar con el cronograma).
    /// </summary>
    public void RemoveUnit(Unit unit)
    {
        if (unit is null)
        {
            throw new DomainException("La unidad no puede ser nula.");
        }

        if (!_units.Remove(unit))
        {
            throw new DomainException(
                $"La unidad número {unit.UnitNumber} no pertenece a la materia '{Name}'.");
        }
    }
}
