using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UnlamStudy.Domain.Entities;

namespace UnlamStudy.Infrastructure.Persistence.Configurations;

public class ExamAttemptConfiguration : IEntityTypeConfiguration<ExamAttempt>
{
    public void Configure(EntityTypeBuilder<ExamAttempt> builder)
    {
        builder.ToTable("ExamAttempts");

        builder.HasKey(attempt => attempt.Id);

        builder.Property(attempt => attempt.Score).IsRequired();
        builder.Property(attempt => attempt.Total).IsRequired();
        builder.Property(attempt => attempt.Percentage).IsRequired();
        builder.Property(attempt => attempt.Grade).IsRequired();
        builder.Property(attempt => attempt.CreatedAt).IsRequired();

        builder.HasIndex(attempt => attempt.UserId);
        builder.HasIndex(attempt => attempt.ExamId);
        builder.HasIndex(attempt => new { attempt.UserId, attempt.CreatedAt });

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(attempt => attempt.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Exam>()
            .WithMany()
            .HasForeignKey(attempt => attempt.ExamId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
