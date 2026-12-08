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

    [Fact]
    public void MarkApproved_WithValidGrade_ShouldStoreGradeAndDate()
    {
        var userSubject = new UserSubject(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var approvedAt = new DateTime(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);

        userSubject.MarkApproved(8, approvedAt);

        userSubject.IsApproved.Should().BeTrue();
        userSubject.Grade.Should().Be(8);
        userSubject.ApprovedAt.Should().Be(approvedAt);
    }

    [Theory]
    [InlineData(3)]
    [InlineData(0)]
    [InlineData(11)]
    [InlineData(-1)]
    public void MarkApproved_WithInvalidGrade_ShouldThrowDomainException(int grade)
    {
        var userSubject = new UserSubject(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());

        var act = () => userSubject.MarkApproved(grade);

        act.Should().Throw<DomainException>();
        userSubject.IsApproved.Should().BeFalse();
    }

    [Fact]
    public void ClearApproval_ShouldRemoveGradeAndDate()
    {
        var userSubject = new UserSubject(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        userSubject.MarkApproved(9);

        userSubject.ClearApproval();

        userSubject.IsApproved.Should().BeFalse();
        userSubject.Grade.Should().BeNull();
        userSubject.ApprovedAt.Should().BeNull();
    }
}
