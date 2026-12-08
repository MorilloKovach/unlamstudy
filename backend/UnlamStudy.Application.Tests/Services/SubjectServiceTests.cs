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
    private readonly Mock<IUserSubjectRepository> _userSubjects = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    private SubjectService CreateSut() => new(_subjects.Object, _userSubjects.Object, _unitOfWork.Object);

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
        dto.IsMine.Should().BeTrue();
        dto.IsApproved.Should().BeTrue();
        dto.Grade.Should().Be(9);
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
    public async Task MarkMySubjectApprovedAsync_WhenNotMarked_ShouldAddSubjectWithGrade()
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
    public async Task MarkMySubjectApprovedAsync_WhenAlreadyMarked_ShouldUpdateGrade()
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

        userSubject.Grade.Should().Be(10);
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
    public async Task ClearMySubjectApprovalAsync_WhenApproved_ShouldClearGradeAndSave()
    {
        var userId = Guid.NewGuid();
        var subjectId = Guid.NewGuid();
        var userSubject = new UserSubject(Guid.NewGuid(), userId, subjectId);
        userSubject.MarkApproved(7);
        _userSubjects.Setup(r => r.GetAsync(userId, subjectId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(userSubject);

        var sut = CreateSut();

        await sut.ClearMySubjectApprovalAsync(userId, subjectId);

        userSubject.IsApproved.Should().BeFalse();
        userSubject.Grade.Should().BeNull();
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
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
}
