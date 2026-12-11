using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UnlamStudy.Domain.Entities;

namespace UnlamStudy.Infrastructure.Persistence.Configurations;

public class UnitProposalConfiguration : IEntityTypeConfiguration<UnitProposal>
{
    public void Configure(EntityTypeBuilder<UnitProposal> builder)
    {
        builder.ToTable("UnitProposals");

        builder.HasKey(proposal => proposal.Id);

        builder.Property(proposal => proposal.ChangeSummary)
            .HasMaxLength(UnitProposal.MaxChangeSummaryLength);

        builder.Property(proposal => proposal.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(proposal => proposal.CreatedAt)
            .IsRequired();

        builder.Property(proposal => proposal.ReviewNote)
            .HasMaxLength(UnitProposal.MaxReviewNoteLength);

        builder.HasIndex(proposal => proposal.Status);
        builder.HasIndex(proposal => proposal.SubjectId);
        builder.HasIndex(proposal => proposal.AuthorId);

        // Una sola propuesta pendiente por usuario y materia, garantizado también en la base.
        builder.HasIndex(proposal => new { proposal.SubjectId, proposal.AuthorId })
            .IsUnique()
            .HasFilter("\"Status\" = 'Pending'")
            .HasDatabaseName("IX_UnitProposals_SubjectId_AuthorId_Pending");

        builder.HasOne<Subject>()
            .WithMany()
            .HasForeignKey(proposal => proposal.SubjectId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(proposal => proposal.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(proposal => proposal.ReviewedById)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(proposal => proposal.Items)
            .WithOne(item => item.Proposal)
            .HasForeignKey(item => item.UnitProposalId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(proposal => proposal.Items)
            .HasField("_items")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
