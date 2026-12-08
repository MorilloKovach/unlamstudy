using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UnlamStudy.Domain.Entities;

namespace UnlamStudy.Infrastructure.Persistence.Configurations;

public class UserSubjectConfiguration : IEntityTypeConfiguration<UserSubject>
{
    public void Configure(EntityTypeBuilder<UserSubject> builder)
    {
        builder.ToTable("UserSubjects");

        builder.HasKey(userSubject => userSubject.Id);

        builder.Property(userSubject => userSubject.CreatedAt)
            .IsRequired();

        builder.Property(userSubject => userSubject.Grade);
        builder.Property(userSubject => userSubject.ApprovedAt);
        builder.Ignore(userSubject => userSubject.IsApproved);

        builder.HasIndex(userSubject => new { userSubject.UserId, userSubject.SubjectId })
            .IsUnique();

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(userSubject => userSubject.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Subject>()
            .WithMany()
            .HasForeignKey(userSubject => userSubject.SubjectId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
