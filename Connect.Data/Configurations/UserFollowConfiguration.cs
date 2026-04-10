using Connect.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Connect.Data.Configurations;

public class UserFollowConfiguration : IEntityTypeConfiguration<UserFollow>
{
    public void Configure(EntityTypeBuilder<UserFollow> builder)
    {
        builder.ToTable("UserFollows");
        builder.HasKey(f => f.UserFollowId);

        builder.Property(f => f.FollowedAt).HasDefaultValueSql("GETUTCDATE()");

        // A viewer can only follow a host once
        builder.HasIndex(f => new { f.FollowerId, f.FollowedId }).IsUnique();
        builder.HasIndex(f => f.FollowedId);

        builder.HasOne(f => f.Follower)
               .WithMany(u => u.Following)
               .HasForeignKey(f => f.FollowerId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(f => f.Followed)
               .WithMany(u => u.Followers)
               .HasForeignKey(f => f.FollowedId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
