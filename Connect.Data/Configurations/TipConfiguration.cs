using Connect.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Connect.Data.Configurations;

public class TipConfiguration : IEntityTypeConfiguration<Tip>
{
    public void Configure(EntityTypeBuilder<Tip> builder)
    {
        builder.ToTable("Tips");
        builder.HasKey(t => t.TipId);

        builder.Property(t => t.Message).HasMaxLength(200);
        builder.Property(t => t.TippedAt).HasDefaultValueSql("GETUTCDATE()");

        builder.HasIndex(t => t.HostId);
        builder.HasIndex(t => t.TipperId);

        builder.HasOne(t => t.Tipper)
               .WithMany(u => u.TipsGiven)
               .HasForeignKey(t => t.TipperId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.Host)
               .WithMany(u => u.TipsReceived)
               .HasForeignKey(t => t.HostId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.Session)
               .WithMany()
               .HasForeignKey(t => t.SessionId)
               .OnDelete(DeleteBehavior.SetNull);
    }
}
