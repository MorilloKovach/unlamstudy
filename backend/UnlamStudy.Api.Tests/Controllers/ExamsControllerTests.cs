using System.Security.Claims;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using UnlamStudy.Api.Controllers;
using UnlamStudy.Application.Abstractions.Services;
using UnlamStudy.Application.Dtos.Exams;
using UnlamStudy.Application.Dtos.Me;
using UnlamStudy.Domain.Enums;
using UnlamStudy.Infrastructure.Security;

namespace UnlamStudy.Api.Tests.Controllers;

public class ExamsControllerTests
{
    private readonly Mock<IExamService> _examService = new();
    private readonly Mock<IActivityService> _activityService = new();

    private ExamsController CreateController(Guid? userId = null)
    {
        var controller = new ExamsController(_examService.Object, _activityService.Object);

        if (userId is not null)
        {
            var identity = new ClaimsIdentity(
                new[] { new Claim(JwtTokenGenerator.UserIdClaim, userId.Value.ToString()) },
                "Test");
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
            };
        }

        return controller;
    }

    private static ExamSummaryDto BuildSummary(ExamStatus status) => new(
        Guid.NewGuid(), Guid.NewGuid(), "Práctica", "d", ExamType.Parcial1, 1,
        status, Guid.NewGuid(), DateTime.UtcNow, 5, 26, "unlam_ingles");

    private static ExamDetailDto BuildDetail(ExamStatus status) => new(
        Guid.NewGuid(), Guid.NewGuid(), "Práctica", "d", ExamType.Parcial1, 1,
        status, Guid.NewGuid(), DateTime.UtcNow, "unlam_ingles", Array.Empty<ExamSectionDto>());

    [Fact]
    public async Task Import_WithAuthenticatedUser_ShouldReturnCreated()
    {
        var userId = Guid.NewGuid();
        var subjectId = Guid.NewGuid();
        var summary = BuildSummary(ExamStatus.Pending);
        _examService
            .Setup(service => service.ImportAsync(It.IsAny<CreateExamDto>(), userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(summary);
        var controller = CreateController(userId);

        var result = await controller.Import(
            new CreateExamDto(subjectId, "{ }"),
            CancellationToken.None);

        var created = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
        created.Value.Should().Be(summary);
        _examService.Verify(
            service => service.ImportAsync(It.IsAny<CreateExamDto>(), userId, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task GetBySubject_ShouldReturnOk()
    {
        var subjectId = Guid.NewGuid();
        var exams = new List<ExamSummaryDto> { BuildSummary(ExamStatus.Approved) };
        _examService
            .Setup(service => service.GetApprovedBySubjectAsync(subjectId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(exams);
        var controller = CreateController();

        var result = await controller.GetBySubject(subjectId, CancellationToken.None);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(exams);
    }

    [Fact]
    public async Task GetById_WhenApproved_ShouldReturnOk()
    {
        var examId = Guid.NewGuid();
        var detail = BuildDetail(ExamStatus.Approved);
        _examService.Setup(service => service.GetByIdAsync(examId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(detail);
        var controller = CreateController();

        var result = await controller.GetById(examId, CancellationToken.None);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(detail);
    }

    [Fact]
    public async Task GetById_WhenPending_ShouldReturnNotFound()
    {
        var examId = Guid.NewGuid();
        _examService.Setup(service => service.GetByIdAsync(examId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(BuildDetail(ExamStatus.Pending));
        var controller = CreateController();

        var result = await controller.GetById(examId, CancellationToken.None);

        result.Result.Should().BeOfType<NotFoundResult>();
    }

    [Fact]
    public async Task Grade_ShouldReturnOk()
    {
        var response = new ExamGradeResponseDto(6, 6, 100, 10, "unlam_ingles", Array.Empty<ExamItemResultDto>());
        _examService.Setup(service => service.GradeAsync(It.IsAny<GradeExamRequestDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);
        var controller = CreateController();

        var result = await controller.Grade(
            new GradeExamRequestDto(Array.Empty<ExamAnswerDto>()),
            CancellationToken.None);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(response);
    }

    [Fact]
    public async Task RecordAttempt_ShouldUseAuthenticatedUserAndReturnOk()
    {
        var userId = Guid.NewGuid();
        var examId = Guid.NewGuid();
        var request = new RecordExamAttemptDto(
            new[] { new ExamAnswerDto(examId, "a:1", "respuesta") });
        var response = new ExamAttemptResultDto(Guid.NewGuid(), 5, 10, 50, 5, "unlam_ingles");

        _activityService
            .Setup(service => service.RecordExamAttemptAsync(userId, examId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);
        var controller = CreateController(userId);

        var result = await controller.RecordAttempt(examId, request, CancellationToken.None);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(response);
        _activityService.Verify(
            service => service.RecordExamAttemptAsync(userId, examId, request, It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
