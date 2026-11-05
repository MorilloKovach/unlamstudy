using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UnlamStudy.Domain.Entities;

namespace UnlamStudy.Infrastructure.Persistence.Configurations;

public class ResourceConfiguration : IEntityTypeConfiguration<Resource>
{
    public void Configure(EntityTypeBuilder<Resource> builder)
    {
        builder.ToTable("Resources");

        builder.HasKey(resource => resource.Id);

        builder.Property(resource => resource.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(resource => resource.Url)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(resource => resource.ResourceType)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(resource => resource.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(resource => resource.CreatedAt)
            .IsRequired();

        builder.Property(resource => resource.ReviewNote)
            .HasMaxLength(500);

        builder.HasIndex(resource => resource.UnitId);
        builder.HasIndex(resource => resource.Status);

        builder.HasOne<Unit>()
            .WithMany()
            .HasForeignKey(resource => resource.UnitId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(resource => resource.UploadedById)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
