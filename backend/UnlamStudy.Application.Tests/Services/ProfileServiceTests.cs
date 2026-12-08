using FluentAssertions;
using Moq;
using UnlamStudy.Application.Abstractions.Persistence;
using UnlamStudy.Application.Abstractions.Security;
using UnlamStudy.Application.Dtos.Me;
using UnlamStudy.Application.Seed;
using UnlamStudy.Application.Services;
using UnlamStudy.Domain.Entities;
using UnlamStudy.Domain.Enums;
using UnlamStudy.Domain.Exceptions;
using UnlamStudy.Domain.Exams;
using UnlamStudy.Domain.Guides;

namespace UnlamStudy.Application.Tests.Services;

public class ProfileServiceTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IUserSubjectRepository> _userSubjects = new();
    private readonly Mock<IResourceRepository> _resources = new();
    private readonly Mock<IExamRepository> _exams = new();
    private readonly Mock<IStudyGuideRepository> _guides = new();
    private readonly Mock<ISubjectRepository> _subjects = new();
    private readonly Mock<IPasswordHasher> _passwordHasher = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    private ProfileService CreateSut() => new(
        _users.Object,
        _userSubjects.Object,
        _resources.Object,
        _exams.Object,
        _guides.Object,
        _subjects.Object,
        _passwordHasher.Object,
        _unitOfWork.Object);

    private static User BuildUser(string passwordHash = "hash") => new(
        Guid.NewGuid(),
        "ana.gomez@alumno.unlam.edu.ar",
        passwordHash,
        "Ana Gómez");

    private void SetupEmptySubmissions()
    {
        _subjects.Setup(repo => repo.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<Subject>());
        _userSubjects.Setup(repo => repo.GetByUserAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<UserSubject>());
        _resources.Setup(repo => repo.GetByUploaderAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<Resource>());
        _exams.Setup(repo => repo.GetByUploaderAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<Exam>());
        _guides.Setup(repo => repo.GetByUploaderAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<StudyGuide>());
    }

    [Fact]
    public async Task GetProfileAsync_ShouldReturnUserDataAndSubmissionSummary()
    {
        var user = BuildUser();
        _users.Setup(repo => repo.GetByIdAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        SetupEmptySubmissions();

        var sut = CreateSut();
        var result = await sut.GetProfileAsync(user.Id);

        result.Id.Should().Be(user.Id);
        result.Email.Should().Be(user.Email);
        result.FullName.Should().Be("Ana Gómez");
        result.Role.Should().Be("Student");
        result.ApprovedContributions.Should().Be(0);
    }

    [Fact]
    public async Task GetProfileAsync_ShouldListApprovedSubjectsAndCalculateAverage()
    {
        var user = BuildUser();
        _users.Setup(repo => repo.GetByIdAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        SetupEmptySubmissions();

        var eightSubject = new Subject(Guid.NewGuid(), "Matemática Discreta", "03621", 1);
        var nineSubject = new Subject(Guid.NewGuid(), "Análisis Matemático I", "03622", 1);
        _subjects.Setup(repo => repo.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { eightSubject, nineSubject });

        var approvedWithEight = new UserSubject(Guid.NewGuid(), user.Id, eightSubject.Id);
        approvedWithEight.MarkApproved(8);
        var approvedWithNine = new UserSubject(Guid.NewGuid(), user.Id, nineSubject.Id);
        approvedWithNine.MarkApproved(9);
        var pending = new UserSubject(Guid.NewGuid(), user.Id, Guid.NewGuid());

        _userSubjects
            .Setup(repo => repo.GetByUserAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { approvedWithEight, approvedWithNine, pending });

        var sut = CreateSut();
        var result = await sut.GetProfileAsync(user.Id);

        result.ApprovedSubjectCount.Should().Be(2);
        result.AverageSubjectGrade.Should().Be(8.5);
        result.ApprovedSubjects.Should().HaveCount(2);
        result.ApprovedSubjects.Should().Contain(subject =>
            subject.SubjectId == eightSubject.Id &&
            subject.Name == eightSubject.Name &&
            subject.Code == eightSubject.Code &&
            subject.Grade == 8);
    }

    [Fact]
    public async Task GetProfileAsync_ShouldIgnoreApprovedSubjectsWithoutGradeInAverage()
    {
        var user = BuildUser();
        _users.Setup(repo => repo.GetByIdAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        SetupEmptySubmissions();

        var gradedSubject = new Subject(Guid.NewGuid(), "Matemática Discreta", "03621", 1);
        var noGradeSubject = new Subject(Guid.NewGuid(), "Análisis Matemático I", "03622", 1);
        _subjects.Setup(repo => repo.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { gradedSubject, noGradeSubject });

        var graded = new UserSubject(Guid.NewGuid(), user.Id, gradedSubject.Id);
        graded.MarkApproved(10);
        var noGrade = new UserSubject(Guid.NewGuid(), user.Id, noGradeSubject.Id);
        noGrade.MarkApproved(null);

        _userSubjects
            .Setup(repo => repo.GetByUserAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { graded, noGrade });

        var sut = CreateSut();
        var result = await sut.GetProfileAsync(user.Id);

        result.ApprovedSubjectCount.Should().Be(2);
        result.AverageSubjectGrade.Should().Be(10);
        result.ApprovedSubjects.Should().Contain(subject =>
            subject.SubjectId == noGradeSubject.Id && subject.Grade == null);
    }

    [Fact]
    public async Task GetProfileAsync_WithoutApprovedSubjects_ShouldReturnNullAverageAndEmptyList()
    {
        var user = BuildUser();
        _users.Setup(repo => repo.GetByIdAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        SetupEmptySubmissions();

        var sut = CreateSut();
        var result = await sut.GetProfileAsync(user.Id);

        result.ApprovedSubjectCount.Should().Be(0);
        result.AverageSubjectGrade.Should().BeNull();
        result.ApprovedSubjects.Should().BeEmpty();
    }

    [Fact]
    public async Task UpdateProfileAsync_ShouldRenameUserAndPersist()
    {
        var user = BuildUser();
        _users.Setup(repo => repo.GetByIdAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        SetupEmptySubmissions();
        _unitOfWork.Setup(unit => unit.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var sut = CreateSut();
        var result = await sut.UpdateProfileAsync(user.Id, new UpdateProfileRequestDto("  Ana María Gómez  "));

        result.FullName.Should().Be("Ana María Gómez");
        user.FullName.Should().Be("Ana María Gómez");
        _users.Verify(repo => repo.Update(user), Times.Once);
        _unitOfWork.Verify(unit => unit.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateProfileAsync_WithEmptyName_ShouldThrow()
    {
        var user = BuildUser();
        _users.Setup(repo => repo.GetByIdAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        var sut = CreateSut();

        var act = () => sut.UpdateProfileAsync(user.Id, new UpdateProfileRequestDto(" "));

        await act.Should().ThrowAsync<DomainException>().WithMessage("*nombre*");
        _unitOfWork.Verify(unit => unit.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ChangePasswordAsync_ShouldVerifyAndReplaceHash()
    {
        var user = BuildUser("old-hash");
        _users.Setup(repo => repo.GetByIdAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _passwordHasher.Setup(hasher => hasher.Verify("actual", "old-hash")).Returns(true);
        _passwordHasher.Setup(hasher => hasher.Verify("nueva-clave", "old-hash")).Returns(false);
        _passwordHasher.Setup(hasher => hasher.Hash("nueva-clave")).Returns("new-hash");
        _unitOfWork.Setup(unit => unit.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var sut = CreateSut();
        await sut.ChangePasswordAsync(user.Id, new ChangePasswordRequestDto("actual", "nueva-clave"));

        user.PasswordHash.Should().Be("new-hash");
        _users.Verify(repo => repo.Update(user), Times.Once);
        _unitOfWork.Verify(unit => unit.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ChangePasswordAsync_WithWrongCurrentPassword_ShouldThrow()
    {
        var user = BuildUser("old-hash");
        _users.Setup(repo => repo.GetByIdAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _passwordHasher.Setup(hasher => hasher.Verify("incorrecta", "old-hash")).Returns(false);

        var sut = CreateSut();

        var act = () => sut.ChangePasswordAsync(user.Id, new ChangePasswordRequestDto("incorrecta", "nueva-clave"));

        await act.Should().ThrowAsync<DomainException>().WithMessage("*actual*");
        _unitOfWork.Verify(unit => unit.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ChangePasswordAsync_WithShortPassword_ShouldThrow()
    {
        var user = BuildUser();
        _users.Setup(repo => repo.GetByIdAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        var sut = CreateSut();

        var act = () => sut.ChangePasswordAsync(user.Id, new ChangePasswordRequestDto("actual", "123"));

        await act.Should().ThrowAsync<DomainException>().WithMessage("*10 caracteres*");
    }

    [Fact]
    public async Task GetMySubmissionsAsync_ShouldIncludeReviewNotesAndStatusCounts()
    {
        var user = BuildUser();
        var subject = new Subject(Guid.NewGuid(), "Programación", "PROG1", 1);
        var unit = subject.AddUnit(1, "Introducción");

        var approvedResource = new Resource(
            Guid.NewGuid(),
            unit.Id,
            "Apunte aprobado",
            "https://example.com/apunte",
            ResourceType.Summary,
            user.Id);
        approvedResource.Approve();

        var importedExam = ExamJson.Parse(EnglishMidTermExams.JsonDocuments[0]);
        var rejectedExam = new Exam(
            Guid.NewGuid(),
            subject.Id,
            importedExam.Title,
            importedExam.Description,
            importedExam.Type,
            importedExam.Model,
            user.Id,
            importedExam.Document);
        rejectedExam.Reject("El archivo no es legible.");

        var importedGuide = GuideJson.Parse(IntroProjectsGuide.JsonDocument);
        var pendingGuide = new StudyGuide(
            Guid.NewGuid(),
            subject.Id,
            importedGuide.Title,
            importedGuide.Description,
            importedGuide.Document,
            user.Id);

        _subjects.Setup(repo => repo.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { subject });
        _resources.Setup(repo => repo.GetByUploaderAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { approvedResource });
        _exams.Setup(repo => repo.GetByUploaderAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { rejectedExam });
        _guides.Setup(repo => repo.GetByUploaderAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { pendingGuide });

        var sut = CreateSut();
        var result = await sut.GetMySubmissionsAsync(user.Id);

        result.Approved.Should().Be(1);
        result.Pending.Should().Be(1);
        result.Rejected.Should().Be(1);
        result.Items.Should().HaveCount(3);
        result.Items.Should().ContainSingle(item =>
            item.Kind == "Exam" &&
            item.Status == "Rejected" &&
            item.ReviewNote == "El archivo no es legible.");
        result.Items.Should().ContainSingle(item => item.Kind == "Resource" && item.Status == "Approved");
        result.Items.Should().ContainSingle(item => item.Kind == "Guide" && item.Status == "Pending");
    }
}
