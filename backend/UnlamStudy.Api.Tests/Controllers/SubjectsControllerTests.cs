using System.Security.Claims;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using UnlamStudy.Api.Controllers;
using UnlamStudy.Application.Abstractions.Services;
using UnlamStudy.Application.Dtos.Subjects;
using UnlamStudy.Infrastructure.Security;

namespace UnlamStudy.Api.Tests.Controllers;

public class SubjectsControllerTests
{
    private readonly Mock<ISubjectService> _subjectService = new();

    private SubjectsController CreateController(Guid? userId = null)
    {
        var controller = new SubjectsController(_subjectService.Object);

        var identity = userId is null
            ? new ClaimsIdentity()
            : new ClaimsIdentity(
                new[] { new Claim(JwtTokenGenerator.UserIdClaim, userId.Value.ToString()) },
                "Test");

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
        };

        return controller;
    }

    [Fact]
    public async Task GetSubjects_WhenYearIsNotProvided_ShouldDefaultToFirstYear()
    {
        _subjectService
            .Setup(service => service.GetSubjectsByYearAsync(1, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<SubjectDto>());
        var controller = CreateController();

        var result = await controller.GetSubjects(0, CancellationToken.None);

        result.Result.Should().BeOfType<OkObjectResult>();
        _subjectService.Verify(
            service => service.GetSubjectsByYearAsync(1, null, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task GetSubjects_WhenYearIsProvided_ShouldUseIt()
    {
        _subjectService
            .Setup(service => service.GetSubjectsByYearAsync(2, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<SubjectDto>());
        var controller = CreateController();

        await controller.GetSubjects(2, CancellationToken.None);

        _subjectService.Verify(
            service => service.GetSubjectsByYearAsync(2, null, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task GetSubjects_WhenUserIsAuthenticated_ShouldPassUserId()
    {
        var userId = Guid.NewGuid();
        _subjectService
            .Setup(service => service.GetSubjectsByYearAsync(1, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<SubjectDto>());
        var controller = CreateController(userId);

        await controller.GetSubjects(0, CancellationToken.None);

        _subjectService.Verify(
            service => service.GetSubjectsByYearAsync(1, userId, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task GetAllSubjects_ShouldUseAuthenticatedUserAndReturnOk()
    {
        var userId = Guid.NewGuid();
        var subjects = new List<SubjectDto>();
        _subjectService
            .Setup(service => service.GetAllSubjectsAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(subjects);
        var controller = CreateController(userId);

        var result = await controller.GetAllSubjects(CancellationToken.None);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(subjects);
        _subjectService.Verify(
            service => service.GetAllSubjectsAsync(userId, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task GetUnits_ShouldReturnOkWithUnits()
    {
        var subjectId = Guid.NewGuid();
        var units = new List<UnitDto> { new(Guid.NewGuid(), subjectId, 1, "Lógica") };
        _subjectService
            .Setup(service => service.GetUnitsBySubjectAsync(subjectId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(units);
        var controller = CreateController();

        var result = await controller.GetUnits(subjectId, CancellationToken.None);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(units);
    }

    [Fact]
    public async Task AddToMine_ShouldReturnNoContentAndCallService()
    {
        var userId = Guid.NewGuid();
        var subjectId = Guid.NewGuid();
        var controller = CreateController(userId);

        var result = await controller.AddToMine(subjectId, CancellationToken.None);

        result.Should().BeOfType<NoContentResult>();
        _subjectService.Verify(
            service => service.AddMySubjectAsync(userId, subjectId, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task RemoveFromMine_ShouldReturnNoContentAndCallService()
    {
        var userId = Guid.NewGuid();
        var subjectId = Guid.NewGuid();
        var controller = CreateController(userId);

        var result = await controller.RemoveFromMine(subjectId, CancellationToken.None);

        result.Should().BeOfType<NoContentResult>();
        _subjectService.Verify(
            service => service.RemoveMySubjectAsync(userId, subjectId, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task MarkApproved_ShouldReturnNoContentAndCallServiceWithGrade()
    {
        var userId = Guid.NewGuid();
        var subjectId = Guid.NewGuid();
        var controller = CreateController(userId);

        var result = await controller.MarkApproved(
            subjectId,
            new MarkSubjectApprovedRequestDto(8),
            CancellationToken.None);

        result.Should().BeOfType<NoContentResult>();
        _subjectService.Verify(
            service => service.MarkMySubjectApprovedAsync(
                userId,
                subjectId,
                8,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task MarkApproved_WithoutGrade_ShouldReturnNoContentAndCallServiceWithNull()
    {
        var userId = Guid.NewGuid();
        var subjectId = Guid.NewGuid();
        var controller = CreateController(userId);

        var result = await controller.MarkApproved(
            subjectId,
            new MarkSubjectApprovedRequestDto(),
            CancellationToken.None);

        result.Should().BeOfType<NoContentResult>();
        _subjectService.Verify(
            service => service.MarkMySubjectApprovedAsync(
                userId,
                subjectId,
                null,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task ClearApproval_ShouldReturnNoContentAndCallService()
    {
        var userId = Guid.NewGuid();
        var subjectId = Guid.NewGuid();
        var controller = CreateController(userId);

        var result = await controller.ClearApproval(subjectId, CancellationToken.None);

        result.Should().BeOfType<NoContentResult>();
        _subjectService.Verify(
            service => service.ClearMySubjectApprovalAsync(
                userId,
                subjectId,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
