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
    private readonly Mock<INoteService> _noteService = new();

    private ResourcesController CreateController(Guid? userId = null)
    {
        var controller = new ResourcesController(_resourceService.Object, _noteService.Object);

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

    [Fact]
    public async Task CreateNote_WithAuthenticatedUser_ShouldReturnCreated()
    {
        var userId = Guid.NewGuid();
        var unitId = Guid.NewGuid();
        var note = new ResourceDto(
            Guid.NewGuid(), unitId, "Apunte de prueba", null, ResourceType.Note,
            ResourceStatus.Pending, userId, DateTime.UtcNow,
            "# Contenido\n\nEste es un apunte de prueba con suficiente texto para validar.",
            1);

        _noteService
            .Setup(service => service.CreateNoteAsync(It.IsAny<CreateNoteDto>(), userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(note);
        var controller = CreateController(userId);

        var result = await controller.CreateNote(
            new CreateNoteDto(unitId, "Apunte de prueba", "# Contenido\n\nEste es un apunte de prueba con suficiente texto para validar."),
            CancellationToken.None);

        var created = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
        created.Value.Should().Be(note);
        created.RouteValues!["id"].Should().Be(note.Id);
        _noteService.Verify(
            service => service.CreateNoteAsync(It.IsAny<CreateNoteDto>(), userId, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task GetById_ShouldReturnApprovedNote()
    {
        var note = new ResourceDto(
            Guid.NewGuid(), Guid.NewGuid(), "Apunte", null, ResourceType.Note,
            ResourceStatus.Approved, Guid.NewGuid(), DateTime.UtcNow, "# Contenido", 1);
        _noteService
            .Setup(service => service.GetApprovedNoteAsync(note.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(note);
        var controller = CreateController();

        var result = await controller.GetById(note.Id, CancellationToken.None);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(note);
    }

    [Fact]
    public async Task CreateProposal_WithAuthenticatedUser_ShouldReturnCreated()
    {
        var userId = Guid.NewGuid();
        var resourceId = Guid.NewGuid();
        var proposal = new NoteEditProposalDto(
            Guid.NewGuid(), resourceId, Guid.NewGuid(), Guid.NewGuid(), "Álgebra", 1, "Unidad 1",
            "Título actual", "Contenido actual", 1, "Título propuesto",
            "Contenido propuesto con suficiente texto para validar la propuesta.",
            "Mejora de redacción", userId, "Juan", DateTime.UtcNow, 1, false, NoteProposalStatus.Pending);

        _noteService
            .Setup(service => service.CreateEditProposalAsync(
                resourceId,
                It.IsAny<CreateNoteEditProposalDto>(),
                userId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(proposal);
        var controller = CreateController(userId);

        var result = await controller.CreateProposal(
            resourceId,
            new CreateNoteEditProposalDto(
                "Título propuesto",
                "Contenido propuesto con suficiente texto para validar la propuesta.",
                "Mejora de redacción"),
            CancellationToken.None);

        var created = result.Result.Should().BeOfType<ObjectResult>().Subject;
        created.StatusCode.Should().Be(StatusCodes.Status201Created);
        created.Value.Should().Be(proposal);
    }
}
