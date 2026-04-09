using Connect.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Connect.Data.Configurations;

public class SessionRecordingConfiguration : IEntityTypeConfiguration<SessionRecording>
{
    public void Configure(EntityTypeBuilder<SessionRecording> builder)
    {
        builder.ToTable("SessionRecordings");
        builder.HasKey(r => r.SessionRecordingId);

        builder.Property(r => r.VideoRoomId).HasMaxLength(200).IsRequired();
        builder.Property(r => r.RecordingId).HasMaxLength(200);
        builder.Property(r => r.RecordingUrl).HasMaxLength(1000);
        builder.Property(r => r.Status).HasConversion<byte>();
        builder.Property(r => r.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

        builder.HasIndex(r => r.SessionId);
        builder.HasIndex(r => r.ExpiresAt);

        builder.HasOne(r => r.Session)
               .WithMany()
               .HasForeignKey(r => r.SessionId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
