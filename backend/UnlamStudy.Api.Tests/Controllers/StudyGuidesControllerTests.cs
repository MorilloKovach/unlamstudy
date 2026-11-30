using System.Security.Claims;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using UnlamStudy.Api.Controllers;
using UnlamStudy.Application.Abstractions.Services;
using UnlamStudy.Application.Dtos.Guides;
using UnlamStudy.Application.Dtos.Me;
using UnlamStudy.Domain.Enums;
using UnlamStudy.Domain.Guides;
using UnlamStudy.Infrastructure.Security;

namespace UnlamStudy.Api.Tests.Controllers;

public class StudyGuidesControllerTests
{
    private readonly Mock<IStudyGuideService> _guideService = new();
    private readonly Mock<IActivityService> _activityService = new();

    private StudyGuidesController CreateController(Guid? userId = null, string? role = null)
    {
        var controller = new StudyGuidesController(_guideService.Object, _activityService.Object);
        var claims = new List<Claim>();

        if (userId is not null)
        {
            claims.Add(new Claim(JwtTokenGenerator.UserIdClaim, userId.Value.ToString()));
        }

        if (role is not null)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        if (claims.Count > 0)
        {
            var identity = new ClaimsIdentity(claims, "Test");
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
            };
        }
        else
        {
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity()) }
            };
        }

        return controller;
    }

    private static StudyGuideSummaryDto BuildSummary(GuideStatus status) => new(
        Guid.NewGuid(), Guid.NewGuid(), "Resumen", "d", status, Guid.NewGuid(), DateTime.UtcNow, null, 8, 97);

    private static StudyGuideDetailDto BuildDetail(GuideStatus status) => new(
        Guid.NewGuid(), Guid.NewGuid(), "Resumen", "d", status, Guid.NewGuid(), DateTime.UtcNow, null,
        Array.Empty<GuideTopicDto>());

    [Fact]
    public async Task Import_WithStudent_ShouldReturnCreatedAndStayPending()
    {
        var userId = Guid.NewGuid();
        var summary = BuildSummary(GuideStatus.Pending);
        _guideService
            .Setup(service => service.ImportAsync(It.IsAny<CreateStudyGuideDto>(), userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(summary);
        var controller = CreateController(userId, nameof(UserRole.Student));

        var result = await controller.Import(
            new CreateStudyGuideDto(Guid.NewGuid(), "{ }"),
            CancellationToken.None);

        var created = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
        created.Value.Should().Be(summary);
        _guideService.Verify(
            service => service.ImportAsync(It.IsAny<CreateStudyGuideDto>(), userId, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Import_WithModerator_ShouldStayPending()
    {
        var userId = Guid.NewGuid();
        var summary = BuildSummary(GuideStatus.Pending);
        _guideService
            .Setup(service => service.ImportAsync(It.IsAny<CreateStudyGuideDto>(), userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(summary);
        var controller = CreateController(userId, nameof(UserRole.Moderator));

        var result = await controller.Import(
            new CreateStudyGuideDto(Guid.NewGuid(), "{ }"),
            CancellationToken.None);

        var created = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
        created.Value.Should().Be(summary);
        summary.Status.Should().Be(GuideStatus.Pending);
    }

    [Fact]
    public async Task Update_ShouldReturnOk()
    {
        var summary = BuildSummary(GuideStatus.Pending);
        _guideService
            .Setup(service => service.UpdateAsync(summary.Id, It.IsAny<UpdateStudyGuideDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(summary);
        var controller = CreateController(Guid.NewGuid(), nameof(UserRole.Moderator));

        var result = await controller.Update(summary.Id, new UpdateStudyGuideDto("{ }"), CancellationToken.None);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(summary);
    }

    [Fact]
    public async Task GetBySubject_ShouldReturnOk()
    {
        var subjectId = Guid.NewGuid();
        var guides = new List<StudyGuideSummaryDto> { BuildSummary(GuideStatus.Approved) };
        _guideService
            .Setup(service => service.GetApprovedBySubjectAsync(subjectId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(guides);
        var controller = CreateController();

        var result = await controller.GetBySubject(subjectId, CancellationToken.None);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(guides);
    }

    [Fact]
    public async Task GetById_WhenApproved_ShouldReturnOk()
    {
        var detail = BuildDetail(GuideStatus.Approved);
        _guideService.Setup(service => service.GetByIdAsync(detail.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(detail);
        var controller = CreateController();

        var result = await controller.GetById(detail.Id, CancellationToken.None);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(detail);
    }

    [Fact]
    public async Task GetById_WhenPending_AndAnonymous_ShouldReturnNotFound()
    {
        var detail = BuildDetail(GuideStatus.Pending);
        _guideService.Setup(service => service.GetByIdAsync(detail.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(detail);
        var controller = CreateController();

        var result = await controller.GetById(detail.Id, CancellationToken.None);

        result.Result.Should().BeOfType<NotFoundResult>();
    }

    [Fact]
    public async Task GetById_WhenPending_AndModerator_ShouldReturnOk()
    {
        var detail = BuildDetail(GuideStatus.Pending);
        _guideService.Setup(service => service.GetByIdAsync(detail.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(detail);
        var controller = CreateController(Guid.NewGuid(), nameof(UserRole.Moderator));

        var result = await controller.GetById(detail.Id, CancellationToken.None);

        result.Result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task GetSource_ShouldReturnOk()
    {
        var source = new StudyGuideSourceDto(
            Guid.NewGuid(), Guid.NewGuid(), "Resumen", "d", GuideStatus.Approved, "{ }");
        _guideService.Setup(service => service.GetSourceAsync(source.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(source);
        var controller = CreateController(Guid.NewGuid(), nameof(UserRole.Moderator));

        var result = await controller.GetSource(source.Id, CancellationToken.None);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(source);
    }

    [Fact]
    public async Task Check_WhenApproved_ShouldReturnOk()
    {
        var detail = BuildDetail(GuideStatus.Approved);
        var response = new GuideCheckResultDto(false, "Falso", "No los reparten.");
        _guideService.Setup(service => service.GetByIdAsync(detail.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(detail);
        _guideService
            .Setup(service => service.CheckAnswerAsync(detail.Id, It.IsAny<CheckGuideAnswerDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);
        var controller = CreateController();

        var result = await controller.Check(
            detail.Id,
            new CheckGuideAnswerDto(1, GuideQuizKind.TrueFalse, 0, "verdadero"),
            CancellationToken.None);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(response);
    }

    [Fact]
    public async Task Check_WhenPending_AndAnonymous_ShouldReturnNotFound()
    {
        var detail = BuildDetail(GuideStatus.Pending);
        _guideService.Setup(service => service.GetByIdAsync(detail.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(detail);
        var controller = CreateController();

        var result = await controller.Check(
            detail.Id,
            new CheckGuideAnswerDto(1, GuideQuizKind.TrueFalse, 0, "true"),
            CancellationToken.None);

        result.Result.Should().BeOfType<NotFoundResult>();
        _guideService.Verify(
            service => service.CheckAnswerAsync(It.IsAny<Guid>(), It.IsAny<CheckGuideAnswerDto>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task RecordCompletion_ShouldUseAuthenticatedUserAndReturnOk()
    {
        var userId = Guid.NewGuid();
        var guideId = Guid.NewGuid();
        var request = new RecordGuideCompletionDto(4, 5);
        var response = new GuideCompletionResultDto(Guid.NewGuid(), 4, 5, 80);

        _activityService
            .Setup(service => service.RecordGuideCompletionAsync(userId, guideId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);
        var controller = CreateController(userId, nameof(UserRole.Student));

        var result = await controller.RecordCompletion(guideId, request, CancellationToken.None);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(response);
        _activityService.Verify(
            service => service.RecordGuideCompletionAsync(userId, guideId, request, It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
