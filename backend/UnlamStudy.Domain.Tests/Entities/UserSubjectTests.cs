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
    public void NewUserSubject_ShouldNotBeApproved()
    {
        var userSubject = new UserSubject(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());

        userSubject.IsApproved.Should().BeFalse();
        userSubject.Grade.Should().BeNull();
        userSubject.ApprovedAt.Should().BeNull();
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

    [Fact]
    public void MarkApproved_WithoutGrade_ShouldMarkApprovedWithNullGrade()
    {
        var userSubject = new UserSubject(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var approvedAt = new DateTime(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);

        userSubject.MarkApproved(null, approvedAt);

        userSubject.IsApproved.Should().BeTrue();
        userSubject.Grade.Should().BeNull();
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
    public void SetGrade_WhenApproved_ShouldUpdateGradeKeepingApprovalDate()
    {
        var userSubject = new UserSubject(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var approvedAt = new DateTime(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);
        userSubject.MarkApproved(null, approvedAt);

        userSubject.SetGrade(9);

        userSubject.Grade.Should().Be(9);
        userSubject.ApprovedAt.Should().Be(approvedAt);
    }

    [Fact]
    public void SetGrade_WithNull_ShouldKeepApprovedWithoutGrade()
    {
        var userSubject = new UserSubject(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        userSubject.MarkApproved(7);

        userSubject.SetGrade(null);

        userSubject.IsApproved.Should().BeTrue();
        userSubject.Grade.Should().BeNull();
    }

    [Fact]
    public void SetGrade_WhenNotApproved_ShouldThrowDomainException()
    {
        var userSubject = new UserSubject(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());

        var act = () => userSubject.SetGrade(8);

        act.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData(3)]
    [InlineData(11)]
    public void SetGrade_WithInvalidGrade_ShouldThrowDomainException(int grade)
    {
        var userSubject = new UserSubject(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        userSubject.MarkApproved(8);

        var act = () => userSubject.SetGrade(grade);

        act.Should().Throw<DomainException>();
        userSubject.Grade.Should().Be(8);
    }
}
