using Connect.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Connect.Data.Configurations;

public class UserSocialLinkConfiguration : IEntityTypeConfiguration<UserSocialLink>
{
    public void Configure(EntityTypeBuilder<UserSocialLink> builder)
    {
        builder.ToTable("UserSocialLinks");
        builder.HasKey(l => l.UserSocialLinkId);

        builder.Property(l => l.Platform).HasConversion<byte>();
        builder.Property(l => l.Url).HasMaxLength(500).IsRequired();

        builder.HasIndex(l => new { l.UserId, l.Platform }).IsUnique();

        builder.HasOne(l => l.User)
               .WithMany(u => u.SocialLinks)
               .HasForeignKey(l => l.UserId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
