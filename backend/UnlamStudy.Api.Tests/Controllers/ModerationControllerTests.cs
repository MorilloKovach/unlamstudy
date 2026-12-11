using System.Reflection;
using System.Security.Claims;
using FluentAssertions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using UnlamStudy.Api.Controllers;
using UnlamStudy.Application.Abstractions.Services;
using UnlamStudy.Application.Dtos.Exams;
using UnlamStudy.Application.Dtos.Guides;
using UnlamStudy.Application.Dtos.Resources;
using UnlamStudy.Application.Dtos.Subjects;
using UnlamStudy.Domain.Enums;
using UnlamStudy.Infrastructure.Security;

namespace UnlamStudy.Api.Tests.Controllers;

public class ModerationControllerTests
{
    private readonly Mock<IResourceService> _resourceService = new();
    private readonly Mock<INoteService> _noteService = new();
    private readonly Mock<IExamService> _examService = new();
    private readonly Mock<IStudyGuideService> _guideService = new();
    private readonly Mock<IUnitProposalService> _unitProposalService = new();

    private ModerationController CreateSut(Guid? reviewerId = null)
    {
        var controller = new ModerationController(
            _resourceService.Object,
            _noteService.Object,
            _examService.Object,
            _guideService.Object,
            _unitProposalService.Object);

        if (reviewerId is not null)
        {
            var identity = new ClaimsIdentity(
                new[] { new Claim(JwtTokenGenerator.UserIdClaim, reviewerId.Value.ToString()) },
                "Test");
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
            };
        }

        return controller;
    }

    private static NoteEditProposalDto BuildProposal(NoteProposalStatus status) => new(
        Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "Álgebra", 1, "Unidad 1",
        "Título actual", "Contenido actual", 1, "Título propuesto",
        "Contenido propuesto con suficiente texto para validar la propuesta.",
        "Mejora", Guid.NewGuid(), "Juan", DateTime.UtcNow, 1, false, status);

    private static ResourceDto BuildResource(ResourceStatus status) => new(
        Guid.NewGuid(), Guid.NewGuid(), "Apunte", "https://x.com",
        ResourceType.Drive, status, Guid.NewGuid(), DateTime.UtcNow);

    private static ExamSummaryDto BuildExam(ExamStatus status) => new(
        Guid.NewGuid(), Guid.NewGuid(), "Práctica", "d", ExamType.Parcial1, 1,
        status, Guid.NewGuid(), DateTime.UtcNow, 5, 26, "unlam_ingles");

    private static StudyGuideSummaryDto BuildGuide(GuideStatus status) => new(
        Guid.NewGuid(), Guid.NewGuid(), "Resumen", "d",
        status, Guid.NewGuid(), DateTime.UtcNow, null, 8, 96);

    [Fact]
    public async Task GetPendingResources_ShouldReturnOk()
    {
        var pending = new List<ResourceDto> { BuildResource(ResourceStatus.Pending) };
        _resourceService
            .Setup(service => service.GetPendingResourcesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(pending);
        var controller = CreateSut();

        var result = await controller.GetPendingResources(CancellationToken.None);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(pending);
    }

    [Fact]
    public async Task Approve_ShouldReturnOkWithApprovedResource()
    {
        var resourceId = Guid.NewGuid();
        var approved = BuildResource(ResourceStatus.Approved);
        _resourceService
            .Setup(service => service.ApproveResourceAsync(resourceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(approved);
        var controller = CreateSut();

        var result = await controller.Approve(resourceId, CancellationToken.None);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(approved);
    }

    [Fact]
    public async Task Reject_ShouldReturnOkWithRejectedResource()
    {
        var resourceId = Guid.NewGuid();
        var rejected = BuildResource(ResourceStatus.Rejected);
        _resourceService
            .Setup(service => service.RejectResourceAsync(resourceId, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(rejected);
        var controller = CreateSut();

        var result = await controller.Reject(resourceId, null, CancellationToken.None);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(rejected);
    }

    [Fact]
    public void Controller_ShouldRequireModeratorOrAdminRole()
    {
        var authorize = typeof(ModerationController).GetCustomAttribute<AuthorizeAttribute>();

        authorize.Should().NotBeNull();
        authorize!.Roles.Should().Contain("Moderator").And.Contain("Admin");
    }

    [Fact]
    public async Task GetPendingNoteProposals_ShouldReturnOk()
    {
        var pending = new List<NoteEditProposalDto> { BuildProposal(NoteProposalStatus.Pending) };
        _noteService
            .Setup(service => service.GetPendingProposalsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(pending);
        var controller = CreateSut();

        var result = await controller.GetPendingNoteProposals(CancellationToken.None);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(pending);
    }

    [Fact]
    public async Task ApproveNoteProposal_ShouldUseReviewerFromClaimsAndReturnOk()
    {
        var reviewerId = Guid.NewGuid();
        var proposalId = Guid.NewGuid();
        var approved = BuildProposal(NoteProposalStatus.Approved);
        _noteService
            .Setup(service => service.ApproveProposalAsync(proposalId, reviewerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(approved);
        var controller = CreateSut(reviewerId);

        var result = await controller.ApproveNoteProposal(proposalId, CancellationToken.None);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(approved);
        _noteService.Verify(
            service => service.ApproveProposalAsync(proposalId, reviewerId, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task RejectNoteProposal_ShouldUseReviewerFromClaimsAndReturnOk()
    {
        var reviewerId = Guid.NewGuid();
        var proposalId = Guid.NewGuid();
        var rejected = BuildProposal(NoteProposalStatus.Rejected);
        _noteService
            .Setup(service => service.RejectProposalAsync(proposalId, reviewerId, "No corresponde", It.IsAny<CancellationToken>()))
            .ReturnsAsync(rejected);
        var controller = CreateSut(reviewerId);

        var result = await controller.RejectNoteProposal(
            proposalId,
            new UnlamStudy.Application.Dtos.Moderation.RejectItemDto("No corresponde"),
            CancellationToken.None);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(rejected);
    }

    [Fact]
    public async Task GetPendingExams_ShouldReturnOk()
    {
        var pending = new List<ExamSummaryDto> { BuildExam(ExamStatus.Pending) };
        _examService
            .Setup(service => service.GetPendingAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(pending);
        var controller = CreateSut();

        var result = await controller.GetPendingExams(CancellationToken.None);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(pending);
    }

    [Fact]
    public async Task ApproveExam_ShouldReturnOk()
    {
        var examId = Guid.NewGuid();
        var approved = BuildExam(ExamStatus.Approved);
        _examService
            .Setup(service => service.ApproveAsync(examId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(approved);
        var controller = CreateSut();

        var result = await controller.ApproveExam(examId, CancellationToken.None);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(approved);
    }

    [Fact]
    public async Task RejectExam_ShouldReturnOk()
    {
        var examId = Guid.NewGuid();
        var rejected = BuildExam(ExamStatus.Rejected);
        _examService
            .Setup(service => service.RejectAsync(examId, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(rejected);
        var controller = CreateSut();

        var result = await controller.RejectExam(examId, null, CancellationToken.None);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(rejected);
    }

    [Fact]
    public async Task GetPendingGuides_ShouldReturnOk()
    {
        var pending = new List<StudyGuideSummaryDto> { BuildGuide(GuideStatus.Pending) };
        _guideService
            .Setup(service => service.GetPendingAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(pending);
        var controller = CreateSut();

        var result = await controller.GetPendingGuides(CancellationToken.None);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(pending);
    }

    [Fact]
    public async Task ApproveGuide_ShouldReturnOk()
    {
        var guideId = Guid.NewGuid();
        var reviewerId = Guid.NewGuid();
        var approved = BuildGuide(GuideStatus.Approved);
        _guideService
            .Setup(service => service.ApproveAsync(guideId, reviewerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(approved);
        var controller = CreateSut(reviewerId);

        var result = await controller.ApproveGuide(guideId, CancellationToken.None);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(approved);
    }

    [Fact]
    public async Task RejectGuide_ShouldReturnOk()
    {
        var guideId = Guid.NewGuid();
        var rejected = BuildGuide(GuideStatus.Rejected);
        _guideService
            .Setup(service => service.RejectAsync(guideId, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(rejected);
        var controller = CreateSut();

        var result = await controller.RejectGuide(guideId, null, CancellationToken.None);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(rejected);
    }

    [Fact]
    public async Task GetPendingUnitProposals_ShouldReturnOk()
    {
        var pending = new List<UnitProposalDto>
        {
            BuildUnitProposal(UnitProposalStatus.Pending),
        };
        _unitProposalService
            .Setup(service => service.GetPendingAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(pending);
        var controller = CreateSut();

        var result = await controller.GetPendingUnitProposals(CancellationToken.None);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(pending);
    }

    [Fact]
    public async Task ApproveUnitProposal_ShouldUseReviewerFromClaimsAndReturnOk()
    {
        var reviewerId = Guid.NewGuid();
        var proposalId = Guid.NewGuid();
        var approved = BuildUnitProposal(UnitProposalStatus.Approved);
        _unitProposalService
            .Setup(service => service.ApproveAsync(proposalId, reviewerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(approved);
        var controller = CreateSut(reviewerId);

        var result = await controller.ApproveUnitProposal(proposalId, CancellationToken.None);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(approved);
        _unitProposalService.Verify(
            service => service.ApproveAsync(proposalId, reviewerId, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task RejectUnitProposal_ShouldUseReviewerFromClaimsAndReturnOk()
    {
        var reviewerId = Guid.NewGuid();
        var proposalId = Guid.NewGuid();
        var rejected = BuildUnitProposal(UnitProposalStatus.Rejected);
        _unitProposalService
            .Setup(service => service.RejectAsync(
                proposalId,
                reviewerId,
                "No corresponde",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(rejected);
        var controller = CreateSut(reviewerId);

        var result = await controller.RejectUnitProposal(
            proposalId,
            new UnlamStudy.Application.Dtos.Moderation.RejectItemDto("No corresponde"),
            CancellationToken.None);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(rejected);
    }

    private static UnitProposalDto BuildUnitProposal(UnitProposalStatus status) => new(
        Guid.NewGuid(),
        Guid.NewGuid(),
        "Matemática Discreta",
        Guid.NewGuid(),
        "Ana",
        "Actualizo el temario",
        status,
        DateTime.UtcNow,
        null,
        null,
        null,
        null,
        new List<UnitProposalItemDto> { new(null, 1, "Lógica") });
}
