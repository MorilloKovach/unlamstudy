using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using UnlamStudy.Api.Controllers;
using UnlamStudy.Application.Abstractions.Services;
using UnlamStudy.Application.Dtos.Exams;
using UnlamStudy.Application.Dtos.Guides;
using UnlamStudy.Application.Dtos.Resources;
using UnlamStudy.Domain.Enums;

namespace UnlamStudy.Api.Tests.Controllers;

public class ModerationControllerTests
{
    private readonly Mock<IResourceService> _resourceService = new();
    private readonly Mock<IExamService> _examService = new();
    private readonly Mock<IStudyGuideService> _guideService = new();

    private ModerationController CreateSut() =>
        new(_resourceService.Object, _examService.Object, _guideService.Object);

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
        var approved = BuildGuide(GuideStatus.Approved);
        _guideService
            .Setup(service => service.ApproveAsync(guideId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(approved);
        var controller = CreateSut();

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
}
