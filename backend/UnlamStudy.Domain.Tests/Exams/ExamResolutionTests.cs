using FluentAssertions;
using UnlamStudy.Domain.Exams;

namespace UnlamStudy.Domain.Tests.Exams;

public class ExamResolutionTests
{
    [Fact]
    public void SplitSteps_WithPasoLines_ShouldSplitAndStripMarkers()
    {
        var steps = ExamResolution.SplitSteps("Paso 1: Primero.\nSigue el paso.\nPaso 2: Segundo.");

        steps.Should().Equal("Primero.\nSigue el paso.", "Segundo.");
    }

    [Fact]
    public void SplitSteps_WithoutMarkers_ShouldReturnEmpty()
    {
        ExamResolution.SplitSteps("Resolución en prosa, sin pasos.").Should().BeEmpty();
        ExamResolution.SplitSteps(string.Empty).Should().BeEmpty();
        ExamResolution.SplitSteps(null).Should().BeEmpty();
    }

    [Fact]
    public void SplitSteps_ShouldKeepThePreambleWithTheFirstStep()
    {
        var steps = ExamResolution.SplitSteps("Planteo general.\nPaso 1: Primero.\nPaso 2: Segundo.");

        steps.Should().Equal("Planteo general.\nPrimero.", "Segundo.");
    }

    [Fact]
    public void ExtractFinalAnswer_ShouldTakeTheAnswerLineAndRemoveIt()
    {
        var (answer, remaining) = ExamResolution.ExtractFinalAnswer("Paso 1: Uno.\nRespuesta final: $x = 2$.");

        answer.Should().Be("$x = 2$.");
        remaining.Should().Be("Paso 1: Uno.");
    }

    [Fact]
    public void ExtractFinalAnswer_WithResultadoVariant_ShouldAlsoWork()
    {
        var (answer, _) = ExamResolution.ExtractFinalAnswer("Paso 1: Uno.\nResultado: 42");

        answer.Should().Be("42");
    }

    [Fact]
    public void ExtractFinalAnswer_WithoutAnswerLine_ShouldReturnNull()
    {
        var (answer, kept) = ExamResolution.ExtractFinalAnswer("Paso 1: Uno.");

        answer.Should().BeNull();
        kept.Should().Be("Paso 1: Uno.");
    }

    [Fact]
    public void CleanStep_ShouldRemoveTheStepPrefix()
    {
        ExamResolution.CleanStep("Paso 3: Calculamos el determinante.").Should().Be("Calculamos el determinante.");
        ExamResolution.CleanStep("Sin prefijo.").Should().Be("Sin prefijo.");
        ExamResolution.CleanStep("   ").Should().BeEmpty();
    }
}
