using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using UnlamStudy.Domain.Entities;
using UnlamStudy.Domain.Exams;

namespace UnlamStudy.Infrastructure.Persistence.Configurations;

public class ExamConfiguration : IEntityTypeConfiguration<Exam>
{
    public void Configure(EntityTypeBuilder<Exam> builder)
    {
        builder.ToTable("Exams");

        builder.HasKey(exam => exam.Id);

        builder.Property(exam => exam.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(exam => exam.Description)
            .HasMaxLength(1000);

        builder.Property(exam => exam.ExamType)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(exam => exam.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(exam => exam.Model)
            .IsRequired();

        builder.Property(exam => exam.CreatedAt)
            .IsRequired();

        builder.Property(exam => exam.ReviewNote)
            .HasMaxLength(500);

        var documentConverter = new ValueConverter<ExamDocument, string>(
            document => ExamSerializer.ToJson(document),
            json => ExamJson.ParseDocument(json));

        builder.Property(exam => exam.Document)
            .IsRequired()
            .HasConversion(documentConverter)
            .HasColumnType("jsonb");

        builder.HasIndex(exam => exam.SubjectId);
        builder.HasIndex(exam => exam.Status);

        builder.HasOne<Subject>()
            .WithMany()
            .HasForeignKey(exam => exam.SubjectId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(exam => exam.UploadedById)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
