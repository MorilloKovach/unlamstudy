using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UnlamStudy.Domain.Entities;

namespace UnlamStudy.Infrastructure.Persistence.Configurations;

public class NoteEditProposalConfiguration : IEntityTypeConfiguration<NoteEditProposal>
{
    public void Configure(EntityTypeBuilder<NoteEditProposal> builder)
    {
        builder.ToTable("NoteEditProposals");

        builder.HasKey(proposal => proposal.Id);

        builder.Property(proposal => proposal.ProposedTitle)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(proposal => proposal.ProposedContent)
            .IsRequired()
            .HasMaxLength(30_000);

        builder.Property(proposal => proposal.ChangeSummary)
            .HasMaxLength(300);

        builder.Property(proposal => proposal.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(proposal => proposal.BaseVersion)
            .IsRequired();

        builder.Property(proposal => proposal.CreatedAt)
            .IsRequired();

        builder.Property(proposal => proposal.ReviewNote)
            .HasMaxLength(500);

        builder.HasIndex(proposal => proposal.Status);
        builder.HasIndex(proposal => proposal.ResourceId);
        builder.HasIndex(proposal => proposal.AuthorId);

        // Una sola propuesta pendiente por usuario y apunte, garantizado también en la base.
        builder.HasIndex(proposal => new { proposal.ResourceId, proposal.AuthorId })
            .IsUnique()
            .HasFilter("\"Status\" = 'Pending'")
            .HasDatabaseName("IX_NoteEditProposals_ResourceId_AuthorId_Pending");

        builder.HasOne<Resource>()
            .WithMany()
            .HasForeignKey(proposal => proposal.ResourceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(proposal => proposal.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(proposal => proposal.ReviewedById)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
