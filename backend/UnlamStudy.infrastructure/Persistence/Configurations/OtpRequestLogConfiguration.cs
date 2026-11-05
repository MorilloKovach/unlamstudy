using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UnlamStudy.Domain.Entities;

namespace UnlamStudy.Infrastructure.Persistence.Configurations;

public class OtpRequestLogConfiguration : IEntityTypeConfiguration<OtpRequestLog>
{
    public void Configure(EntityTypeBuilder<OtpRequestLog> builder)
    {
        builder.ToTable("OtpRequestLogs");

        builder.HasKey(log => log.Id);

        builder.Property(log => log.ChallengeId)
            .IsRequired()
            .HasMaxLength(128);

        builder.Property(log => log.Email)
            .IsRequired()
            .HasMaxLength(AuthChallenge.MaxEmailLength);

        builder.Property(log => log.Purpose)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(log => log.IpAddress)
            .HasMaxLength(AuthChallenge.MaxIpAddressLength);

        builder.Property(log => log.CreatedAt)
            .IsRequired();

        builder.HasIndex(log => new { log.Email, log.CreatedAt });
        builder.HasIndex(log => new { log.IpAddress, log.CreatedAt });
    }
}
