using FluentAssertions;
using Moq;
using UnlamStudy.Application.Abstractions.Persistence;
using UnlamStudy.Application.Seed;
using UnlamStudy.Application.Services;
using UnlamStudy.Domain.Entities;
using UnlamStudy.Domain.Exceptions;

namespace UnlamStudy.Application.Tests.Services;

public class SubjectServiceTests
{
    private readonly Mock<ISubjectRepository> _subjects = new();
    private readonly Mock<ISubjectPrerequisiteRepository> _prerequisites = new();
    private readonly Mock<IUserSubjectRepository> _userSubjects = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    private SubjectService CreateSut() => new(
        _subjects.Object,
        _prerequisites.Object,
        _userSubjects.Object,
        _unitOfWork.Object);

    private static Subject BuildSubjectWithUnits(int year)
    {
        var subject = new Subject(Guid.NewGuid(), "Matemática Discreta", "03621", year);
        subject.AddUnit(2, "Conjuntos");
        subject.AddUnit(1, "Lógica");
        return subject;
    }

    [Fact]
    public async Task GetSubjectsByYearAsync_ShouldReturnMappedSubjectsOrderedByUnit()
    {
        var subject = BuildSubjectWithUnits(1);
        _subjects.Setup(r => r.GetByYearAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { subject });

        var sut = CreateSut();

        var result = await sut.GetSubjectsByYearAsync(1);

        result.Should().ContainSingle();
        var dto = result[0];
        dto.Id.Should().Be(subject.Id);
        dto.Name.Should().Be("Matemática Discreta");
        dto.Code.Should().Be("03621");
        dto.Year.Should().Be(1);
        dto.Units.Select(u => u.UnitNumber).Should().ContainInOrder(1, 2);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetSubjectsByYearAsync_WithInvalidYear_ShouldThrow(int year)
    {
        var sut = CreateSut();

        var act = async () => await sut.GetSubjectsByYearAsync(year);

        await act.Should().ThrowAsync<ArgumentOutOfRangeException>();
    }

    [Fact]
    public async Task SeedFirstYearSubjectsAsync_WhenRepositoryEmpty_ShouldPersistAllFirstYearSubjects()
    {
        _subjects.Setup(r => r.AnyAsync(It.IsAny<CancellationToken>())).ReturnsAsync(false);

        IReadOnlyList<Subject>? captured = null;
        _subjects
            .Setup(r => r.AddRangeAsync(It.IsAny<IEnumerable<Subject>>(), It.IsAny<CancellationToken>()))
            .Callback<IEnumerable<Subject>, CancellationToken>((s, _) => captured = s.ToList())
            .Returns(Task.CompletedTask);

        var sut = CreateSut();

        var result = await sut.SeedFirstYearSubjectsAsync();

        result.Should().HaveCount(14);
        result.Should().OnlyContain(s => s.Year == 1);
        result.Select(s => s.Code).Should().Contain("03621");
        captured.Should().NotBeNull();
        captured!.Should().OnlyContain(s => s.Units.Count > 0);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task SeedFirstYearSubjectsAsync_WhenDataAlreadyExists_ShouldNotPersistAgain()
    {
        _subjects.Setup(r => r.AnyAsync(It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _subjects.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { BuildSubjectWithUnits(1) });

        var sut = CreateSut();

        var result = await sut.SeedFirstYearSubjectsAsync();

        result.Should().ContainSingle();
        _subjects.Verify(
            r => r.AddRangeAsync(It.IsAny<IEnumerable<Subject>>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task SeedAllSubjectsAsync_WhenRepositoryEmpty_ShouldPersistCompletePlan()
    {
        _subjects.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<Subject>());

        IReadOnlyList<Subject>? captured = null;
        _subjects
            .Setup(r => r.AddRangeAsync(It.IsAny<IEnumerable<Subject>>(), It.IsAny<CancellationToken>()))
            .Callback<IEnumerable<Subject>, CancellationToken>((subjects, _) => captured = subjects.ToList())
            .Returns(Task.CompletedTask);

        var sut = CreateSut();

        var result = await sut.SeedAllSubjectsAsync();

        result.Should().HaveCount(63);
        result.Count(s => s.Year == 1).Should().Be(14);
        result.Count(s => s.Year >= 2 && s.Year <= 5).Should().Be(49);
        captured.Should().NotBeNull();
        captured!.Should().HaveCount(63);
        captured!.Where(s => s.Year == 1).Should().OnlyContain(s => s.Units.Count > 0);
        captured!.Where(s => s.Year > 1).Should().OnlyContain(s => s.Units.Count == 0);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task SeedAllSubjectsAsync_WhenFirstYearAlreadyExists_ShouldPersistOnlyRemainingYears()
    {
        var existingFirstYear = FirstYearSubjects.Create();
        var existingFirstYearCodes = existingFirstYear.Select(s => s.Code).ToHashSet(StringComparer.OrdinalIgnoreCase);

        _subjects.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingFirstYear);

        IReadOnlyList<Subject>? captured = null;
        _subjects
            .Setup(r => r.AddRangeAsync(It.IsAny<IEnumerable<Subject>>(), It.IsAny<CancellationToken>()))
            .Callback<IEnumerable<Subject>, CancellationToken>((subjects, _) => captured = subjects.ToList())
            .Returns(Task.CompletedTask);

        var sut = CreateSut();

        var result = await sut.SeedAllSubjectsAsync();

        result.Should().HaveCount(63);
        result.Select(s => s.Code).Distinct(StringComparer.OrdinalIgnoreCase).Should().HaveCount(63);
        captured.Should().NotBeNull();
        captured!.Should().HaveCount(49);
        captured!.Should().OnlyContain(s => s.Year >= 2 && s.Year <= 5);
        captured!.Should().OnlyContain(s => !existingFirstYearCodes.Contains(s.Code));
        captured!.Should().OnlyContain(s => s.Units.Count == 0);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task SeedAllSubjectsAsync_WhenExecutedRepeatedly_ShouldNotDuplicateRecords()
    {
        var store = new List<Subject>();

        _subjects
            .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .Returns(() => Task.FromResult<IReadOnlyList<Subject>>(
                store.OrderBy(s => s.Code, StringComparer.Ordinal).ToList()));
        _subjects
            .Setup(r => r.AddRangeAsync(It.IsAny<IEnumerable<Subject>>(), It.IsAny<CancellationToken>()))
            .Callback<IEnumerable<Subject>, CancellationToken>((subjects, _) => store.AddRange(subjects))
            .Returns(Task.CompletedTask);

        var sut = CreateSut();

        var firstRun = await sut.SeedAllSubjectsAsync();
        var secondRun = await sut.SeedAllSubjectsAsync();

        firstRun.Should().HaveCount(63);
        secondRun.Should().HaveCount(63);
        store.Should().HaveCount(63);
        store.Select(s => s.Code).Distinct(StringComparer.OrdinalIgnoreCase).Should().HaveCount(63);
        _subjects.Verify(
            r => r.AddRangeAsync(It.IsAny<IEnumerable<Subject>>(), It.IsAny<CancellationToken>()),
            Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public void FirstYearSubjects_ShouldMatchOfficialUnlamFirstYearPlan()
    {
        var subjects = FirstYearSubjects.Create();

        subjects.Should().HaveCount(14);
        subjects.Should().OnlyContain(s => s.Year == 1);
        subjects.Select(s => s.Code).Should().BeEquivalentTo(new[]
        {
            "03621", "03622", "03623", "03624", "03625", "03626", "00901",
            "00911", "03627", "03628", "03629", "03630", "03631", "03632"
        });
        subjects.Select(s => s.Name).Should().Contain(new[]
        {
            "Matemática Discreta",
            "Análisis Matemático I",
            "Programación Inicial",
            "Fundamentos de Sistemas Embebidos",
            "Introducción a los Proyectos Informáticos"
        });
    }

    [Fact]
    public async Task GetSubjectsByYearAsync_WithUser_ShouldMarkMySubjects()
    {
        var userId = Guid.NewGuid();
        var mine = BuildSubjectWithUnits(1);
        var other = new Subject(Guid.NewGuid(), "Programación Inicial", "03623", 1);
        _subjects.Setup(r => r.GetByYearAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { mine, other });
        var userSubject = new UserSubject(Guid.NewGuid(), userId, mine.Id);
        _userSubjects.Setup(r => r.GetByUserAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { userSubject });

        var sut = CreateSut();

        var result = await sut.GetSubjectsByYearAsync(1, userId);

        result.Should().HaveCount(2);
        result.Single(s => s.Id == mine.Id).IsMine.Should().BeTrue();
        result.Single(s => s.Id == other.Id).IsMine.Should().BeFalse();
    }

    [Fact]
    public async Task GetSubjectsByYearAsync_WithApprovedSubject_ShouldExposeGrade()
    {
        var userId = Guid.NewGuid();
        var subject = BuildSubjectWithUnits(1);
        _subjects.Setup(r => r.GetByYearAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { subject });
        var userSubject = new UserSubject(Guid.NewGuid(), userId, subject.Id);
        userSubject.MarkApproved(9);
        _userSubjects.Setup(r => r.GetByUserAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { userSubject });

        var sut = CreateSut();

        var result = await sut.GetSubjectsByYearAsync(1, userId);

        var dto = result.Should().ContainSingle().Subject;
        dto.IsMine.Should().BeFalse();
        dto.IsApproved.Should().BeTrue();
        dto.Grade.Should().Be(9);
    }

    [Fact]
    public async Task GetSubjectsByYearAsync_WithApprovedSubjectWithoutGrade_ShouldExposeNoGrade()
    {
        var userId = Guid.NewGuid();
        var subject = BuildSubjectWithUnits(1);
        _subjects.Setup(r => r.GetByYearAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { subject });
        var userSubject = new UserSubject(Guid.NewGuid(), userId, subject.Id);
        userSubject.MarkApproved(null);
        _userSubjects.Setup(r => r.GetByUserAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { userSubject });

        var sut = CreateSut();

        var result = await sut.GetSubjectsByYearAsync(1, userId);

        var dto = result.Should().ContainSingle().Subject;
        dto.IsMine.Should().BeFalse();
        dto.IsApproved.Should().BeTrue();
        dto.Grade.Should().BeNull();
    }

    [Fact]
    public async Task GetAllSubjectsAsync_WithUser_ShouldSeparateInProgressAndApproved()
    {
        var userId = Guid.NewGuid();
        var inProgress = BuildSubjectWithUnits(1);
        var approved = new Subject(Guid.NewGuid(), "Análisis Matemático I", "03622", 1);
        var free = new Subject(Guid.NewGuid(), "Programación Inicial", "03623", 1);
        _subjects.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { inProgress, approved, free });

        var inProgressRow = new UserSubject(Guid.NewGuid(), userId, inProgress.Id);
        var approvedRow = new UserSubject(Guid.NewGuid(), userId, approved.Id);
        approvedRow.MarkApproved(10);
        _userSubjects.Setup(r => r.GetByUserAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { inProgressRow, approvedRow });

        var sut = CreateSut();

        var result = await sut.GetAllSubjectsAsync(userId);

        result.Single(s => s.Id == inProgress.Id).IsMine.Should().BeTrue();
        result.Single(s => s.Id == inProgress.Id).IsApproved.Should().BeFalse();
        result.Single(s => s.Id == approved.Id).IsMine.Should().BeFalse();
        result.Single(s => s.Id == approved.Id).IsApproved.Should().BeTrue();
        result.Single(s => s.Id == free.Id).IsMine.Should().BeFalse();
        result.Single(s => s.Id == free.Id).IsApproved.Should().BeFalse();
    }

    [Fact]
    public async Task GetSubjectsByYearAsync_WithoutUser_ShouldNotLoadMySubjects()
    {
        _subjects.Setup(r => r.GetByYearAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { BuildSubjectWithUnits(1) });

        var sut = CreateSut();

        var result = await sut.GetSubjectsByYearAsync(1);

        result.Should().OnlyContain(s => !s.IsMine);
        _userSubjects.Verify(
            r => r.GetByUserAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task AddMySubjectAsync_WhenSubjectNotMarkedYet_ShouldPersist()
    {
        var userId = Guid.NewGuid();
        var subject = BuildSubjectWithUnits(1);
        _subjects.Setup(r => r.GetByIdAsync(subject.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(subject);
        _userSubjects.Setup(r => r.GetAsync(userId, subject.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserSubject?)null);

        UserSubject? captured = null;
        _userSubjects
            .Setup(r => r.AddAsync(It.IsAny<UserSubject>(), It.IsAny<CancellationToken>()))
            .Callback<UserSubject, CancellationToken>((userSubject, _) => captured = userSubject)
            .Returns(Task.CompletedTask);

        var sut = CreateSut();

        await sut.AddMySubjectAsync(userId, subject.Id);

        captured.Should().NotBeNull();
        captured!.UserId.Should().Be(userId);
        captured.SubjectId.Should().Be(subject.Id);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AddMySubjectAsync_WhenAlreadyMarked_ShouldDoNothing()
    {
        var userId = Guid.NewGuid();
        var subject = BuildSubjectWithUnits(1);
        _subjects.Setup(r => r.GetByIdAsync(subject.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(subject);
        _userSubjects.Setup(r => r.GetAsync(userId, subject.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new UserSubject(Guid.NewGuid(), userId, subject.Id));

        var sut = CreateSut();

        await sut.AddMySubjectAsync(userId, subject.Id);

        _userSubjects.Verify(
            r => r.AddAsync(It.IsAny<UserSubject>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task AddMySubjectAsync_WhenAlreadyApproved_ShouldThrowWithoutChangingState()
    {
        var userId = Guid.NewGuid();
        var subject = BuildSubjectWithUnits(1);
        var userSubject = new UserSubject(Guid.NewGuid(), userId, subject.Id);
        userSubject.MarkApproved(8);
        _subjects.Setup(r => r.GetByIdAsync(subject.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(subject);
        _userSubjects.Setup(r => r.GetAsync(userId, subject.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(userSubject);

        var sut = CreateSut();

        var act = async () => await sut.AddMySubjectAsync(userId, subject.Id);

        await act.Should().ThrowAsync<DomainException>().WithMessage("*aprobada*");
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task AddMySubjectAsync_WhenSubjectDoesNotExist_ShouldThrowKeyNotFound()
    {
        _subjects.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Subject?)null);

        var sut = CreateSut();

        var act = async () => await sut.AddMySubjectAsync(Guid.NewGuid(), Guid.NewGuid());

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }

    [Fact]
    public async Task RemoveMySubjectAsync_WhenMarked_ShouldRemoveAndSave()
    {
        var userId = Guid.NewGuid();
        var subjectId = Guid.NewGuid();
        var userSubject = new UserSubject(Guid.NewGuid(), userId, subjectId);
        _userSubjects.Setup(r => r.GetAsync(userId, subjectId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(userSubject);

        var sut = CreateSut();

        await sut.RemoveMySubjectAsync(userId, subjectId);

        _userSubjects.Verify(r => r.RemoveAsync(userSubject, It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RemoveMySubjectAsync_WhenNotMarked_ShouldDoNothing()
    {
        var userId = Guid.NewGuid();
        var subjectId = Guid.NewGuid();
        _userSubjects.Setup(r => r.GetAsync(userId, subjectId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserSubject?)null);

        var sut = CreateSut();

        await sut.RemoveMySubjectAsync(userId, subjectId);

        _userSubjects.Verify(
            r => r.RemoveAsync(It.IsAny<UserSubject>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task RemoveMySubjectAsync_WhenApproved_ShouldThrowWithoutDeleting()
    {
        var userId = Guid.NewGuid();
        var subjectId = Guid.NewGuid();
        var userSubject = new UserSubject(Guid.NewGuid(), userId, subjectId);
        userSubject.MarkApproved(8);
        _userSubjects.Setup(r => r.GetAsync(userId, subjectId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(userSubject);

        var sut = CreateSut();

        var act = async () => await sut.RemoveMySubjectAsync(userId, subjectId);

        await act.Should().ThrowAsync<DomainException>();
        _userSubjects.Verify(
            r => r.RemoveAsync(It.IsAny<UserSubject>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task MarkMySubjectApprovedAsync_WhenNotMarked_ShouldAddApprovedSubjectWithGrade()
    {
        var userId = Guid.NewGuid();
        var subject = BuildSubjectWithUnits(1);
        _subjects.Setup(r => r.GetByIdAsync(subject.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(subject);
        _userSubjects.Setup(r => r.GetAsync(userId, subject.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserSubject?)null);

        UserSubject? captured = null;
        _userSubjects
            .Setup(r => r.AddAsync(It.IsAny<UserSubject>(), It.IsAny<CancellationToken>()))
            .Callback<UserSubject, CancellationToken>((userSubject, _) => captured = userSubject)
            .Returns(Task.CompletedTask);

        var sut = CreateSut();

        await sut.MarkMySubjectApprovedAsync(userId, subject.Id, 8);

        captured.Should().NotBeNull();
        captured!.UserId.Should().Be(userId);
        captured.SubjectId.Should().Be(subject.Id);
        captured.Grade.Should().Be(8);
        captured.IsApproved.Should().BeTrue();
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task MarkMySubjectApprovedAsync_WithoutGrade_ShouldAddApprovedSubjectWithoutGrade()
    {
        var userId = Guid.NewGuid();
        var subject = BuildSubjectWithUnits(1);
        _subjects.Setup(r => r.GetByIdAsync(subject.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(subject);
        _userSubjects.Setup(r => r.GetAsync(userId, subject.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserSubject?)null);

        UserSubject? captured = null;
        _userSubjects
            .Setup(r => r.AddAsync(It.IsAny<UserSubject>(), It.IsAny<CancellationToken>()))
            .Callback<UserSubject, CancellationToken>((userSubject, _) => captured = userSubject)
            .Returns(Task.CompletedTask);

        var sut = CreateSut();

        await sut.MarkMySubjectApprovedAsync(userId, subject.Id, null);

        captured.Should().NotBeNull();
        captured!.IsApproved.Should().BeTrue();
        captured.Grade.Should().BeNull();
        captured.ApprovedAt.Should().NotBeNull();
    }

    [Fact]
    public async Task MarkMySubjectApprovedAsync_WhenInProgress_ShouldConvertToApproved()
    {
        var userId = Guid.NewGuid();
        var subject = BuildSubjectWithUnits(1);
        var userSubject = new UserSubject(Guid.NewGuid(), userId, subject.Id);
        _subjects.Setup(r => r.GetByIdAsync(subject.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(subject);
        _userSubjects.Setup(r => r.GetAsync(userId, subject.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(userSubject);

        var sut = CreateSut();

        await sut.MarkMySubjectApprovedAsync(userId, subject.Id, 10);

        userSubject.IsApproved.Should().BeTrue();
        userSubject.Grade.Should().Be(10);
        _userSubjects.Verify(
            r => r.AddAsync(It.IsAny<UserSubject>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task MarkMySubjectApprovedAsync_WhenAlreadyApproved_ShouldUpdateGradeKeepingApprovalDate()
    {
        var userId = Guid.NewGuid();
        var subject = BuildSubjectWithUnits(1);
        var userSubject = new UserSubject(Guid.NewGuid(), userId, subject.Id);
        var approvedAt = new DateTime(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);
        userSubject.MarkApproved(null, approvedAt);
        _subjects.Setup(r => r.GetByIdAsync(subject.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(subject);
        _userSubjects.Setup(r => r.GetAsync(userId, subject.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(userSubject);

        var sut = CreateSut();

        await sut.MarkMySubjectApprovedAsync(userId, subject.Id, 10);

        userSubject.Grade.Should().Be(10);
        userSubject.ApprovedAt.Should().Be(approvedAt);
        _userSubjects.Verify(
            r => r.AddAsync(It.IsAny<UserSubject>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task MarkMySubjectApprovedAsync_WhenSubjectDoesNotExist_ShouldThrowKeyNotFound()
    {
        _subjects.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Subject?)null);

        var sut = CreateSut();

        var act = async () => await sut.MarkMySubjectApprovedAsync(Guid.NewGuid(), Guid.NewGuid(), 8);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }

    [Fact]
    public async Task ClearMySubjectApprovalAsync_WhenApproved_ShouldRemoveRowAndLeaveSubjectFree()
    {
        var userId = Guid.NewGuid();
        var subjectId = Guid.NewGuid();
        var userSubject = new UserSubject(Guid.NewGuid(), userId, subjectId);
        userSubject.MarkApproved(7);
        _userSubjects.Setup(r => r.GetAsync(userId, subjectId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(userSubject);

        var sut = CreateSut();

        await sut.ClearMySubjectApprovalAsync(userId, subjectId);

        _userSubjects.Verify(r => r.RemoveAsync(userSubject, It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ClearMySubjectApprovalAsync_WhenApprovedWithoutGrade_ShouldRemoveRow()
    {
        var userId = Guid.NewGuid();
        var subjectId = Guid.NewGuid();
        var userSubject = new UserSubject(Guid.NewGuid(), userId, subjectId);
        userSubject.MarkApproved(null);
        _userSubjects.Setup(r => r.GetAsync(userId, subjectId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(userSubject);

        var sut = CreateSut();

        await sut.ClearMySubjectApprovalAsync(userId, subjectId);

        _userSubjects.Verify(r => r.RemoveAsync(userSubject, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ClearMySubjectApprovalAsync_WhenNotApproved_ShouldDoNothing()
    {
        var userId = Guid.NewGuid();
        var subjectId = Guid.NewGuid();
        var userSubject = new UserSubject(Guid.NewGuid(), userId, subjectId);
        _userSubjects.Setup(r => r.GetAsync(userId, subjectId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(userSubject);

        var sut = CreateSut();

        await sut.ClearMySubjectApprovalAsync(userId, subjectId);

        _userSubjects.Verify(
            r => r.RemoveAsync(It.IsAny<UserSubject>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    public static TheoryData<string, string[]> SubjectsWithCourseScheduleUnits() => new()
    {
        {
            "00901",
            new[] { "Module 1", "Module 2", "Module 3", "Module 4" }
        },
        {
            "03624",
            new[]
            {
                "Concepto de sistema y enfoque sistémico",
                "Sistemas de información en la organización y seguridad informática",
                "Resolución de problemas y proceso de construcción de software",
                "Ciclos de vida de desarrollo de software",
                "Stakeholders, roles y técnicas de elicitación",
                "Metodologías ágiles"
            }
        },
        {
            "03625",
            new[]
            {
                "Introducción a la digitalización y tecnologías digitales",
                "Sistemas de numeración",
                "Códigos",
                "Aplicaciones de sistemas de numeración a redes"
            }
        },
        {
            "03627",
            new[]
            {
                "Vectores geométricos",
                "Matrices, sistemas de ecuaciones lineales y determinantes",
                "Rectas y planos",
                "Aplicaciones"
            }
        },
        {
            "03632",
            new[]
            {
                "Organización y estructuras organizacionales",
                "Micro y macroeconomía: mercados y punto de equilibrio",
                "Teoría General de Sistemas",
                "Productos y servicios: conceptos y desarrollo",
                "Desarrollo de software y gestión de requerimientos",
                "Funciones gerenciales: planificación, control y cadena de valor",
                "La decisión",
                "Ética y moral en las organizaciones"
            }
        }
    };

    [Theory]
    [MemberData(nameof(SubjectsWithCourseScheduleUnits))]
    public void FirstYearSubjects_ShouldBuildUnitsFromTheCourseSchedules(string code, string[] expectedUnits)
    {
        var subject = FirstYearSubjects.Create().Single(s => s.Code == code);

        subject.Units
            .OrderBy(unit => unit.UnitNumber)
            .Select(unit => unit.Title)
            .Should()
            .Equal(expectedUnits);
    }

    [Fact]
    public async Task SyncPrerequisitesAsync_WhenEmpty_ShouldInsertAll100LinksIdempotently()
    {
        var allSubjects = CurriculumSubjects.Create();
        var store = new List<SubjectPrerequisite>();

        _subjects.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(allSubjects);
        _prerequisites.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => store.ToList());
        _prerequisites
            .Setup(r => r.AddRangeAsync(It.IsAny<IEnumerable<SubjectPrerequisite>>(), It.IsAny<CancellationToken>()))
            .Callback<IEnumerable<SubjectPrerequisite>, CancellationToken>((items, _) => store.AddRange(items))
            .Returns(Task.CompletedTask);

        var sut = CreateSut();

        var firstCount = await sut.SyncPrerequisitesAsync();
        var secondCount = await sut.SyncPrerequisitesAsync();

        firstCount.Should().Be(100);
        secondCount.Should().Be(100);
        store.Should().HaveCount(100);
        _prerequisites.Verify(
            r => r.AddRangeAsync(It.IsAny<IEnumerable<SubjectPrerequisite>>(), It.IsAny<CancellationToken>()),
            Times.Once);
        _prerequisites.Verify(
            r => r.RemoveRange(It.IsAny<IEnumerable<SubjectPrerequisite>>()),
            Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task SyncPrerequisitesAsync_WhenObsoleteLinkExists_ShouldRemoveIt()
    {
        var allSubjects = CurriculumSubjects.Create();
        var byCode = allSubjects.ToDictionary(subject => subject.Code);
        var obsolete = new SubjectPrerequisite(Guid.NewGuid(), byCode["03621"].Id, byCode["03622"].Id);
        var store = new List<SubjectPrerequisite> { obsolete };

        _subjects.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(allSubjects);
        _prerequisites.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => store.ToList());
        _prerequisites
            .Setup(r => r.AddRangeAsync(It.IsAny<IEnumerable<SubjectPrerequisite>>(), It.IsAny<CancellationToken>()))
            .Callback<IEnumerable<SubjectPrerequisite>, CancellationToken>((items, _) => store.AddRange(items))
            .Returns(Task.CompletedTask);
        _prerequisites
            .Setup(r => r.RemoveRange(It.IsAny<IEnumerable<SubjectPrerequisite>>()))
            .Callback<IEnumerable<SubjectPrerequisite>>(items =>
            {
                foreach (var item in items.ToList())
                {
                    store.Remove(item);
                }
            });

        var sut = CreateSut();

        var count = await sut.SyncPrerequisitesAsync();

        count.Should().Be(100);
        store.Should().HaveCount(100);
        store.Should().NotContain(obsolete);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
