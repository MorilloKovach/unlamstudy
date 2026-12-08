using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UnlamStudy.Domain.Entities;

namespace UnlamStudy.Infrastructure.Persistence.Configurations;

public class UnitConfiguration : IEntityTypeConfiguration<Unit>
{
    public void Configure(EntityTypeBuilder<Unit> builder)
    {
        builder.ToTable("Units");

        builder.HasKey(unit => unit.Id);

        builder.Property(unit => unit.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(unit => unit.UnitNumber)
            .IsRequired();

        builder.HasIndex(unit => new { unit.SubjectId, unit.UnitNumber })
            .IsUnique();

        builder.HasOne(unit => unit.Subject)
            .WithMany(subject => subject.Units)
            .HasForeignKey(unit => unit.SubjectId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
