using FluentAssertions;
using UnlamStudy.Application.Seed;
using UnlamStudy.Domain.Enums;
using UnlamStudy.Domain.Exams;

namespace UnlamStudy.Application.Tests.Seed;

public class AlgebraFirstPartialTests
{
    [Fact]
    public void JsonDocument_ShouldParseAsDevelopmentExamWithStepByStepResolutions()
    {
        var imported = ExamJson.Parse(AlgebraFirstPartial.JsonDocument);

        imported.Title.Should().Be(AlgebraFirstPartial.Title);
        imported.Type.Should().Be(ExamType.Parcial1);
        imported.Model.Should().Be(1);

        var sections = imported.Document.Sections;
        sections.Should().HaveCount(4);
        sections.Should().OnlyContain(section => section.Type == ExamSectionType.Open);
        sections.Select(section => section.Id).Should().Equal("1", "2", "3", "4");
        imported.Document.ItemCount.Should().Be(8);

        // Todos los incisos son autoevaluados, con desarrollo en pasos y respuesta final.
        var items = imported.Document.Items.ToList();
        items.Should().OnlyContain(item => item.SelfAssessed && item.Expected.Length > 0);
        items.Should().OnlyContain(item => item.Steps.Count >= 3 && !string.IsNullOrWhiteSpace(item.Answer));

        // Los pasos llegan sin el prefijo "Paso N:" (el cliente los numera al mostrarlos).
        items.Should().OnlyContain(item =>
            item.Steps.All(step => !step.StartsWith("Paso", StringComparison.OrdinalIgnoreCase)));

        // 2 puntos por inciso: la marca "Más o menos" acredita 1 punto (la mitad).
        items.Should().OnlyContain(item => item.Points == 2);

        var first = sections[0];
        first.Passage.Should().Contain("vectores");
        first.Items.Select(item => item.Key).Should().Equal("1:1", "1:2");
        first.Items[0].Prompt.Should().StartWith("a)");
        first.Items[0].Steps.Should().HaveCount(7);
        first.Items[0].Steps[0].Should().Contain("proyección");
        first.Items[0].Answer.Should().Contain(@"\dfrac{2}{7}");
        first.Items[1].Answer.Should().Contain(@"\|\vec{w}\| = 6");
    }

    [Fact]
    public void JsonDocument_ShouldIncludeTheAnswersOfTheMatricesAndDeterminantsExercises()
    {
        var imported = ExamJson.Parse(AlgebraFirstPartial.JsonDocument);
        var items = imported.Document.Items.ToList();

        // 3b: sistema compatible indeterminado resuelto con Rouché-Frobenius.
        var system = items.Single(item => item.Key == "3:2");
        system.Prompt.Should().Contain("Rouché-Frobenius");
        system.Answer.Should().Contain(@"-\dfrac{t}{2}");

        // 4a: Laplace + propiedades de filas; A resulta inversible.
        var laplace = items.Single(item => item.Key == "4:1");
        laplace.Answer.Should().Contain(@"\det(A) = -4");
        laplace.Answer.Should().Contain("A^{-1}");

        // 4b: las columnas de N viven en un subespacio de dimensión 3, así que det(N) = 0.
        var determinant = items.Single(item => item.Key == "4:2");
        determinant.Steps.Should().HaveCount(4);
        determinant.Answer.Should().Contain(@"\det(N) = 0");
    }
}
