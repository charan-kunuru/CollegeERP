using CollegeERP.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CollegeERP.Infrastructure.Configurations;

public class UserOtpConfiguration : IEntityTypeConfiguration<UserOtp>
{
    public void Configure(EntityTypeBuilder<UserOtp> builder)
    {
        builder.ToTable("UserOtps");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.UserId)
               .IsRequired()
               .HasMaxLength(450);

        builder.Property(x => x.Otp)
               .IsRequired()
               .HasMaxLength(6);

        builder.Property(x => x.Purpose)
               .HasConversion<int>()
               .IsRequired();

        builder.Property(x => x.ExpiresAt)
               .IsRequired();

        builder.Property(x => x.IsUsed)
               .HasDefaultValue(false);

        builder.HasIndex(x => new
        {
            x.UserId,
            x.Purpose
        });

        builder.HasIndex(x => x.ExpiresAt);
    }
}