using FluentAssertions;
using UnlamStudy.Domain.Entities;
using UnlamStudy.Domain.Enums;
using UnlamStudy.Domain.Exceptions;

namespace UnlamStudy.Domain.Tests.Entities;

public class UnitProposalTests
{
    private static UnitProposalItem BuildItem(int number, string title, Guid? existingUnitId = null) =>
        new(Guid.NewGuid(), existingUnitId, number, title);

    private static UnitProposal CreateValidProposal(Guid? authorId = null) => new(
        Guid.NewGuid(),
        Guid.NewGuid(),
        authorId ?? Guid.NewGuid(),
        new[]
        {
            BuildItem(1, "Lógica proposicional"),
            BuildItem(2, "Conjuntos"),
        },
        "Actualizo el temario");

    [Fact]
    public void Constructor_WithValidData_ShouldCreatePendingProposal()
    {
        var proposal = CreateValidProposal();

        proposal.Status.Should().Be(UnitProposalStatus.Pending);
        proposal.ChangeSummary.Should().Be("Actualizo el temario");
        proposal.Items.Should().HaveCount(2);
        proposal.Items.Select(item => item.UnitNumber).Should().BeEquivalentTo(new[] { 1, 2 });
        proposal.ReviewedAt.Should().BeNull();
    }

    [Fact]
    public void Constructor_WithoutItems_ShouldThrow()
    {
        var act = () => new UnitProposal(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            Array.Empty<UnitProposalItem>(),
            null);

        act.Should().Throw<DomainException>().WithMessage("*al menos una unidad*");
    }

    [Fact]
    public void Constructor_WithDuplicatedNumbers_ShouldThrow()
    {
        var act = () => new UnitProposal(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            new[] { BuildItem(1, "Lógica"), BuildItem(1, "Conjuntos") },
            null);

        act.Should().Throw<DomainException>().WithMessage("*números*");
    }

    [Fact]
    public void Constructor_WithDuplicatedTitles_ShouldThrow()
    {
        var act = () => new UnitProposal(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            new[] { BuildItem(1, "Lógica"), BuildItem(2, "lógica") },
            null);

        act.Should().Throw<DomainException>().WithMessage("*títulos*");
    }

    [Fact]
    public void Constructor_WithDuplicatedExistingUnitReference_ShouldThrow()
    {
        var existingId = Guid.NewGuid();

        var act = () => new UnitProposal(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            new[]
            {
                BuildItem(1, "Lógica", existingId),
                BuildItem(2, "Conjuntos", existingId),
            },
            null);

        act.Should().Throw<DomainException>().WithMessage("*misma unidad existente*");
    }

    [Fact]
    public void Update_WhilePending_ShouldReplaceItemsAndKeepStatus()
    {
        var proposal = CreateValidProposal();
        var updatedAt = new DateTime(2026, 12, 10, 12, 0, 0, DateTimeKind.Utc);

        proposal.Update(
            new[] { BuildItem(1, "Unidad única") },
            "  Nuevo alcance  ",
            updatedAt);

        proposal.Status.Should().Be(UnitProposalStatus.Pending);
        proposal.Items.Should().ContainSingle();
        proposal.Items.Single().Title.Should().Be("Unidad única");
        proposal.ChangeSummary.Should().Be("Nuevo alcance");
        proposal.UpdatedAt.Should().Be(updatedAt);
    }

    [Fact]
    public void Update_AfterReviewed_ShouldThrow()
    {
        var proposal = CreateValidProposal();
        proposal.Approve(Guid.NewGuid());

        var act = () => proposal.Update(new[] { BuildItem(1, "Otra") }, null);

        act.Should().Throw<DomainException>().WithMessage("*ya fue revisada*");
    }

    [Fact]
    public void Approve_ShouldMarkAsApprovedAndRegisterReviewer()
    {
        var proposal = CreateValidProposal();
        var reviewerId = Guid.NewGuid();

        proposal.Approve(reviewerId);

        proposal.Status.Should().Be(UnitProposalStatus.Approved);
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
        proposal.Status.Should().Be(UnitProposalStatus.Pending);
    }

    [Fact]
    public void Reject_ShouldMarkAsRejectedAndStoreReason()
    {
        var proposal = CreateValidProposal();
        var reviewerId = Guid.NewGuid();

        proposal.Reject(reviewerId, "  No coincide con el programa  ");

        proposal.Status.Should().Be(UnitProposalStatus.Rejected);
        proposal.ReviewedById.Should().Be(reviewerId);
        proposal.ReviewNote.Should().Be("No coincide con el programa");
    }

    [Fact]
    public void Reject_WithTooLongReason_ShouldThrow()
    {
        var proposal = CreateValidProposal();

        var act = () => proposal.Reject(Guid.NewGuid(), new string('x', UnitProposal.MaxReviewNoteLength + 1));

        act.Should().Throw<DomainException>().WithMessage("*500*");
        proposal.Status.Should().Be(UnitProposalStatus.Pending);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Item_WithInvalidNumber_ShouldThrow(int unitNumber)
    {
        var act = () => new UnitProposalItem(Guid.NewGuid(), null, unitNumber, "Unidad");

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Item_WithEmptyTitle_ShouldThrow()
    {
        var act = () => new UnitProposalItem(Guid.NewGuid(), null, 1, "   ");

        act.Should().Throw<DomainException>();
    }
}
