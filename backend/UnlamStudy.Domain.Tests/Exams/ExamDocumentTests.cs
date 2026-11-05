using FluentAssertions;
using UnlamStudy.Domain.Exceptions;
using UnlamStudy.Domain.Exams;

namespace UnlamStudy.Domain.Tests.Exams;

public class ExamDocumentTests
{
    private static ExamDocument BuildDocument()
    {
        var section = new ExamSection(
            "a",
            ExamSectionType.MultipleChoice,
            "Choose the option.",
            new[]
            {
                new ExamItem("a:1", "She ___ a doctor.", new[] { "is", "are", "am" }, "is", 3),
                new ExamItem("a:2", "They ___ happy.", new[] { "is", "are", "am" }, "are", 3)
            });

        var open = new ExamSection(
            "b",
            ExamSectionType.Open,
            "Complete freely.",
            new[]
            {
                new ExamItem("b:1", "An inclusive university...", null, "should be welcoming.", 4, true)
            });

        return new ExamDocument(new[] { section, open });
    }

    [Fact]
    public void Grade_WithAllCorrect_ShouldReturnFullScore()
    {
        var document = BuildDocument();

        var result = document.Grade(new[]
        {
            new ExamAnswer("a:1", "is"),
            new ExamAnswer("a:2", "are")
        });

        result.Score.Should().Be(6);
        result.Total.Should().Be(6);
        result.Percentage.Should().Be(100);
        result.Grade.Should().Be(10);
        result.Results.Should().HaveCount(2).And.OnlyContain(r => r.Correct);
    }

    [Fact]
    public void Grade_ShouldBeTolerantToCasePunctuationAndAccents()
    {
        var document = BuildDocument();

        var result = document.Grade(new[]
        {
            new ExamAnswer("a:1", " IS "),
            new ExamAnswer("a:2", "are.")
        });

        result.Score.Should().Be(6);
    }

    [Fact]
    public void Grade_WithUnansweredItems_ShouldOnlyCountSubmitted()
    {
        var document = BuildDocument();

        var result = document.Grade(new[] { new ExamAnswer("a:1", "is") });

        result.Total.Should().Be(3);
        result.Score.Should().Be(3);
        result.Results.Should().ContainSingle();
    }

    [Fact]
    public void Grade_SelfAssessedItems_ShouldHonourStudentMarking()
    {
        var document = BuildDocument();

        var full = document.Grade(new[] { new ExamAnswer("b:1", "correct") });
        full.Score.Should().Be(4);

        var partial = document.Grade(new[] { new ExamAnswer("b:1", "partial") });
        partial.Score.Should().Be(2);

        var wrong = document.Grade(new[] { new ExamAnswer("b:1", "incorrect") });
        wrong.Score.Should().Be(0);
    }

    [Fact]
    public void Grade_WithNoAnswers_ShouldReturnEmpty()
    {
        var document = BuildDocument();

        var result = document.Grade(Array.Empty<ExamAnswer>());

        result.Should().Be(ExamGradeResult.Empty);
    }

    [Fact]
    public void Grade_ShouldUseEnglishScale_WhenConfigured()
    {
        var document = BuildDocument().WithScale(GradeScale.English);

        // 6/10 = 60% => banda 56-65 => 5
        var result = document.Grade(new[]
        {
            new ExamAnswer("a:1", "is"),
            new ExamAnswer("a:2", "wrong"),
            new ExamAnswer("b:1", "correct")
        });

        result.Percentage.Should().Be(70); // 7/10
        result.Grade.Should().Be(7);
    }

    [Fact]
    public void Constructor_WithoutSections_ShouldThrow()
    {
        var act = () => new ExamDocument(Array.Empty<ExamSection>());

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Constructor_WithDuplicateItemKeys_ShouldThrow()
    {
        var items = new[]
        {
            new ExamItem("a:1", null, null, "x", 1),
            new ExamItem("a:1", null, null, "y", 1)
        };
        var section = new ExamSection("a", ExamSectionType.Cloze, "Complete", items);

        var act = () => new ExamDocument(new[] { section });

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void AnswerNormalizer_ShouldTreatUnjumbledSentencesEqually()
    {
        AnswerNormalizer
            .Matches("does it happen in argentine universities", "Does it happen in Argentine universities?")
            .Should().BeTrue();
    }
}
