using System.Security.Claims;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using UnlamStudy.Api.Controllers;
using UnlamStudy.Application.Abstractions.Services;
using UnlamStudy.Application.Dtos.Resources;
using UnlamStudy.Domain.Enums;
using UnlamStudy.Infrastructure.Security;

namespace UnlamStudy.Api.Tests.Controllers;

public class ResourcesControllerTests
{
    private readonly Mock<IResourceService> _resourceService = new();

    private ResourcesController CreateController(Guid? userId = null)
    {
        var controller = new ResourcesController(_resourceService.Object);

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

    [Fact]
    public async Task Create_WithAuthenticatedUser_ShouldUseUserIdFromClaimsAndReturnCreated()
    {
        var userId = Guid.NewGuid();
        var unitId = Guid.NewGuid();
        var resource = new ResourceDto(
            Guid.NewGuid(), unitId, "Apunte", "https://drive.google.com/x",
            ResourceType.Drive, ResourceStatus.Pending, userId, DateTime.UtcNow);

        _resourceService
            .Setup(service => service.CreateResourceAsync(It.IsAny<CreateResourceDto>(), userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(resource);
        var controller = CreateController(userId);

        var result = await controller.Create(
            new CreateResourceDto(unitId, "Apunte", "https://drive.google.com/x", ResourceType.Drive),
            CancellationToken.None);

        var created = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
        created.Value.Should().Be(resource);
        created.RouteValues!["unitId"].Should().Be(unitId);
        _resourceService.Verify(
            service => service.CreateResourceAsync(It.IsAny<CreateResourceDto>(), userId, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task GetByUnit_ShouldReturnOkWithApprovedResources()
    {
        var unitId = Guid.NewGuid();
        var resources = new List<ResourceDto>
        {
            new(Guid.NewGuid(), unitId, "Apunte", "https://x.com", ResourceType.Summary, ResourceStatus.Approved, Guid.NewGuid(), DateTime.UtcNow)
        };
        _resourceService
            .Setup(service => service.GetApprovedResourcesByUnitAsync(unitId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(resources);
        var controller = CreateController();

        var result = await controller.GetByUnit(unitId, CancellationToken.None);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(resources);
    }
}
