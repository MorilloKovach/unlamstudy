using UnlamStudy.Application.Abstractions.Persistence;

namespace UnlamStudy.Api.BackgroundServices;

/// <summary>
/// Limpia periódicamente desafíos OTP vencidos y registros de envío antiguos.
/// Evita que las tablas de autenticación crezcan sin límite.
/// </summary>
public sealed class OtpCleanupService : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromHours(6);
    private static readonly TimeSpan StartupDelay = TimeSpan.FromMinutes(1);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<OtpCleanupService> _logger;

    public OtpCleanupService(
        IServiceScopeFactory scopeFactory,
        TimeProvider timeProvider,
        ILogger<OtpCleanupService> logger)
    {
        _scopeFactory = scopeFactory ?? throw new ArgumentNullException(nameof(scopeFactory));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await Task.Delay(StartupDelay, stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                await CleanupAsync(stoppingToken);
                await Task.Delay(Interval, stoppingToken);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Apagado normal de la aplicación.
        }
    }

    private async Task CleanupAsync(CancellationToken cancellationToken)
    {
        try
        {
            await using var scope = _scopeFactory.CreateAsyncScope();
            var repository = scope.ServiceProvider.GetRequiredService<IAuthChallengeRepository>();
            var now = _timeProvider.GetUtcNow().UtcDateTime;

            var deletedChallenges = await repository.DeleteExpiredAsync(
                now.AddDays(-1),
                cancellationToken);
            var deletedLogs = await repository.DeleteRequestLogsBeforeAsync(
                now.AddDays(-30),
                cancellationToken);

            if (deletedChallenges > 0 || deletedLogs > 0)
            {
                _logger.LogInformation(
                    "Limpieza OTP: {Challenges} desafíos vencidos y {Logs} registros antiguos eliminados.",
                    deletedChallenges,
                    deletedLogs);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogWarning(exception, "No se pudo completar la limpieza de datos OTP.");
        }
    }
}
