namespace UnlamStudy.Application.Abstractions.Persistence;

/// <summary>Confirma los cambios pendientes en la unidad de trabajo.</summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
