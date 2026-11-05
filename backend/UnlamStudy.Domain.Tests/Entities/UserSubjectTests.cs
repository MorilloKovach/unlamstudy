using FluentAssertions;
using UnlamStudy.Domain.Entities;
using UnlamStudy.Domain.Exceptions;

namespace UnlamStudy.Domain.Tests.Entities;

public class UserSubjectTests
{
    [Fact]
    public void Constructor_WithValidData_ShouldCreateUserSubject()
    {
        var id = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var subjectId = Guid.NewGuid();

        var userSubject = new UserSubject(id, userId, subjectId);

        userSubject.Id.Should().Be(id);
        userSubject.UserId.Should().Be(userId);
        userSubject.SubjectId.Should().Be(subjectId);
        userSubject.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Constructor_WithEmptyId_ShouldThrowDomainException()
    {
        var act = () => new UserSubject(Guid.Empty, Guid.NewGuid(), Guid.NewGuid());

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Constructor_WithEmptyUserId_ShouldThrowDomainException()
    {
        var act = () => new UserSubject(Guid.NewGuid(), Guid.Empty, Guid.NewGuid());

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Constructor_WithEmptySubjectId_ShouldThrowDomainException()
    {
        var act = () => new UserSubject(Guid.NewGuid(), Guid.NewGuid(), Guid.Empty);

        act.Should().Throw<DomainException>();
    }
}
