using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UnlamStudy.Domain.Entities;

namespace UnlamStudy.Infrastructure.Persistence.Configurations;

public class GuideCompletionConfiguration : IEntityTypeConfiguration<GuideCompletion>
{
    public void Configure(EntityTypeBuilder<GuideCompletion> builder)
    {
        builder.ToTable("GuideCompletions");

        builder.HasKey(completion => completion.Id);

        builder.Property(completion => completion.CorrectAnswers).IsRequired();
        builder.Property(completion => completion.TotalQuestions).IsRequired();
        builder.Property(completion => completion.Percentage).IsRequired();
        builder.Property(completion => completion.CreatedAt).IsRequired();

        builder.HasIndex(completion => completion.UserId);
        builder.HasIndex(completion => completion.StudyGuideId);
        builder.HasIndex(completion => new { completion.UserId, completion.CreatedAt });

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(completion => completion.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<StudyGuide>()
            .WithMany()
            .HasForeignKey(completion => completion.StudyGuideId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
