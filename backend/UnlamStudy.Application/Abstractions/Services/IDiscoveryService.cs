using UnlamStudy.Application.Dtos.Discovery;

namespace UnlamStudy.Application.Abstractions.Services;

/// <summary>Estadísticas públicas, ranking, búsqueda global y vista de materia.</summary>
public interface IDiscoveryService
{
    Task<PlatformStatsDto> GetStatsAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LeaderboardEntryDto>> GetLeaderboardAsync(
        int take = 10,
        CancellationToken cancellationToken = default);

    Task<SearchResultsDto> SearchAsync(
        string query,
        int limitPerKind = 6,
        CancellationToken cancellationToken = default);

    Task<SubjectOverviewDto> GetSubjectOverviewAsync(
        Guid subjectId,
        Guid? userId = null,
        CancellationToken cancellationToken = default);
}
