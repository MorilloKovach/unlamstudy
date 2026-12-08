using System.Security.Claims;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using UnlamStudy.Api.Controllers;
using UnlamStudy.Application.Abstractions.Services;
using UnlamStudy.Application.Dtos.Me;
using UnlamStudy.Infrastructure.Security;

namespace UnlamStudy.Api.Tests.Controllers;

public class MeControllerTests
{
    private readonly Mock<IProfileService> _profileService = new();
    private readonly Mock<IActivityService> _activityService = new();

    private MeController CreateController(Guid userId)
    {
        var controller = new MeController(_profileService.Object, _activityService.Object);
        var identity = new ClaimsIdentity(
            new[] { new Claim(JwtTokenGenerator.UserIdClaim, userId.ToString()) },
            "Test");

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
        };

        return controller;
    }

    [Fact]
    public async Task GetProfile_ShouldUseAuthenticatedUserAndReturnOk()
    {
        var userId = Guid.NewGuid();
        var profile = new UserProfileDto(
            userId,
            "ana@alumno.unlam.edu.ar",
            "Ana",
            "Student",
            10,
            DateTime.UtcNow,
            1,
            2,
            3,
            0,
            null,
            Array.Empty<ApprovedSubjectDto>());

        _profileService
            .Setup(service => service.GetProfileAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(profile);
        var controller = CreateController(userId);

        var result = await controller.GetProfile(CancellationToken.None);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(profile);
    }

    [Fact]
    public async Task UpdateProfile_ShouldForwardRequestAndReturnUpdatedProfile()
    {
        var userId = Guid.NewGuid();
        var request = new UpdateProfileRequestDto("Ana María");
        var profile = new UserProfileDto(
            userId,
            "ana@alumno.unlam.edu.ar",
            request.FullName,
            "Student",
            10,
            DateTime.UtcNow,
            1,
            2,
            3,
            0,
            null,
            Array.Empty<ApprovedSubjectDto>());

        _profileService
            .Setup(service => service.UpdateProfileAsync(userId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(profile);
        var controller = CreateController(userId);

        var result = await controller.UpdateProfile(request, CancellationToken.None);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(profile);
        _profileService.Verify(
            service => service.UpdateProfileAsync(userId, request, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task ChangePassword_ShouldReturnNoContent()
    {
        var userId = Guid.NewGuid();
        var request = new ChangePasswordRequestDto("actual", "nueva-clave");
        var controller = CreateController(userId);

        var result = await controller.ChangePassword(request, CancellationToken.None);

        result.Should().BeOfType<NoContentResult>();
        _profileService.Verify(
            service => service.ChangePasswordAsync(userId, request, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task GetActivity_ShouldReturnActivitySummary()
    {
        var userId = Guid.NewGuid();
        var activity = new MyActivityDto(
            new LearningSummaryDto(1, 2, 8, 10, 8, 60),
            Array.Empty<ActivityItemDto>(),
            Array.Empty<SubjectProgressDto>());

        _activityService
            .Setup(service => service.GetMyActivityAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(activity);
        var controller = CreateController(userId);

        var result = await controller.GetActivity(CancellationToken.None);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(activity);
    }

    [Fact]
    public async Task GetSubmissions_ShouldReturnUserSubmissions()
    {
        var userId = Guid.NewGuid();
        var submissions = new MySubmissionsDto(1, 1, 1, Array.Empty<MySubmissionDto>());

        _profileService
            .Setup(service => service.GetMySubmissionsAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(submissions);
        var controller = CreateController(userId);

        var result = await controller.GetSubmissions(CancellationToken.None);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(submissions);
    }
}
