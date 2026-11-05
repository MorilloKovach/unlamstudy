using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UnlamStudy.Api.Extensions;
using UnlamStudy.Application.Abstractions.Services;
using UnlamStudy.Application.Dtos.Discovery;

namespace UnlamStudy.Api.Controllers;

[ApiController]
[Route("api/subjects")]
public class SubjectOverviewController : ControllerBase
{
    private readonly IDiscoveryService _discoveryService;

    public SubjectOverviewController(IDiscoveryService discoveryService)
    {
        _discoveryService = discoveryService ?? throw new ArgumentNullException(nameof(discoveryService));
    }

    /// <summary>
    /// Vista completa de una materia: métricas, unidades y progreso del usuario si hay sesión.
    /// </summary>
    [HttpGet("{subjectId:guid}/overview")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(SubjectOverviewDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SubjectOverviewDto>> GetOverview(
        Guid subjectId,
        CancellationToken cancellationToken)
    {
        var overview = await _discoveryService.GetSubjectOverviewAsync(
            subjectId,
            User.GetUserIdOrNull(),
            cancellationToken);

        return Ok(overview);
    }
}
