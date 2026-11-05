using FluentAssertions;
using UnlamStudy.Domain.Entities;
using UnlamStudy.Domain.Enums;
using UnlamStudy.Domain.Exceptions;
using UnlamStudy.Domain.Guides;

namespace UnlamStudy.Domain.Tests.Entities;

public class StudyGuideTests
{
    private static GuideDocument BuildDocument()
    {
        var topic = new GuideTopic(
            1,
            "Clasificación de organizaciones",
            new[] { GuideBlock.Paragraph("Contenido del tema.") },
            new[] { new TrueFalseQuestion("Las empresas tienen fines de lucro.", false, "Explicación.") },
            new[]
            {
                new MultipleChoiceQuestion(
                    "¿Qué sector integra la industria?",
                    new[] { "Primario", "Secundario" },
                    1,
                    "Explicación.")
            });

        return new GuideDocument(new[] { topic });
    }

    private static StudyGuide CreateValidGuide() => new(
        Guid.NewGuid(),
        Guid.NewGuid(),
        "Resumen de la materia",
        "Descripción",
        BuildDocument(),
        Guid.NewGuid());

    [Fact]
    public void Constructor_WithValidData_ShouldCreatePendingGuide()
    {
        var before = DateTime.UtcNow;

        var guide = CreateValidGuide();

        guide.Status.Should().Be(GuideStatus.Pending);
        guide.IsApproved.Should().BeFalse();
        guide.TopicCount.Should().Be(1);
        guide.QuestionCount.Should().Be(2);
        guide.CreatedAt.Should().BeOnOrAfter(before).And.BeOnOrBefore(DateTime.UtcNow);
    }

    [Fact]
    public void Constructor_WithEmptyId_ShouldThrow()
    {
        var act = () => new StudyGuide(
            Guid.Empty, Guid.NewGuid(), "T", "d", BuildDocument(), Guid.NewGuid());

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Constructor_WithEmptySubject_ShouldThrow()
    {
        var act = () => new StudyGuide(
            Guid.NewGuid(), Guid.Empty, "T", "d", BuildDocument(), Guid.NewGuid());

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Constructor_WithEmptyTitle_ShouldThrow()
    {
        var act = () => new StudyGuide(
            Guid.NewGuid(), Guid.NewGuid(), "  ", "d", BuildDocument(), Guid.NewGuid());

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Constructor_WithEmptyUploader_ShouldThrow()
    {
        var act = () => new StudyGuide(
            Guid.NewGuid(), Guid.NewGuid(), "T", "d", BuildDocument(), Guid.Empty);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Approve_ShouldChangeStatusToApproved()
    {
        var guide = CreateValidGuide();

        guide.Approve();

        guide.Status.Should().Be(GuideStatus.Approved);
        guide.IsApproved.Should().BeTrue();
    }

    [Fact]
    public void Approve_WhenAlreadyApproved_ShouldThrow()
    {
        var guide = CreateValidGuide();
        guide.Approve();

        var act = () => guide.Approve();

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Reject_ShouldChangeStatusToRejected()
    {
        var guide = CreateValidGuide();

        guide.Reject();

        guide.Status.Should().Be(GuideStatus.Rejected);
    }

    [Fact]
    public void Reject_WhenAlreadyRejected_ShouldThrow()
    {
        var guide = CreateValidGuide();
        guide.Reject();

        var act = () => guide.Reject();

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void ReplaceDocument_ShouldUpdateContentTitleAndTimestamp()
    {
        var guide = CreateValidGuide();
        var updated = new GuideDocument(new[]
        {
            new GuideTopic(
                1,
                "Tema renovado",
                new[] { GuideBlock.Heading("Subtítulo") },
                new[] { new TrueFalseQuestion("Afirmación.", true, "Explicación.") })
        });

        guide.ReplaceDocument("Nuevo título", "Nueva descripción", updated);

        guide.Title.Should().Be("Nuevo título");
        guide.Description.Should().Be("Nueva descripción");
        guide.Document.Should().BeSameAs(updated);
        guide.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void ReplaceDocument_WithEmptyTitle_ShouldThrow()
    {
        var guide = CreateValidGuide();

        var act = () => guide.ReplaceDocument(" ", "d", BuildDocument());

        act.Should().Throw<DomainException>();
    }
}
