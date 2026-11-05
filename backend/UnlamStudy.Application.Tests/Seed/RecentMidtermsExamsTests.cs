using FluentAssertions;
using UnlamStudy.Application.Seed;
using UnlamStudy.Domain.Enums;
using UnlamStudy.Domain.Exams;

namespace UnlamStudy.Application.Tests.Seed;

public class RecentMidtermsExamsTests
{
    [Fact]
    public void BuildJsonDocuments_ShouldBuildOnePlayableExamPerParcial()
    {
        var documents = RecentMidtermsExams.BuildJsonDocuments();

        documents.Should().HaveCount(2);

        var first = ExamJson.Parse(documents[0]);
        first.Title.Should().Be("Primer parcial — Tema 1 (preguntas reales)");
        first.Type.Should().Be(ExamType.Parcial1);
        first.Model.Should().Be(1);
        AssertRounds(first.Document, trueFalse: 7, multipleChoice: 13);

        var second = ExamJson.Parse(documents[1]);
        second.Title.Should().Be("Primer parcial — Tema 2 (preguntas reales)");
        second.Type.Should().Be(ExamType.Parcial1);
        second.Model.Should().Be(2);
        AssertRounds(second.Document, trueFalse: 8, multipleChoice: 12);

        // Cada respuesta debe pertenecer a las opciones del ítem (el importador ya lo valida).
        foreach (var section in first.Document.Sections.Concat(second.Document.Sections))
        {
            section.Items.Should().OnlyContain(item => item.Options.Contains(item.Expected));
        }
    }

    private static void AssertRounds(ExamDocument document, int trueFalse, int multipleChoice)
    {
        document.Sections.Should().HaveCount(2);
        document.Sections.Should().OnlyContain(section => section.Type == ExamSectionType.MultipleChoice);

        var trueFalseSection = document.Sections[0];
        trueFalseSection.Items.Should().HaveCount(trueFalse);
        trueFalseSection.Items.Should().OnlyContain(
            item => item.Options.SequenceEqual(new[] { "Verdadero", "Falso" }));

        var multipleChoiceSection = document.Sections[1];
        multipleChoiceSection.Items.Should().HaveCount(multipleChoice);
    }
}
