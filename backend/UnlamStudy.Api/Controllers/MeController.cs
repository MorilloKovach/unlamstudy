using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UnlamStudy.Api.Extensions;
using UnlamStudy.Application.Abstractions.Services;
using UnlamStudy.Application.Dtos.Me;

namespace UnlamStudy.Api.Controllers;

[ApiController]
[Route("api/me")]
[Authorize]
public class MeController : ControllerBase
{
    private readonly IProfileService _profileService;
    private readonly IActivityService _activityService;

    public MeController(IProfileService profileService, IActivityService activityService)
    {
        _profileService = profileService ?? throw new ArgumentNullException(nameof(profileService));
        _activityService = activityService ?? throw new ArgumentNullException(nameof(activityService));
    }

    /// <summary>Devuelve los datos del perfil del usuario autenticado.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UserProfileDto>> GetProfile(CancellationToken cancellationToken)
    {
        var profile = await _profileService.GetProfileAsync(User.GetUserId(), cancellationToken);
        return Ok(profile);
    }

    /// <summary>Actualiza los datos editables del perfil.</summary>
    [HttpPut]
    [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UserProfileDto>> UpdateProfile(
        [FromBody] UpdateProfileRequestDto request,
        CancellationToken cancellationToken)
    {
        var profile = await _profileService.UpdateProfileAsync(User.GetUserId(), request, cancellationToken);
        return Ok(profile);
    }

    /// <summary>Cambia la contraseña del usuario autenticado.</summary>
    [HttpPut("password")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ChangePassword(
        [FromBody] ChangePasswordRequestDto request,
        CancellationToken cancellationToken)
    {
        await _profileService.ChangePasswordAsync(User.GetUserId(), request, cancellationToken);
        return NoContent();
    }

    /// <summary>Devuelve el historial de estudio y el progreso por materia.</summary>
    [HttpGet("activity")]
    [ProducesResponseType(typeof(MyActivityDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<MyActivityDto>> GetActivity(CancellationToken cancellationToken)
    {
        var activity = await _activityService.GetMyActivityAsync(User.GetUserId(), cancellationToken);
        return Ok(activity);
    }

    /// <summary>Lista los aportes del usuario con su estado de moderación.</summary>
    [HttpGet("submissions")]
    [ProducesResponseType(typeof(MySubmissionsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<MySubmissionsDto>> GetSubmissions(CancellationToken cancellationToken)
    {
        var submissions = await _profileService.GetMySubmissionsAsync(User.GetUserId(), cancellationToken);
        return Ok(submissions);
    }
}
