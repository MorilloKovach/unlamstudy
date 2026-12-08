using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UnlamStudy.Domain.Entities;

namespace UnlamStudy.Infrastructure.Persistence.Configurations;

public class SubjectConfiguration : IEntityTypeConfiguration<Subject>
{
    public void Configure(EntityTypeBuilder<Subject> builder)
    {
        builder.ToTable("Subjects");

        builder.HasKey(subject => subject.Id);

        builder.Property(subject => subject.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(subject => subject.Code)
            .IsRequired()
            .HasMaxLength(20);

        builder.HasIndex(subject => subject.Code)
            .IsUnique();

        builder.Property(subject => subject.Year)
            .IsRequired();

        // La colección se expone como solo-lectura; EF usa el campo de respaldo.
        builder.Navigation(subject => subject.Units)
            .HasField("_units")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
