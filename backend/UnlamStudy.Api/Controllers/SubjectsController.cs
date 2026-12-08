using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UnlamStudy.Api.Extensions;
using UnlamStudy.Application.Abstractions.Services;
using UnlamStudy.Application.Dtos.Subjects;

namespace UnlamStudy.Api.Controllers;

[ApiController]
[Route("api/subjects")]
public class SubjectsController : ControllerBase
{
    private const int DefaultYear = 1;

    private readonly ISubjectService _subjectService;

    public SubjectsController(ISubjectService subjectService)
    {
        _subjectService = subjectService ?? throw new ArgumentNullException(nameof(subjectService));
    }

    /// <summary>
    /// Lista las materias (por defecto las de primer año) con sus unidades.
    /// Si hay sesión iniciada, marca cuáles registró el usuario como "estoy cursando".
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<SubjectDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<SubjectDto>>> GetSubjects(
        [FromQuery] int year,
        CancellationToken cancellationToken)
    {
        var subjects = await _subjectService.GetSubjectsByYearAsync(
            year <= 0 ? DefaultYear : year,
            User.GetUserIdOrNull(),
            cancellationToken);

        return Ok(subjects);
    }

    /// <summary>
    /// Lista todas las materias del plan. Si hay sesión iniciada, marca cuáles
    /// están en curso ("Mis materias") y cuáles fueron aprobadas.
    /// </summary>
    [HttpGet("all")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<SubjectDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<SubjectDto>>> GetAllSubjects(
        CancellationToken cancellationToken)
    {
        var subjects = await _subjectService.GetAllSubjectsAsync(
            User.GetUserIdOrNull(),
            cancellationToken);

        return Ok(subjects);
    }

    /// <summary>Lista las unidades temáticas de una materia.</summary>
    [HttpGet("{id:guid}/units")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<UnitDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<UnitDto>>> GetUnits(
        Guid id,
        CancellationToken cancellationToken)
    {
        var units = await _subjectService.GetUnitsBySubjectAsync(id, cancellationToken);
        return Ok(units);
    }

    /// <summary>Agrega la materia a "Mis materias" del usuario autenticado.</summary>
    [HttpPost("{id:guid}/mine")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> AddToMine(Guid id, CancellationToken cancellationToken)
    {
        await _subjectService.AddMySubjectAsync(User.GetUserId(), id, cancellationToken);
        return NoContent();
    }

    /// <summary>Quita la materia de "Mis materias" del usuario autenticado.</summary>
    [HttpDelete("{id:guid}/mine")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RemoveFromMine(Guid id, CancellationToken cancellationToken)
    {
        await _subjectService.RemoveMySubjectAsync(User.GetUserId(), id, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Marca la materia como aprobada, con o sin nota final. Si ya estaba aprobada,
    /// actualiza la nota sin desaprobar la materia.
    /// </summary>
    [HttpPut("{id:guid}/approval")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> MarkApproved(
        Guid id,
        [FromBody] MarkSubjectApprovedRequestDto request,
        CancellationToken cancellationToken)
    {
        await _subjectService.MarkMySubjectApprovedAsync(
            User.GetUserId(),
            id,
            request.Grade,
            cancellationToken);
        return NoContent();
    }

    /// <summary>Quita la aprobación; la materia queda libre, sin volver a "Mis materias".</summary>
    [HttpDelete("{id:guid}/approval")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ClearApproval(Guid id, CancellationToken cancellationToken)
    {
        await _subjectService.ClearMySubjectApprovalAsync(User.GetUserId(), id, cancellationToken);
        return NoContent();
    }
}
