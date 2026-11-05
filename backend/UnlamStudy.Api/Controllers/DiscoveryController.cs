using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UnlamStudy.Application.Abstractions.Services;
using UnlamStudy.Application.Dtos.Discovery;

namespace UnlamStudy.Api.Controllers;

[ApiController]
[Route("api/discovery")]
public class DiscoveryController : ControllerBase
{
    private readonly IDiscoveryService _discoveryService;

    public DiscoveryController(IDiscoveryService discoveryService)
    {
        _discoveryService = discoveryService ?? throw new ArgumentNullException(nameof(discoveryService));
    }

    /// <summary>Métricas públicas de la plataforma para la portada.</summary>
    [HttpGet("stats")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PlatformStatsDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<PlatformStatsDto>> GetStats(CancellationToken cancellationToken)
    {
        var stats = await _discoveryService.GetStatsAsync(cancellationToken);
        return Ok(stats);
    }

    /// <summary>Ranking de estudiantes ordenado por reputación.</summary>
    [HttpGet("leaderboard")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<LeaderboardEntryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<LeaderboardEntryDto>>> GetLeaderboard(
        [FromQuery] int take,
        CancellationToken cancellationToken)
    {
        var leaderboard = await _discoveryService.GetLeaderboardAsync(take <= 0 ? 10 : take, cancellationToken);
        return Ok(leaderboard);
    }

    /// <summary>Búsqueda global de materias, guías, exámenes y recursos.</summary>
    [HttpGet("search")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(SearchResultsDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<SearchResultsDto>> Search(
        [FromQuery] string? q,
        [FromQuery] int limit,
        CancellationToken cancellationToken)
    {
        var results = await _discoveryService.SearchAsync(
            q ?? string.Empty,
            limit <= 0 ? 6 : limit,
            cancellationToken);

        return Ok(results);
    }
}
