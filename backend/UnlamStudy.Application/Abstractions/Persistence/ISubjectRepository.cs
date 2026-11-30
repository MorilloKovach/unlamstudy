using UnlamStudy.Domain.Entities;

namespace UnlamStudy.Application.Abstractions.Persistence;

/// <summary>Acceso a la persistencia de materias y sus unidades.</summary>
public interface ISubjectRepository
{
    Task<Subject?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Subject>> GetByYearAsync(int year, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Subject>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<bool> AnyAsync(CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);

    Task<int> CountUnitsAsync(CancellationToken cancellationToken = default);

    /// <summary>Busca una unidad por Id para validar que exista antes de crear contenido.</summary>
    Task<Unit?> GetUnitAsync(Guid unitId, CancellationToken cancellationToken = default);

    Task AddRangeAsync(IEnumerable<Subject> subjects, CancellationToken cancellationToken = default);

    /// <summary>Registra una unidad nueva de una materia ya persistida para que se inserte al guardar.</summary>
    Task AddUnitAsync(Unit unit, CancellationToken cancellationToken = default);

    /// <summary>Marca una unidad persistida para eliminarla al guardar.</summary>
    Task RemoveUnitAsync(Unit unit, CancellationToken cancellationToken = default);
}
