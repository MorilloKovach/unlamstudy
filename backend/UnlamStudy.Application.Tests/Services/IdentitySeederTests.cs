using FluentAssertions;
using Moq;
using UnlamStudy.Application.Abstractions.Persistence;
using UnlamStudy.Application.Abstractions.Security;
using UnlamStudy.Application.Services;
using UnlamStudy.Domain.Entities;
using UnlamStudy.Domain.Enums;

namespace UnlamStudy.Application.Tests.Services;

public class IdentitySeederTests
{
    private const string Email = "moderador@alumno.unlam.edu.ar";
    private const string Password = "Moderador123";
    private const string FullName = "Moderador UNLaM";

    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IPasswordHasher> _passwordHasher = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    private IdentitySeeder CreateSut() =>
        new(_users.Object, _passwordHasher.Object, _unitOfWork.Object);

    [Fact]
    public async Task EnsureUserAsync_WhenUserDoesNotExist_ShouldCreateWithRoleAndHashedPassword()
    {
        _users.Setup(r => r.GetByEmailAsync(Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);
        _passwordHasher.Setup(h => h.Hash(Password)).Returns("hashed");

        var sut = CreateSut();

        var created = await sut.EnsureUserAsync(Email, Password, FullName, UserRole.Moderator);

        created.Should().BeTrue();
        _users.Verify(
            r => r.AddAsync(
                It.Is<User>(u => u.Email == Email && u.Role == UserRole.Moderator && u.PasswordHash == "hashed"),
                It.IsAny<CancellationToken>()),
            Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task EnsureUserAsync_WhenUserExistsWithSameRole_ShouldDoNothing()
    {
        var existing = new User(Guid.NewGuid(), Email, "hash", FullName, UserRole.Moderator);
        _users.Setup(r => r.GetByEmailAsync(Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existing);

        var sut = CreateSut();

        var created = await sut.EnsureUserAsync(Email, Password, FullName, UserRole.Moderator);

        created.Should().BeFalse();
        _users.Verify(r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task EnsureUserAsync_WhenUserExistsWithDifferentRole_ShouldNotPromoteAutomatically()
    {
        var existing = new User(Guid.NewGuid(), Email, "hash", FullName, UserRole.Student);
        _users.Setup(r => r.GetByEmailAsync(Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existing);

        var sut = CreateSut();

        var created = await sut.EnsureUserAsync(Email, Password, FullName, UserRole.Moderator);

        created.Should().BeFalse();
        existing.Role.Should().Be(UserRole.Student);
        _users.Verify(r => r.Update(It.IsAny<User>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
