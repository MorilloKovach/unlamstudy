using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UnlamStudy.Api.Extensions;
using UnlamStudy.Application.Abstractions.Services;
using UnlamStudy.Application.Dtos.Resources;

namespace UnlamStudy.Api.Controllers;

[ApiController]
[Route("api/resources")]
[Authorize]
public class ResourcesController : ControllerBase
{
    private readonly IResourceService _resourceService;

    public ResourcesController(IResourceService resourceService)
    {
        _resourceService = resourceService ?? throw new ArgumentNullException(nameof(resourceService));
    }

    /// <summary>Crea un recurso de estudio (queda en estado Pending hasta su moderación).</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ResourceDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ResourceDto>> Create(
        [FromBody] CreateResourceDto request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var resource = await _resourceService.CreateResourceAsync(request, userId, cancellationToken);

        return CreatedAtAction(nameof(GetByUnit), new { unitId = resource.UnitId }, resource);
    }

    /// <summary>Lista los recursos aprobados de una unidad.</summary>
    [HttpGet("unit/{unitId:guid}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<ResourceDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ResourceDto>>> GetByUnit(
        Guid unitId,
        CancellationToken cancellationToken)
    {
        var resources = await _resourceService.GetApprovedResourcesByUnitAsync(unitId, cancellationToken);
        return Ok(resources);
    }
}
