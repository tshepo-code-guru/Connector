using Connect.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Connect.Data.Configurations;

public class SessionConfiguration : IEntityTypeConfiguration<Session>
{
    public void Configure(EntityTypeBuilder<Session> builder)
    {
        builder.ToTable("Sessions");
        builder.HasKey(s => s.SessionId);

        builder.Property(s => s.VideoRoomId).HasMaxLength(200).IsRequired();
        builder.Property(s => s.Status).HasConversion<byte>();
        builder.Property(s => s.EndReason).HasConversion<byte?>();
        builder.Property(s => s.StartedAt).HasDefaultValueSql("GETUTCDATE()");

        builder.ToTable(t => t.HasCheckConstraint("CK_Sessions_DifferentUsers", "[ViewerUserId] <> [HostUserId]"));

        builder.HasIndex(s => s.ViewerUserId);
        builder.HasIndex(s => s.HostUserId);
        builder.HasIndex(s => s.Status);
        builder.HasIndex(s => s.StartedAt);

        builder.HasOne(s => s.Site)
               .WithMany(si => si.Sessions)
               .HasForeignKey(s => s.SiteId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.Viewer)
               .WithMany(u => u.ViewerSessions)
               .HasForeignKey(s => s.ViewerUserId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.Host)
               .WithMany(u => u.HostSessions)
               .HasForeignKey(s => s.HostUserId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
