using Connect.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Connect.Data.Configurations;

public class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
{
    public void Configure(EntityTypeBuilder<UserProfile> builder)
    {
        builder.ToTable("UserProfiles");
        builder.HasKey(p => p.UserProfileId);

        builder.Property(p => p.Bio).HasMaxLength(500);
        builder.Property(p => p.IdDocumentUrl).HasMaxLength(1000);
        builder.Property(p => p.TokenRatePerMinute).HasDefaultValue(10);
        builder.Property(p => p.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");

        builder.HasIndex(p => p.UserId).IsUnique();

        builder.HasOne(p => p.User)
               .WithOne(u => u.Profile)
               .HasForeignKey<UserProfile>(p => p.UserId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(p => p.ApprovedByUser)
               .WithMany()
               .HasForeignKey(p => p.HostApprovedByUserId)
               .OnDelete(DeleteBehavior.SetNull);
    }
}
