using FluentAssertions;
using UnlamStudy.Domain.Entities;
using UnlamStudy.Domain.Enums;
using UnlamStudy.Domain.Exams;
using UnlamStudy.Domain.Exceptions;

namespace UnlamStudy.Domain.Tests.Entities;

public class ExamTests
{
    private static ExamDocument BuildDocument()
    {
        var section = new ExamSection(
            "a",
            ExamSectionType.MultipleChoice,
            "Choose",
            new[] { new ExamItem("a:1", "She ___ a doctor.", new[] { "is", "are" }, "is", 1) });

        return new ExamDocument(new[] { section });
    }

    private static Exam CreateValidExam() => new(
        Guid.NewGuid(),
        Guid.NewGuid(),
        "Práctica Extra",
        "Equality",
        ExamType.Parcial1,
        1,
        Guid.NewGuid(),
        BuildDocument());

    [Fact]
    public void Constructor_WithValidData_ShouldCreatePendingExam()
    {
        var before = DateTime.UtcNow;

        var exam = CreateValidExam();

        exam.Status.Should().Be(ExamStatus.Pending);
        exam.IsApproved.Should().BeFalse();
        exam.ItemCount.Should().Be(1);
        exam.SectionCount.Should().Be(1);
        exam.CreatedAt.Should().BeOnOrAfter(before).And.BeOnOrBefore(DateTime.UtcNow);
    }

    [Fact]
    public void Constructor_WithEmptyTitle_ShouldThrow()
    {
        var act = () => new Exam(
            Guid.NewGuid(), Guid.NewGuid(), "  ", "d", ExamType.Parcial1, 1, Guid.NewGuid(), BuildDocument());

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Constructor_WithEmptyUploader_ShouldThrow()
    {
        var act = () => new Exam(
            Guid.NewGuid(), Guid.NewGuid(), "T", "d", ExamType.Parcial1, 1, Guid.Empty, BuildDocument());

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Constructor_WithEmptySubject_ShouldThrow()
    {
        var act = () => new Exam(
            Guid.NewGuid(), Guid.Empty, "T", "d", ExamType.Parcial1, 1, Guid.NewGuid(), BuildDocument());

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Approve_ShouldChangeStatusToApproved()
    {
        var exam = CreateValidExam();

        exam.Approve();

        exam.Status.Should().Be(ExamStatus.Approved);
        exam.IsApproved.Should().BeTrue();
    }

    [Fact]
    public void Approve_WhenAlreadyApproved_ShouldThrow()
    {
        var exam = CreateValidExam();
        exam.Approve();

        var act = () => exam.Approve();

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Reject_ShouldChangeStatusToRejected()
    {
        var exam = CreateValidExam();

        exam.Reject();

        exam.Status.Should().Be(ExamStatus.Rejected);
    }
}
