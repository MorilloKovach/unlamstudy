using FluentAssertions;
using UnlamStudy.Domain.Exceptions;
using UnlamStudy.Domain.Guides;

namespace UnlamStudy.Domain.Tests.Guides;

public class GuideDocumentTests
{
    private static GuideDocument BuildDocument()
    {
        var first = new GuideTopic(
            1,
            "Clasificación de organizaciones",
            new[] { GuideBlock.Paragraph("Contenido del tema 1.") },
            new[]
            {
                new TrueFalseQuestion("Las empresas tienen fines de lucro.", true, "Explicación 1."),
                new TrueFalseQuestion("El Estado es una ONG.", false, "Explicación 2.")
            },
            new[]
            {
                new MultipleChoiceQuestion(
                    "¿Qué sector integra la industria?",
                    new[] { "Primario", "Secundario", "Terciario" },
                    1,
                    "Explicación MC."),
                new MultipleChoiceQuestion(
                    "¿Qué ley regula las sociedades comerciales?",
                    new[] { "Ley 19.550", "Ley 11.723" },
                    0,
                    "Explicación MC 2.")
            });

        var second = new GuideTopic(
            2,
            "Trámites",
            new[] { GuideBlock.Bullets(new[] { "Paso uno.", "Paso dos." }) },
            new[] { new TrueFalseQuestion("El trámite es presencial.", false, "Explicación.") });

        return new GuideDocument(new[] { first, second });
    }

    [Fact]
    public void Constructor_WithoutTopics_ShouldThrow()
    {
        var act = () => new GuideDocument(Array.Empty<GuideTopic>());

        act.Should().Throw<DomainException>().WithMessage("*al menos un tema*");
    }

    [Fact]
    public void Constructor_WithDuplicateTopicNumbers_ShouldThrow()
    {
        var topics = new[]
        {
            new GuideTopic(1, "A", new[] { GuideBlock.Paragraph("x") },
                new[] { new TrueFalseQuestion("a", true) }),
            new GuideTopic(1, "B", new[] { GuideBlock.Paragraph("y") },
                new[] { new TrueFalseQuestion("b", true) })
        };

        var act = () => new GuideDocument(topics);

        act.Should().Throw<DomainException>().WithMessage("*tema 1*");
    }

    [Fact]
    public void TopicCount_And_QuestionCount_ShouldSummarizeTheGuide()
    {
        var document = BuildDocument();

        document.TopicCount.Should().Be(2);
        document.QuestionCount.Should().Be(5);
        document.HasTopics.Should().BeTrue();
    }

    [Theory]
    [InlineData("true")]
    [InlineData("Verdadero")]
    [InlineData(" SI ")]
    [InlineData("1")]
    public void CheckAnswer_TrueFalse_ShouldAcceptSharedSpellings(string answer)
    {
        var document = BuildDocument();

        var result = document.CheckAnswer(1, GuideQuizKind.TrueFalse, 0, answer);

        result.Correct.Should().BeTrue();
        result.CorrectAnswer.Should().Be("Verdadero");
        result.Explanation.Should().Be("Explicación 1.");
    }

    [Theory]
    [InlineData("falso")]
    [InlineData("no")]
    [InlineData("0")]
    public void CheckAnswer_TrueFalse_WhenWrong_ShouldReturnCorrectAnswerAndExplanation(string answer)
    {
        var document = BuildDocument();

        var result = document.CheckAnswer(1, GuideQuizKind.TrueFalse, 0, answer);

        result.Correct.Should().BeFalse();
        result.CorrectAnswer.Should().Be("Verdadero");
        result.Explanation.Should().Be("Explicación 1.");
    }

    [Fact]
    public void CheckAnswer_MultipleChoice_ShouldAcceptOptionIndexAndText()
    {
        var document = BuildDocument();

        var byIndex = document.CheckAnswer(1, GuideQuizKind.MultipleChoice, 0, "1");
        var byText = document.CheckAnswer(1, GuideQuizKind.MultipleChoice, 0, " secundario ");

        byIndex.Correct.Should().BeTrue();
        byText.Correct.Should().BeTrue();
        byText.CorrectAnswer.Should().Be("Secundario");
        byText.Explanation.Should().Be("Explicación MC.");
    }

    [Fact]
    public void CheckAnswer_MultipleChoice_WhenWrong_ShouldReturnCorrectOption()
    {
        var document = BuildDocument();

        var result = document.CheckAnswer(1, GuideQuizKind.MultipleChoice, 1, "Ley 11.723");

        result.Correct.Should().BeFalse();
        result.CorrectAnswer.Should().Be("Ley 19.550");
    }

    [Fact]
    public void CheckAnswer_WithUnknownTopic_ShouldThrow()
    {
        var document = BuildDocument();

        var act = () => document.CheckAnswer(9, GuideQuizKind.TrueFalse, 0, "true");

        act.Should().Throw<DomainException>().WithMessage("*tema 9*");
    }

    [Fact]
    public void CheckAnswer_WithOutOfRangeIndex_ShouldThrow()
    {
        var document = BuildDocument();

        var act = () => document.CheckAnswer(1, GuideQuizKind.TrueFalse, 5, "true");

        act.Should().Throw<DomainException>().WithMessage("*posición 6*");
    }

    [Fact]
    public void CheckAnswer_WithInvalidTrueFalseAnswer_ShouldThrow()
    {
        var document = BuildDocument();

        var act = () => document.CheckAnswer(1, GuideQuizKind.TrueFalse, 0, "quizás");

        act.Should().Throw<DomainException>().WithMessage("*Verdadero o Falso*");
    }

    [Fact]
    public void CheckAnswer_WithUnknownOption_ShouldThrow()
    {
        var document = BuildDocument();

        var act = () => document.CheckAnswer(1, GuideQuizKind.MultipleChoice, 0, "Cuaternario");

        act.Should().Throw<DomainException>().WithMessage("*no pertenece*");
    }

    [Fact]
    public void FindTopic_ShouldReturnTopicOrNull()
    {
        var document = BuildDocument();

        document.FindTopic(2)!.Title.Should().Be("Trámites");
        document.FindTopic(7).Should().BeNull();
    }
}
