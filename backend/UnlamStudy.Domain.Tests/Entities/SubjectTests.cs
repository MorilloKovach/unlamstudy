using FluentAssertions;
using UnlamStudy.Domain.Entities;
using UnlamStudy.Domain.Exceptions;

namespace UnlamStudy.Domain.Tests.Entities;

public class SubjectTests
{
    [Fact]
    public void Constructor_WithValidData_ShouldCreateSubject()
    {
        var id = Guid.NewGuid();

        var subject = new Subject(id, "Análisis Matemático I", "am1", 1);

        subject.Id.Should().Be(id);
        subject.Name.Should().Be("Análisis Matemático I");
        subject.Code.Should().Be("AM1");
        subject.Year.Should().Be(1);
        subject.Units.Should().BeEmpty();
    }

    [Theory]
    [InlineData("", "AM1")]
    [InlineData("   ", "AM1")]
    [InlineData("Análisis Matemático I", "")]
    public void Constructor_WithMissingRequiredFields_ShouldThrowDomainException(string name, string code)
    {
        var act = () => new Subject(Guid.NewGuid(), name, code, 1);

        act.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_WithInvalidYear_ShouldThrowDomainException(int year)
    {
        var act = () => new Subject(Guid.NewGuid(), "Materia", "M1", year);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void AddUnit_ShouldAttachUnitToSubject()
    {
        var subject = new Subject(Guid.NewGuid(), "Matemática Discreta", "MD", 1);

        var unit = subject.AddUnit(1, "Lógica proposicional");

        subject.Units.Should().ContainSingle();
        unit.SubjectId.Should().Be(subject.Id);
        unit.UnitNumber.Should().Be(1);
        unit.Title.Should().Be("Lógica proposicional");
    }

    [Fact]
    public void AddUnit_WithDuplicatedNumber_ShouldThrowDomainException()
    {
        var subject = new Subject(Guid.NewGuid(), "Matemática Discreta", "MD", 1);
        subject.AddUnit(1, "Lógica proposicional");

        var act = () => subject.AddUnit(1, "Otra unidad");

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void RemoveUnit_ShouldDetachUnitFromSubject()
    {
        var subject = new Subject(Guid.NewGuid(), "Matemática Discreta", "MD", 1);
        var unit = subject.AddUnit(1, "Lógica proposicional");

        subject.RemoveUnit(unit);

        subject.Units.Should().BeEmpty();
    }

    [Fact]
    public void RemoveUnit_WithUnitFromAnotherSubject_ShouldThrowDomainException()
    {
        var subject = new Subject(Guid.NewGuid(), "Matemática Discreta", "MD", 1);
        var other = new Subject(Guid.NewGuid(), "Otra materia", "OT", 1);
        var foreignUnit = other.AddUnit(1, "Otra unidad");

        var act = () => subject.RemoveUnit(foreignUnit);

        act.Should().Throw<DomainException>();
    }
}
