using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using UnlamStudy.Domain.Entities;
using UnlamStudy.Domain.Guides;

namespace UnlamStudy.Infrastructure.Persistence.Configurations;

public class StudyGuideConfiguration : IEntityTypeConfiguration<StudyGuide>
{
    public void Configure(EntityTypeBuilder<StudyGuide> builder)
    {
        builder.ToTable("StudyGuides");

        builder.HasKey(guide => guide.Id);

        builder.Property(guide => guide.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(guide => guide.Description)
            .HasMaxLength(1000);

        builder.Property(guide => guide.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(guide => guide.CreatedAt)
            .IsRequired();

        builder.Property(guide => guide.ReviewNote)
            .HasMaxLength(500);

        var documentConverter = new ValueConverter<GuideDocument, string>(
            document => GuideSerializer.ToJson(document),
            json => GuideJson.ParseDocument(json));

        builder.Property(guide => guide.Document)
            .IsRequired()
            .HasConversion(documentConverter)
            .HasColumnType("jsonb");

        builder.HasIndex(guide => guide.SubjectId);
        builder.HasIndex(guide => guide.Status);

        builder.HasOne<Subject>()
            .WithMany()
            .HasForeignKey(guide => guide.SubjectId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(guide => guide.UploadedById)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
