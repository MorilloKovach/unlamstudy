using FluentAssertions;
using UnlamStudy.Domain.Entities;
using UnlamStudy.Domain.Enums;
using UnlamStudy.Domain.Exceptions;

namespace UnlamStudy.Domain.Tests.Entities;

public class UserTests
{
    private const string ValidEmail = "juan.perez@alumno.unlam.edu.ar";

    [Fact]
    public void Constructor_WithValidEmail_ShouldCreateStudentWithZeroReputation()
    {
        var before = DateTime.UtcNow;

        var user = new User(Guid.NewGuid(), ValidEmail, "hashed-password", "Juan Pérez");

        user.Id.Should().NotBe(Guid.Empty);
        user.Email.Should().Be(ValidEmail);
        user.PasswordHash.Should().Be("hashed-password");
        user.FullName.Should().Be("Juan Pérez");
        user.Role.Should().Be(UserRole.Student);
        user.ReputationPoints.Should().Be(0);
        user.CreatedAt.Should().BeOnOrAfter(before).And.BeOnOrBefore(DateTime.UtcNow);
    }

    [Fact]
    public void Constructor_ShouldNormalizeEmail_ToLowercaseAndTrimmed()
    {
        var user = new User(Guid.NewGuid(), "  JUAN.PEREZ@alumno.unlam.edu.ar  ", "hash", "Juan");

        user.Email.Should().Be(ValidEmail);
    }

    [Theory]
    [InlineData("juan@gmail.com")]
    [InlineData("juan@unlam.edu.ar")]
    [InlineData("juan@notalumno.unlam.edu.ar")]
    [InlineData("juan@alumno.unlam.edu.ar.evil.com")]
    [InlineData("juan@alumno.unlam.edu.com")]
    [InlineData("@alumno.unlam.edu.ar")]
    [InlineData("juan-sin-arroba.com")]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithInvalidEmail_ShouldThrowDomainException(string email)
    {
        var act = () => new User(Guid.NewGuid(), email, "hash", "Juan");

        act.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData("juan@gmail.com")]
    [InlineData("juan@notalumno.unlam.edu.ar")]
    [InlineData("juan@alumno.unlam.edu.ar.evil.com")]
    public void Constructor_WithNonInstitutionalDomain_ShouldIndicateRequiredDomain(string email)
    {
        var act = () => new User(Guid.NewGuid(), email, "hash", "Juan");

        act.Should().Throw<DomainException>()
            .WithMessage("*dominio institucional @alumno.unlam.edu.ar*");
    }

    [Fact]
    public void Constructor_WithEmptyId_ShouldThrowDomainException()
    {
        var act = () => new User(Guid.Empty, ValidEmail, "hash", "Juan");

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Constructor_WithEmptyPasswordHash_ShouldThrowDomainException()
    {
        var act = () => new User(Guid.NewGuid(), ValidEmail, "  ", "Juan");

        act.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithEmptyFullName_ShouldThrowDomainException(string fullName)
    {
        var act = () => new User(Guid.NewGuid(), ValidEmail, "hash", fullName);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void AddReputationPoints_ShouldIncreaseAccumulatedPoints()
    {
        var user = new User(Guid.NewGuid(), ValidEmail, "hash", "Juan");

        user.AddReputationPoints(10);
        user.AddReputationPoints(5);

        user.ReputationPoints.Should().Be(15);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void AddReputationPoints_WithNonPositiveValue_ShouldThrowDomainException(int points)
    {
        var user = new User(Guid.NewGuid(), ValidEmail, "hash", "Juan");

        var act = () => user.AddReputationPoints(points);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void MarkEmailVerified_ShouldUpdateLastVerificationDate()
    {
        var firstVerification = new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);
        var secondVerification = new DateTime(2026, 2, 1, 12, 0, 0, DateTimeKind.Utc);
        var user = new User(
            Guid.NewGuid(),
            ValidEmail,
            "hash",
            "Juan",
            emailVerifiedAt: firstVerification);

        user.MarkEmailVerified(secondVerification);

        user.IsEmailVerified.Should().BeTrue();
        user.EmailVerifiedAt.Should().Be(secondVerification);
    }

    [Fact]
    public void Constructor_ShouldAllowExplicitRole()
    {
        var user = new User(Guid.NewGuid(), ValidEmail, "hash", "Mod", UserRole.Moderator);

        user.Role.Should().Be(UserRole.Moderator);
    }
}
