using FluentAssertions;
using UnlamStudy.Domain.Entities;
using UnlamStudy.Domain.Exceptions;

namespace UnlamStudy.Domain.Tests.Entities;

public class UnitTests
{
    [Fact]
    public void Constructor_WithValidData_ShouldCreateUnit()
    {
        var subjectId = Guid.NewGuid();

        var unit = new Unit(Guid.NewGuid(), subjectId, 3, "Conjuntos");

        unit.SubjectId.Should().Be(subjectId);
        unit.UnitNumber.Should().Be(3);
        unit.Title.Should().Be("Conjuntos");
    }

    [Fact]
    public void Constructor_WithEmptySubjectId_ShouldThrowDomainException()
    {
        var act = () => new Unit(Guid.NewGuid(), Guid.Empty, 1, "Unidad");

        act.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    public void Constructor_WithInvalidUnitNumber_ShouldThrowDomainException(int number)
    {
        var act = () => new Unit(Guid.NewGuid(), Guid.NewGuid(), number, "Unidad");

        act.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithEmptyTitle_ShouldThrowDomainException(string title)
    {
        var act = () => new Unit(Guid.NewGuid(), Guid.NewGuid(), 1, title);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Rename_ShouldUpdateTitle()
    {
        var unit = new Unit(Guid.NewGuid(), Guid.NewGuid(), 1, "Título viejo");

        unit.Rename("  Organización y estructuras  ");

        unit.Title.Should().Be("Organización y estructuras");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Rename_WithEmptyTitle_ShouldThrowDomainException(string title)
    {
        var unit = new Unit(Guid.NewGuid(), Guid.NewGuid(), 1, "Unidad");

        var act = () => unit.Rename(title);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void MoveTo_ShouldUpdateUnitNumber()
    {
        var unit = new Unit(Guid.NewGuid(), Guid.NewGuid(), 1, "Unidad");

        unit.MoveTo(7);

        unit.UnitNumber.Should().Be(7);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void MoveTo_WithInvalidNumber_ShouldThrowDomainException(int number)
    {
        var unit = new Unit(Guid.NewGuid(), Guid.NewGuid(), 1, "Unidad");

        var act = () => unit.MoveTo(number);

        act.Should().Throw<DomainException>();
    }
}
