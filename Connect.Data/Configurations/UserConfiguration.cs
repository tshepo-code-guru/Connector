using Connect.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Connect.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.HasKey(u => u.UserId);

        builder.Property(u => u.OAuthProvider).HasConversion<byte>();
        builder.Property(u => u.OAuthSubject).HasMaxLength(256).IsRequired();
        builder.Property(u => u.Email).HasMaxLength(256).IsRequired();
        builder.Property(u => u.DisplayName).HasMaxLength(100).IsRequired();
        builder.Property(u => u.Role).HasConversion<byte>();
        builder.Property(u => u.Gender).HasConversion<byte?>();
        builder.Property(u => u.CountryCode).HasMaxLength(2).IsFixedLength().HasDefaultValue("ZA");
        builder.Property(u => u.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

        builder.HasIndex(u => new { u.OAuthProvider, u.OAuthSubject }).IsUnique();
        builder.HasIndex(u => u.Email);
        builder.HasIndex(u => u.Role);

        builder.HasOne(u => u.Site)
               .WithMany(s => s.Users)
               .HasForeignKey(u => u.SiteId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
