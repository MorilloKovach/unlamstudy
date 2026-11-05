using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using UnlamStudy.Api.Controllers;
using UnlamStudy.Application.Abstractions.Services;
using UnlamStudy.Application.Dtos.Discovery;

namespace UnlamStudy.Api.Tests.Controllers;

public class DiscoveryControllerTests
{
    private readonly Mock<IDiscoveryService> _discoveryService = new();

    private DiscoveryController CreateController() => new(_discoveryService.Object);

    [Fact]
    public async Task GetStats_ShouldReturnPlatformMetrics()
    {
        var stats = new PlatformStatsDto(4, 20, 12, 3, 5, 30, 40, 25);
        _discoveryService
            .Setup(service => service.GetStatsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(stats);
        var controller = CreateController();

        var result = await controller.GetStats(CancellationToken.None);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(stats);
    }

    [Fact]
    public async Task GetLeaderboard_WithNonPositiveTake_ShouldUseDefaultTen()
    {
        var entries = new List<LeaderboardEntryDto>
        {
            new(1, Guid.NewGuid(), "Ana", "Student", 30, 5)
        };

        _discoveryService
            .Setup(service => service.GetLeaderboardAsync(10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(entries);
        var controller = CreateController();

        var result = await controller.GetLeaderboard(0, CancellationToken.None);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(entries);
        _discoveryService.Verify(
            service => service.GetLeaderboardAsync(10, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Search_WithMissingQueryAndLimit_ShouldUseDefaults()
    {
        var searchResults = new SearchResultsDto(string.Empty, 0, Array.Empty<SearchResultDto>());
        _discoveryService
            .Setup(service => service.SearchAsync(string.Empty, 6, It.IsAny<CancellationToken>()))
            .ReturnsAsync(searchResults);
        var controller = CreateController();

        var result = await controller.Search(null, 0, CancellationToken.None);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(searchResults);
    }

    [Fact]
    public async Task Search_ShouldForwardQueryAndLimit()
    {
        var searchResults = new SearchResultsDto(
            "algebra",
            1,
            new[] { new SearchResultDto("Subject", Guid.NewGuid(), Guid.NewGuid(), "Álgebra", "Álgebra", "MAT1", null, DateTime.UtcNow) });

        _discoveryService
            .Setup(service => service.SearchAsync("algebra", 3, It.IsAny<CancellationToken>()))
            .ReturnsAsync(searchResults);
        var controller = CreateController();

        var result = await controller.Search("algebra", 3, CancellationToken.None);

        result.Result.Should().BeOfType<OkObjectResult>()
            .Which.Value.Should().Be(searchResults);
    }
}
