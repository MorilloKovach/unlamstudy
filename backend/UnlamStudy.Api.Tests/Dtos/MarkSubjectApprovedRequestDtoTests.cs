using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using FluentAssertions;
using UnlamStudy.Application.Dtos.Subjects;

namespace UnlamStudy.Api.Tests.Dtos;

public class MarkSubjectApprovedRequestDtoTests
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    [Fact]
    public void Deserialize_WithoutGrade_ShouldAllowApprovalWithoutGrade()
    {
        var request = JsonSerializer.Deserialize<MarkSubjectApprovedRequestDto>("{}", JsonOptions);

        request.Should().NotBeNull();
        request!.Grade.Should().BeNull();
    }

    [Fact]
    public void Deserialize_WithDecimalGrade_ShouldRejectIt()
    {
        var act = () => JsonSerializer.Deserialize<MarkSubjectApprovedRequestDto>(
            "{\"grade\":8.5}",
            JsonOptions);

        act.Should().Throw<JsonException>();
    }

    [Theory]
    [InlineData(4)]
    [InlineData(7)]
    [InlineData(10)]
    public void Validate_WithIntegerGradeInRange_ShouldPass(int grade)
    {
        var results = new List<ValidationResult>();
        var request = new MarkSubjectApprovedRequestDto(grade);

        var isValid = Validator.TryValidateObject(
            request,
            new ValidationContext(request),
            results,
            validateAllProperties: true);

        isValid.Should().BeTrue();
        results.Should().BeEmpty();
    }

    [Theory]
    [InlineData(3)]
    [InlineData(11)]
    public void Validate_WithGradeOutOfRange_ShouldFail(int grade)
    {
        var results = new List<ValidationResult>();
        var request = new MarkSubjectApprovedRequestDto(grade);

        var isValid = Validator.TryValidateObject(
            request,
            new ValidationContext(request),
            results,
            validateAllProperties: true);

        isValid.Should().BeFalse();
        results.Should().ContainSingle();
    }
}
