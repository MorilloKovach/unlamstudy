using FluentAssertions;
using UnlamStudy.Domain.Entities;
using UnlamStudy.Domain.Enums;
using UnlamStudy.Domain.Exceptions;

namespace UnlamStudy.Domain.Tests.Entities;

public class ResourceTests
{
    private static Resource CreateValidResource() => new(
        Guid.NewGuid(),
        Guid.NewGuid(),
        "Resumen de parcial",
        "https://drive.google.com/file/d/abc",
        ResourceType.Drive,
        Guid.NewGuid());

    [Fact]
    public void Constructor_WithValidData_ShouldCreatePendingResource()
    {
        var before = DateTime.UtcNow;

        var resource = CreateValidResource();

        resource.Status.Should().Be(ResourceStatus.Pending);
        resource.IsApproved.Should().BeFalse();
        resource.CreatedAt.Should().BeOnOrAfter(before).And.BeOnOrBefore(DateTime.UtcNow);
    }

    [Fact]
    public void Constructor_WithEmptyUploadedById_ShouldThrowDomainException()
    {
        var act = () => new Resource(Guid.NewGuid(), Guid.NewGuid(), "T", "http://x.com", ResourceType.Video, Guid.Empty);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Constructor_WithEmptyUrl_ShouldThrowDomainException()
    {
        var act = () => new Resource(Guid.NewGuid(), Guid.NewGuid(), "T", "  ", ResourceType.Video, Guid.NewGuid());

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Approve_ShouldChangeStatusToApproved()
    {
        var resource = CreateValidResource();

        resource.Approve();

        resource.Status.Should().Be(ResourceStatus.Approved);
        resource.IsApproved.Should().BeTrue();
    }

    [Fact]
    public void Approve_WhenAlreadyApproved_ShouldThrowDomainException()
    {
        var resource = CreateValidResource();
        resource.Approve();

        var act = () => resource.Approve();

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Reject_ShouldChangeStatusToRejected()
    {
        var resource = CreateValidResource();

        resource.Reject();

        resource.Status.Should().Be(ResourceStatus.Rejected);
    }
}
