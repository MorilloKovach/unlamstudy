using FluentAssertions;
using UnlamStudy.Domain.Entities;
using UnlamStudy.Domain.Enums;
using UnlamStudy.Domain.Exceptions;

namespace UnlamStudy.Domain.Tests.Entities;

public class ResourceTests
{
    private static Resource CreateValidResource() => new(
        Guid.NewGuid(),
        Guid.NewGuid(),
        "Resumen de parcial",
        "https://drive.google.com/file/d/abc",
        ResourceType.Drive,
        Guid.NewGuid());

    [Fact]
    public void Constructor_WithValidData_ShouldCreatePendingResource()
    {
        var before = DateTime.UtcNow;

        var resource = CreateValidResource();

        resource.Status.Should().Be(ResourceStatus.Pending);
        resource.IsApproved.Should().BeFalse();
        resource.CreatedAt.Should().BeOnOrAfter(before).And.BeOnOrBefore(DateTime.UtcNow);
    }

    [Fact]
    public void Constructor_WithEmptyUploadedById_ShouldThrowDomainException()
    {
        var act = () => new Resource(Guid.NewGuid(), Guid.NewGuid(), "T", "http://x.com", ResourceType.Video, Guid.Empty);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Constructor_WithEmptyUrl_ShouldThrowDomainException()
    {
        var act = () => new Resource(Guid.NewGuid(), Guid.NewGuid(), "T", "  ", ResourceType.Video, Guid.NewGuid());

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Approve_ShouldChangeStatusToApproved()
    {
        var resource = CreateValidResource();

        resource.Approve();

        resource.Status.Should().Be(ResourceStatus.Approved);
        resource.IsApproved.Should().BeTrue();
    }

    [Fact]
    public void Approve_WhenAlreadyApproved_ShouldThrowDomainException()
    {
        var resource = CreateValidResource();
        resource.Approve();

        var act = () => resource.Approve();

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Reject_ShouldChangeStatusToRejected()
    {
        var resource = CreateValidResource();

        resource.Reject();

        resource.Status.Should().Be(ResourceStatus.Rejected);
    }

    [Fact]
    public void CreateNote_WithValidData_ShouldCreatePendingMarkdownNote()
    {
        var content = "# Tema\n\nContenido suficientemente largo para superar el mínimo de cincuenta caracteres.";

        var note = Resource.CreateNote(
            Guid.NewGuid(), Guid.NewGuid(), "Apunte de prueba", content, Guid.NewGuid());

        note.ResourceType.Should().Be(ResourceType.Note);
        note.IsNote.Should().BeTrue();
        note.Status.Should().Be(ResourceStatus.Pending);
        note.Content.Should().Be(content);
        note.Url.Should().BeNull();
        note.Version.Should().Be(1);
    }

    [Fact]
    public void CreateNote_WithDangerousContent_ShouldThrow()
    {
        var act = () => Resource.CreateNote(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Apunte de prueba",
            "<script>alert('xss')</script>\n\nContenido suficientemente largo para pasar la validación.",
            Guid.NewGuid());

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void LinkConstructor_WithNoteType_ShouldThrow()
    {
        var act = () => new Resource(
            Guid.NewGuid(), Guid.NewGuid(), "Apunte de prueba", "https://x.com",
            ResourceType.Note, Guid.NewGuid());

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void ApplyEdit_OnApprovedNote_ShouldIncrementVersionAndRegisterEditor()
    {
        var note = Resource.CreateNote(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Apunte de prueba",
            "# Tema\n\nContenido suficientemente largo para superar el mínimo de cincuenta caracteres.",
            Guid.NewGuid());
        note.Approve();
        var editorId = Guid.NewGuid();
        var updatedContent = "# Tema actualizado\n\nNuevo contenido suficientemente largo para pasar la validación mínima.";

        note.ApplyEdit("Apunte actualizado", updatedContent, editorId);

        note.Version.Should().Be(2);
        note.Title.Should().Be("Apunte actualizado");
        note.Content.Should().Be(updatedContent);
        note.LastEditorId.Should().Be(editorId);
        note.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void ApplyEdit_OnPendingNote_ShouldThrow()
    {
        var note = Resource.CreateNote(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Apunte de prueba",
            "# Tema\n\nContenido suficientemente largo para superar el mínimo de cincuenta caracteres.",
            Guid.NewGuid());

        var act = () => note.ApplyEdit(
            "Apunte actualizado",
            "# Otro tema\n\nContenido suficientemente largo para superar el mínimo de cincuenta caracteres.",
            Guid.NewGuid());

        act.Should().Throw<DomainException>().WithMessage("*aprobado*");
    }

    [Fact]
    public void ApplyEdit_OnLinkResource_ShouldThrow()
    {
        var resource = CreateValidResource();
        resource.Approve();

        var act = () => resource.ApplyEdit(
            "Apunte actualizado",
            "# Otro tema\n\nContenido suficientemente largo para superar el mínimo de cincuenta caracteres.",
            Guid.NewGuid());

        act.Should().Throw<DomainException>().WithMessage("*Markdown*");
    }
}
