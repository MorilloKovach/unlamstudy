using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using UnlamStudy.Infrastructure.Persistence;

namespace UnlamStudy.Api.Health;

/// <summary>Verifica que la API pueda comunicarse con PostgreSQL.</summary>
public class DatabaseHealthCheck : IHealthCheck
{
    private readonly ApplicationDbContext _dbContext;

    public DatabaseHealthCheck(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await _dbContext.Database.CanConnectAsync(cancellationToken)
                ? HealthCheckResult.Healthy("La base de datos responde correctamente.")
                : HealthCheckResult.Unhealthy("No se pudo establecer conexión con la base de datos.");
        }
        catch (Exception exception)
        {
            return HealthCheckResult.Unhealthy("Error al consultar la base de datos.", exception);
        }
    }
}
