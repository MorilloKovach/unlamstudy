using FluentAssertions;
using Moq;
using UnlamStudy.Application.Abstractions.Persistence;
using UnlamStudy.Application.Seed;
using UnlamStudy.Application.Services;
using UnlamStudy.Domain.Entities;
using UnlamStudy.Domain.Enums;
using UnlamStudy.Domain.Exams;
using UnlamStudy.Domain.Guides;

namespace UnlamStudy.Application.Tests.Services;

public class DiscoveryServiceTests
{
    private readonly Mock<ISubjectRepository> _subjects = new();
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IResourceRepository> _resources = new();
    private readonly Mock<IExamRepository> _exams = new();
    private readonly Mock<IStudyGuideRepository> _guides = new();
    private readonly Mock<IUserSubjectRepository> _userSubjects = new();
    private readonly Mock<IExamAttemptRepository> _attempts = new();
    private readonly Mock<IGuideCompletionRepository> _completions = new();

    private DiscoveryService CreateSut() => new(
        _subjects.Object,
        _users.Object,
        _resources.Object,
        _exams.Object,
        _guides.Object,
        _userSubjects.Object,
        _attempts.Object,
        _completions.Object);

    private static User BuildUser(string name, int reputation)
    {
        var user = new User(
            Guid.NewGuid(),
            $"{name.Replace(" ", ".").ToLowerInvariant()}@alumno.unlam.edu.ar",
            "hash",
            name);
        user.AddReputationPoints(reputation);
        return user;
    }

    private static Exam BuildExam(
        Guid subjectId,
        Guid uploaderId,
        ExamStatus status = ExamStatus.Approved,
        string? title = null)
    {
        var imported = ExamJson.Parse(EnglishMidTermExams.JsonDocuments[0]);
        var exam = new Exam(
            Guid.NewGuid(),
            subjectId,
            title ?? imported.Title,
            imported.Description,
            imported.Type,
            imported.Model,
            uploaderId,
            imported.Document);

        if (status == ExamStatus.Approved)
        {
            exam.Approve();
        }

        return exam;
    }

    private static StudyGuide BuildGuide(
        Guid subjectId,
        Guid uploaderId,
        GuideStatus status = GuideStatus.Approved,
        string? title = null)
    {
        var imported = GuideJson.Parse(IntroProjectsGuide.JsonDocument);
        var guide = new StudyGuide(
            Guid.NewGuid(),
            subjectId,
            title ?? imported.Title,
            imported.Description,
            imported.Document,
            uploaderId);

        if (status == GuideStatus.Approved)
        {
            guide.Approve();
        }

        return guide;
    }

    [Fact]
    public async Task GetStatsAsync_ShouldReturnRepositoryCounts()
    {
        _subjects.Setup(repo => repo.CountAsync(It.IsAny<CancellationToken>())).ReturnsAsync(4);
        _subjects.Setup(repo => repo.CountUnitsAsync(It.IsAny<CancellationToken>())).ReturnsAsync(20);
        _resources.Setup(repo => repo.CountByStatusAsync(ResourceStatus.Approved, It.IsAny<CancellationToken>())).ReturnsAsync(12);
        _exams.Setup(repo => repo.CountByStatusAsync(ExamStatus.Approved, It.IsAny<CancellationToken>())).ReturnsAsync(3);
        _guides.Setup(repo => repo.CountByStatusAsync(GuideStatus.Approved, It.IsAny<CancellationToken>())).ReturnsAsync(5);
        _users.Setup(repo => repo.CountAsync(It.IsAny<CancellationToken>())).ReturnsAsync(30);
        _attempts.Setup(repo => repo.CountAsync(It.IsAny<CancellationToken>())).ReturnsAsync(40);
        _completions.Setup(repo => repo.CountAsync(It.IsAny<CancellationToken>())).ReturnsAsync(25);

        var result = await CreateSut().GetStatsAsync();

        result.Subjects.Should().Be(4);
        result.Units.Should().Be(20);
        result.ApprovedResources.Should().Be(12);
        result.ApprovedExams.Should().Be(3);
        result.ApprovedGuides.Should().Be(5);
        result.Students.Should().Be(30);
        result.ExamAttempts.Should().Be(40);
        result.GuideCompletions.Should().Be(25);
    }

    [Fact]
    public async Task GetLeaderboardAsync_ShouldOrderUsersAndCountApprovedContributions()
    {
        var first = BuildUser("Ana Gomez", 30);
        var second = BuildUser("Bruno Diaz", 10);
        var unitId = Guid.NewGuid();
        var subjectId = Guid.NewGuid();

        var resource = new Resource(
            Guid.NewGuid(),
            unitId,
            "Apunte",
            "https://example.com/apunte",
            ResourceType.Summary,
            first.Id);
        resource.Approve();
        var exam = BuildExam(subjectId, first.Id);
        var guide = BuildGuide(subjectId, second.Id);

        _users.Setup(repo => repo.GetTopByReputationAsync(10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { first, second });
        _resources.Setup(repo => repo.GetByStatusAsync(ResourceStatus.Approved, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { resource });
        _exams.Setup(repo => repo.GetByStatusAsync(ExamStatus.Approved, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { exam });
        _guides.Setup(repo => repo.GetByStatusAsync(GuideStatus.Approved, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { guide });

        var result = await CreateSut().GetLeaderboardAsync(10);

        result.Should().HaveCount(2);
        result[0].Position.Should().Be(1);
        result[0].UserId.Should().Be(first.Id);
        result[0].ReputationPoints.Should().Be(30);
        result[0].ApprovedContributions.Should().Be(2);
        result[1].Position.Should().Be(2);
        result[1].ApprovedContributions.Should().Be(1);
    }

    [Fact]
    public async Task SearchAsync_ShouldFindMatchingContentAcrossAllKinds()
    {
        var subject = new Subject(Guid.NewGuid(), "Álgebra", "MAT1", 1);
        var unit = subject.AddUnit(1, "Matrices");
        var uploaderId = Guid.NewGuid();

        var resource = new Resource(
            Guid.NewGuid(),
            unit.Id,
            "Resumen de álgebra",
            "https://example.com/resumen",
            ResourceType.Summary,
            uploaderId);
        resource.Approve();
        var exam = BuildExam(subject.Id, uploaderId, title: "Parcial de álgebra");
        var guide = BuildGuide(subject.Id, uploaderId, title: "Guía de álgebra");

        _subjects.Setup(repo => repo.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { subject });
        _resources.Setup(repo => repo.GetByStatusAsync(ResourceStatus.Approved, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { resource });
        _exams.Setup(repo => repo.GetByStatusAsync(ExamStatus.Approved, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { exam });
        _guides.Setup(repo => repo.GetByStatusAsync(GuideStatus.Approved, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { guide });

        var result = await CreateSut().SearchAsync("algebra", 6);

        result.Query.Should().Be("algebra");
        result.Total.Should().Be(4);
        result.Results.Select(item => item.Kind).Should().Contain(new[] { "Subject", "Guide", "Exam", "Resource" });
        result.Results[0].Kind.Should().Be("Subject");
        result.Results.Should().OnlyContain(item => item.SubjectId == subject.Id);
    }

    [Fact]
    public async Task SearchAsync_WithShortQuery_ShouldReturnEmpty()
    {
        var result = await CreateSut().SearchAsync("a", 6);

        result.Total.Should().Be(0);
        result.Results.Should().BeEmpty();
        _subjects.Verify(repo => repo.GetAllAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetSubjectOverviewAsync_ShouldIncludeUserProgressAndApprovedCounts()
    {
        var userId = Guid.NewGuid();
        var subject = new Subject(Guid.NewGuid(), "Programación", "PROG1", 1);
        var unitOne = subject.AddUnit(1, "Introducción");
        subject.AddUnit(2, "Estructuras");

        var resource = new Resource(
            Guid.NewGuid(),
            unitOne.Id,
            "Apunte de la unidad 1",
            "https://example.com/apunte",
            ResourceType.PdfLink,
            userId);
        resource.Approve();
        var approvedExam = BuildExam(subject.Id, userId);
        var pendingExam = BuildExam(subject.Id, userId, ExamStatus.Pending);
        var approvedGuide = BuildGuide(subject.Id, userId);

        _subjects.Setup(repo => repo.GetByIdAsync(subject.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(subject);
        _resources.Setup(repo => repo.GetApprovedBySubjectAsync(subject.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { resource });
        _exams.Setup(repo => repo.GetBySubjectAsync(subject.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { approvedExam, pendingExam });
        _guides.Setup(repo => repo.GetBySubjectAsync(subject.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { approvedGuide });
        _userSubjects.Setup(repo => repo.GetAsync(userId, subject.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new UserSubject(Guid.NewGuid(), userId, subject.Id));
        _attempts.Setup(repo => repo.GetByUserAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[]
            {
                new ExamAttempt(Guid.NewGuid(), userId, approvedExam.Id, 5, 10, 50, 5),
                new ExamAttempt(Guid.NewGuid(), userId, Guid.NewGuid(), 8, 10, 80, 8)
            });
        _completions.Setup(repo => repo.GetByUserAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[]
            {
                new GuideCompletion(Guid.NewGuid(), userId, approvedGuide.Id, 4, 5)
            });

        var result = await CreateSut().GetSubjectOverviewAsync(subject.Id, userId);

        result.IsMine.Should().BeTrue();
        result.ResourceCount.Should().Be(1);
        result.ExamCount.Should().Be(1);
        result.GuideCount.Should().Be(1);
        result.MyExamAttempts.Should().Be(1);
        result.MyCompletedGuides.Should().Be(1);
        result.Units.Should().HaveCount(2);
        result.Units[0].ResourceCount.Should().Be(1);
        result.Units[1].ResourceCount.Should().Be(0);
    }

    [Fact]
    public async Task GetSubjectOverviewAsync_WhenUserApprovedSubject_ShouldNotMarkItAsInProgress()
    {
        var userId = Guid.NewGuid();
        var subject = new Subject(Guid.NewGuid(), "Programación", "PROG1", 1);
        _subjects.Setup(repo => repo.GetByIdAsync(subject.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(subject);
        _resources.Setup(repo => repo.GetApprovedBySubjectAsync(subject.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<Resource>());
        _exams.Setup(repo => repo.GetBySubjectAsync(subject.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<Exam>());
        _guides.Setup(repo => repo.GetBySubjectAsync(subject.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<StudyGuide>());
        var userSubject = new UserSubject(Guid.NewGuid(), userId, subject.Id);
        userSubject.MarkApproved(null);
        _userSubjects.Setup(repo => repo.GetAsync(userId, subject.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(userSubject);
        _attempts.Setup(repo => repo.GetByUserAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<ExamAttempt>());
        _completions.Setup(repo => repo.GetByUserAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<GuideCompletion>());

        var result = await CreateSut().GetSubjectOverviewAsync(subject.Id, userId);

        result.IsMine.Should().BeFalse();
        result.IsApproved.Should().BeTrue();
        result.Grade.Should().BeNull();
    }

    [Fact]
    public async Task GetSubjectOverviewAsync_WhenSubjectDoesNotExist_ShouldThrow()
    {
        _subjects.Setup(repo => repo.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Subject?)null);

        var act = () => CreateSut().GetSubjectOverviewAsync(Guid.NewGuid());

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }
}
