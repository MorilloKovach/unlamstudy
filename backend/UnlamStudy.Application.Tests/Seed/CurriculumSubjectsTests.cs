using FluentAssertions;
using UnlamStudy.Application.Seed;

namespace UnlamStudy.Application.Tests.Seed;

public class CurriculumSubjectsTests
{
    [Fact]
    public void Create_ShouldMatchOfficialUnlamPlan2023CountsAndUniqueCodes()
    {
        var subjects = CurriculumSubjects.Create();

        subjects.Should().HaveCount(63);
        subjects.Select(s => s.Code).Distinct(StringComparer.OrdinalIgnoreCase).Should().HaveCount(63);
        subjects.Count(s => s.Year == 1).Should().Be(14);
        subjects.Count(s => s.Year == 2).Should().Be(17);
        subjects.Count(s => s.Year == 3).Should().Be(13);
        subjects.Count(s => s.Year == 4).Should().Be(12);
        subjects.Count(s => s.Year == 5).Should().Be(7);
    }

    [Fact]
    public void CreateUpperYears_ShouldMatchOfficialUnlamCodesForSecondToFifthYear()
    {
        var subjects = CurriculumSubjects.CreateUpperYears();

        subjects.Should().HaveCount(49);
        subjects.Should().OnlyContain(s => s.Year >= 2 && s.Year <= 5);
        subjects.Select(s => s.Code).Should().BeEquivalentTo(new[]
        {
            // 2.º año
            "00902", "00912", "03633", "03634", "03635", "03636", "03637", "03638", "03676",
            "00903", "03639", "03640", "03641", "03642", "03643", "03644", "03680",
            // 3.º año
            "00904", "03645", "03646", "03647", "03648", "03649", "03650", "03675",
            "03651", "03652", "03653", "03654", "03655",
            // 4.º año
            "03656", "03657", "03658", "03659", "03660", "03661",
            "03662", "03663", "03664", "03665", "03666", "03667",
            // 5.º año
            "03668", "03669", "03670", "03672", "03673", "03674", "03671"
        });
    }

    [Fact]
    public void CreateUpperYears_ShouldLeaveUnitsEmptyForSecondToFifthYear()
    {
        var upperYears = CurriculumSubjects.CreateUpperYears();

        upperYears.Should().OnlyContain(s => s.Units.Count == 0);
    }

    [Fact]
    public void Create_ShouldPreserveFirstYearUnitsAndLeaveUpperYearsWithoutUnits()
    {
        var subjects = CurriculumSubjects.Create();

        subjects.Where(s => s.Year == 1).Should().OnlyContain(s => s.Units.Count > 0);
        subjects.Where(s => s.Year > 1).Should().OnlyContain(s => s.Units.Count == 0);
    }

    [Theory]
    [InlineData("00902", "Inglés Nivel II", 2)]
    [InlineData("00912", "Computación Nivel II", 2)]
    [InlineData("00903", "Inglés Nivel III", 2)]
    [InlineData("03680", "Taller de Integración", 2)]
    [InlineData("00904", "Inglés Nivel IV", 3)]
    [InlineData("03675", "Práctica Profesional Supervisada", 3)]
    [InlineData("03672", "Electiva I", 5)]
    [InlineData("03673", "Electiva II", 5)]
    [InlineData("03674", "Electiva III", 5)]
    [InlineData("03671", "Proyecto Final de Carrera", 5)]
    public void CreateUpperYears_ShouldIncludeTransversalsElectivesPpsAndFinalProject(
        string code,
        string expectedName,
        int expectedYear)
    {
        var subject = CurriculumSubjects.CreateUpperYears().Single(s => s.Code == code);

        subject.Name.Should().Be(expectedName);
        subject.Year.Should().Be(expectedYear);
        subject.Units.Should().BeEmpty();
    }
}
