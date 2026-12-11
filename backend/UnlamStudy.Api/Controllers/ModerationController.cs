using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using UnlamStudy.Api.Extensions;
using UnlamStudy.Application.Abstractions.Services;
using UnlamStudy.Application.Dtos.Exams;
using UnlamStudy.Application.Dtos.Guides;
using UnlamStudy.Application.Dtos.Moderation;
using UnlamStudy.Application.Dtos.Resources;
using UnlamStudy.Application.Dtos.Subjects;

namespace UnlamStudy.Api.Controllers;

[ApiController]
[Route("api/moderation")]
[Authorize(Roles = "Moderator,Admin")]
public class ModerationController : ControllerBase
{
    private readonly IResourceService _resourceService;
    private readonly INoteService _noteService;
    private readonly IExamService _examService;
    private readonly IStudyGuideService _guideService;
    private readonly IUnitProposalService _unitProposalService;

    public ModerationController(
        IResourceService resourceService,
        INoteService noteService,
        IExamService examService,
        IStudyGuideService guideService,
        IUnitProposalService unitProposalService)
    {
        _resourceService = resourceService ?? throw new ArgumentNullException(nameof(resourceService));
        _noteService = noteService ?? throw new ArgumentNullException(nameof(noteService));
        _examService = examService ?? throw new ArgumentNullException(nameof(examService));
        _guideService = guideService ?? throw new ArgumentNullException(nameof(guideService));
        _unitProposalService = unitProposalService ?? throw new ArgumentNullException(nameof(unitProposalService));
    }

    /// <summary>Lista los recursos pendientes de aprobación.</summary>
    [HttpGet("pending-resources")]
    [ProducesResponseType(typeof(IReadOnlyList<ResourceDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyList<ResourceDto>>> GetPendingResources(CancellationToken cancellationToken)
    {
        var resources = await _resourceService.GetPendingResourcesAsync(cancellationToken);
        return Ok(resources);
    }

    /// <summary>Aprueba un recurso y otorga reputación a su autor.</summary>
    [HttpPatch("resources/{id:guid}/approve")]
    [ProducesResponseType(typeof(ResourceDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ResourceDto>> Approve(Guid id, CancellationToken cancellationToken)
    {
        var resource = await _resourceService.ApproveResourceAsync(id, cancellationToken);
        return Ok(resource);
    }

    /// <summary>Rechaza un recurso propuesto dejando un motivo opcional para su autor.</summary>
    [HttpPatch("resources/{id:guid}/reject")]
    [ProducesResponseType(typeof(ResourceDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ResourceDto>> Reject(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] RejectItemDto? request,
        CancellationToken cancellationToken)
    {
        var resource = await _resourceService.RejectResourceAsync(id, request?.Reason, cancellationToken);
        return Ok(resource);
    }

    /// <summary>Lista las propuestas de edición de apuntes pendientes de revisión.</summary>
    [HttpGet("pending-note-proposals")]
    [ProducesResponseType(typeof(IReadOnlyList<NoteEditProposalDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyList<NoteEditProposalDto>>> GetPendingNoteProposals(
        CancellationToken cancellationToken)
    {
        var proposals = await _noteService.GetPendingProposalsAsync(cancellationToken);
        return Ok(proposals);
    }

    /// <summary>
    /// Aprueba una propuesta de edición y aplica el contenido al apunte.
    /// Falla con 409 si el apunte cambió de versión desde que se creó la propuesta.
    /// </summary>
    [HttpPatch("note-proposals/{id:guid}/approve")]
    [ProducesResponseType(typeof(NoteEditProposalDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<NoteEditProposalDto>> ApproveNoteProposal(
        Guid id,
        CancellationToken cancellationToken)
    {
        var reviewerId = User.GetUserId();
        var proposal = await _noteService.ApproveProposalAsync(id, reviewerId, cancellationToken);
        return Ok(proposal);
    }

    /// <summary>Rechaza una propuesta de edición sin modificar el apunte publicado.</summary>
    [HttpPatch("note-proposals/{id:guid}/reject")]
    [ProducesResponseType(typeof(NoteEditProposalDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<NoteEditProposalDto>> RejectNoteProposal(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] RejectItemDto? request,
        CancellationToken cancellationToken)
    {
        var reviewerId = User.GetUserId();
        var proposal = await _noteService.RejectProposalAsync(id, reviewerId, request?.Reason, cancellationToken);
        return Ok(proposal);
    }

    /// <summary>Lista los exámenes pendientes de aprobación.</summary>
    [HttpGet("pending-exams")]
    [ProducesResponseType(typeof(IReadOnlyList<ExamSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyList<ExamSummaryDto>>> GetPendingExams(CancellationToken cancellationToken)
    {
        var exams = await _examService.GetPendingAsync(cancellationToken);
        return Ok(exams);
    }

    /// <summary>Aprueba un examen y otorga reputación a su autor.</summary>
    [HttpPatch("exams/{id:guid}/approve")]
    [ProducesResponseType(typeof(ExamSummaryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ExamSummaryDto>> ApproveExam(Guid id, CancellationToken cancellationToken)
    {
        var exam = await _examService.ApproveAsync(id, cancellationToken);
        return Ok(exam);
    }

    /// <summary>Rechaza un examen propuesto dejando un motivo opcional para su autor.</summary>
    [HttpPatch("exams/{id:guid}/reject")]
    [ProducesResponseType(typeof(ExamSummaryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ExamSummaryDto>> RejectExam(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] RejectItemDto? request,
        CancellationToken cancellationToken)
    {
        var exam = await _examService.RejectAsync(id, request?.Reason, cancellationToken);
        return Ok(exam);
    }

    /// <summary>Lista las guías de estudio pendientes de aprobación.</summary>
    [HttpGet("pending-guides")]
    [ProducesResponseType(typeof(IReadOnlyList<StudyGuideSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyList<StudyGuideSummaryDto>>> GetPendingGuides(CancellationToken cancellationToken)
    {
        var guides = await _guideService.GetPendingAsync(cancellationToken);
        return Ok(guides);
    }

    /// <summary>Aprueba una guía de estudio y otorga reputación a su autor.</summary>
    [HttpPatch("guides/{id:guid}/approve")]
    [ProducesResponseType(typeof(StudyGuideSummaryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StudyGuideSummaryDto>> ApproveGuide(Guid id, CancellationToken cancellationToken)
    {
        var reviewerId = User.GetUserId();
        var guide = await _guideService.ApproveAsync(id, reviewerId, cancellationToken);
        return Ok(guide);
    }

    /// <summary>Rechaza una guía de estudio propuesta dejando un motivo opcional para su autor.</summary>
    [HttpPatch("guides/{id:guid}/reject")]
    [ProducesResponseType(typeof(StudyGuideSummaryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StudyGuideSummaryDto>> RejectGuide(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] RejectItemDto? request,
        CancellationToken cancellationToken)
    {
        var guide = await _guideService.RejectAsync(id, request?.Reason, cancellationToken);
        return Ok(guide);
    }

    /// <summary>Lista las propuestas de estructura de unidades pendientes de revisión.</summary>
    [HttpGet("pending-unit-proposals")]
    [ProducesResponseType(typeof(IReadOnlyList<UnitProposalDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyList<UnitProposalDto>>> GetPendingUnitProposals(
        CancellationToken cancellationToken)
    {
        var proposals = await _unitProposalService.GetPendingAsync(cancellationToken);
        return Ok(proposals);
    }

    /// <summary>
    /// Aprueba una propuesta de unidades y aplica la estructura a la materia.
    /// Conserva las unidades con contenido y los Ids de las unidades existentes.
    /// </summary>
    [HttpPatch("unit-proposals/{id:guid}/approve")]
    [ProducesResponseType(typeof(UnitProposalDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UnitProposalDto>> ApproveUnitProposal(
        Guid id,
        CancellationToken cancellationToken)
    {
        var proposal = await _unitProposalService.ApproveAsync(
            id,
            User.GetUserId(),
            cancellationToken);

        return Ok(proposal);
    }

    /// <summary>Rechaza una propuesta de unidades sin modificar la estructura publicada.</summary>
    [HttpPatch("unit-proposals/{id:guid}/reject")]
    [ProducesResponseType(typeof(UnitProposalDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UnitProposalDto>> RejectUnitProposal(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] RejectItemDto? request,
        CancellationToken cancellationToken)
    {
        var proposal = await _unitProposalService.RejectAsync(
            id,
            User.GetUserId(),
            request?.Reason,
            cancellationToken);

        return Ok(proposal);
    }
}
