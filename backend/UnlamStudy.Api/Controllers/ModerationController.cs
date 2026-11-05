using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using UnlamStudy.Application.Abstractions.Services;
using UnlamStudy.Application.Dtos.Exams;
using UnlamStudy.Application.Dtos.Guides;
using UnlamStudy.Application.Dtos.Moderation;
using UnlamStudy.Application.Dtos.Resources;

namespace UnlamStudy.Api.Controllers;

[ApiController]
[Route("api/moderation")]
[Authorize(Roles = "Moderator,Admin")]
public class ModerationController : ControllerBase
{
    private readonly IResourceService _resourceService;
    private readonly IExamService _examService;
    private readonly IStudyGuideService _guideService;

    public ModerationController(
        IResourceService resourceService,
        IExamService examService,
        IStudyGuideService guideService)
    {
        _resourceService = resourceService ?? throw new ArgumentNullException(nameof(resourceService));
        _examService = examService ?? throw new ArgumentNullException(nameof(examService));
        _guideService = guideService ?? throw new ArgumentNullException(nameof(guideService));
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
        var guide = await _guideService.ApproveAsync(id, cancellationToken);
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
}
