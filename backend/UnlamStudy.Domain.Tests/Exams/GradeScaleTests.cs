using FluentAssertions;
using UnlamStudy.Domain.Exceptions;
using UnlamStudy.Domain.Exams;

namespace UnlamStudy.Domain.Tests.Exams;

public class GradeScaleTests
{
    [Theory]
    [InlineData(100, 10)]
    [InlineData(95, 9)]
    [InlineData(90, 9)]
    [InlineData(80, 8)]
    [InlineData(75, 7)]
    [InlineData(70, 7)]
    [InlineData(50, 5)]
    [InlineData(10, 1)]
    [InlineData(0, 1)]
    public void Percentage_Scale_ShouldMapProportionally(int percentage, int expectedGrade)
    {
        GradeScale.Percentage.GradeFor(percentage).Should().Be(expectedGrade);
    }

    [Theory]
    [InlineData(100, 10)]
    [InlineData(96, 10)]
    [InlineData(95, 9)]
    [InlineData(86, 9)]
    [InlineData(85, 8)]
    [InlineData(76, 8)]
    [InlineData(75, 7)]
    [InlineData(70, 7)]
    [InlineData(69, 6)]
    [InlineData(66, 6)]
    [InlineData(65, 5)]
    [InlineData(56, 5)]
    [InlineData(55, 4)]
    [InlineData(50, 4)]
    [InlineData(49, 2)]
    [InlineData(0, 2)]
    public void English_Scale_ShouldFollowUnlamBands(int percentage, int expectedGrade)
    {
        GradeScale.English.GradeFor(percentage).Should().Be(expectedGrade);
    }

    [Theory]
    [InlineData("unlam_ingles")]
    [InlineData("INGLES")]
    [InlineData("English")]
    public void FromName_ShouldResolveEnglishScale(string name)
    {
        GradeScale.FromName(name).Should().BeSameAs(GradeScale.English);
    }

    [Theory]
    [InlineData("porcentaje")]
    [InlineData("desconocida")]
    [InlineData(null)]
    public void FromName_ShouldFallbackToPercentage(string? name)
    {
        GradeScale.FromName(name).Should().BeSameAs(GradeScale.Percentage);
    }

    [Fact]
    public void CustomBands_ShouldBeUsedWhenBandBased()
    {
        var scale = new GradeScale("custom", "Custom", new[]
        {
            new GradeBand(0, 49, 1),
            new GradeBand(50, 100, 7)
        });

        scale.IsBandBased.Should().BeTrue();
        scale.GradeFor(40).Should().Be(1);
        scale.GradeFor(70).Should().Be(7);
    }

    [Theory]
    [InlineData(-1, 50, 5)]
    [InlineData(60, 40, 5)]
    [InlineData(0, 100, 11)]
    [InlineData(0, 100, 0)]
    public void GradeBand_WithInvalidValues_ShouldThrow(int min, int max, int grade)
    {
        var act = () => new GradeBand(min, max, grade);

        act.Should().Throw<DomainException>();
    }
}
