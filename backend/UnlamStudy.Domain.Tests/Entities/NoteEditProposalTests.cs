using FluentAssertions;
using UnlamStudy.Domain.Entities;
using UnlamStudy.Domain.Enums;
using UnlamStudy.Domain.Exceptions;

namespace UnlamStudy.Domain.Tests.Entities;

public class NoteEditProposalTests
{
    private const string ValidContent =
        "# Tema\n\nContenido suficientemente largo para superar el mínimo de cincuenta caracteres.";

    private static NoteEditProposal CreateValidProposal(Guid? authorId = null) => new(
        Guid.NewGuid(),
        Guid.NewGuid(),
        authorId ?? Guid.NewGuid(),
        "Título propuesto",
        ValidContent,
        "Mejora de redacción",
        1);

    [Fact]
    public void Constructor_WithValidData_ShouldCreatePendingProposal()
    {
        var proposal = CreateValidProposal();

        proposal.Status.Should().Be(NoteProposalStatus.Pending);
        proposal.BaseVersion.Should().Be(1);
        proposal.ChangeSummary.Should().Be("Mejora de redacción");
        proposal.ReviewedAt.Should().BeNull();
    }

    [Fact]
    public void Constructor_WithInvalidBaseVersion_ShouldThrow()
    {
        var act = () => new NoteEditProposal(
            Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(),
            "Título propuesto", ValidContent, null, 0);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Approve_ShouldMarkAsApprovedAndRegisterReviewer()
    {
        var proposal = CreateValidProposal();
        var reviewerId = Guid.NewGuid();

        proposal.Approve(reviewerId);

        proposal.Status.Should().Be(NoteProposalStatus.Approved);
        proposal.ReviewedById.Should().Be(reviewerId);
        proposal.ReviewedAt.Should().NotBeNull();
    }

    [Fact]
    public void Approve_WhenReviewerIsAuthor_ShouldThrow()
    {
        var authorId = Guid.NewGuid();
        var proposal = CreateValidProposal(authorId);

        var act = () => proposal.Approve(authorId);

        act.Should().Throw<DomainException>().WithMessage("*tu propia*");
        proposal.Status.Should().Be(NoteProposalStatus.Pending);
    }

    [Fact]
    public void Approve_WhenAlreadyReviewed_ShouldThrow()
    {
        var proposal = CreateValidProposal();
        proposal.Approve(Guid.NewGuid());

        var act = () => proposal.Approve(Guid.NewGuid());

        act.Should().Throw<DomainException>().WithMessage("*ya fue revisada*");
    }

    [Fact]
    public void Reject_ShouldMarkAsRejectedAndStoreReason()
    {
        var proposal = CreateValidProposal();
        var reviewerId = Guid.NewGuid();

        proposal.Reject(reviewerId, "No aporta contenido nuevo");

        proposal.Status.Should().Be(NoteProposalStatus.Rejected);
        proposal.ReviewedById.Should().Be(reviewerId);
        proposal.ReviewNote.Should().Be("No aporta contenido nuevo");
    }

    [Fact]
    public void IsStale_WhenVersionDiffers_ShouldReturnTrue()
    {
        var proposal = CreateValidProposal();

        proposal.IsStale(2).Should().BeTrue();
        proposal.IsStale(1).Should().BeFalse();
    }
}
