using Connect.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Connect.Data.Configurations;

public class HostEarningConfiguration : IEntityTypeConfiguration<HostEarning>
{
    public void Configure(EntityTypeBuilder<HostEarning> builder)
    {
        builder.ToTable("HostEarnings");
        builder.HasKey(e => e.HostEarningId);

        builder.Property(e => e.EarningRulePctSnapshot).HasColumnType("decimal(5,2)");
        builder.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

        builder.HasIndex(e => e.SessionId).IsUnique();
        builder.HasIndex(e => e.HostUserId);
        builder.HasIndex(e => e.IsPaid);

        builder.HasOne(e => e.Host)
               .WithMany(u => u.Earnings)
               .HasForeignKey(e => e.HostUserId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Session)
               .WithOne(s => s.Earning)
               .HasForeignKey<HostEarning>(e => e.SessionId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.EarningRule)
               .WithMany(r => r.HostEarnings)
               .HasForeignKey(e => e.PlatformEarningRuleId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.PaidViaWithdrawal)
               .WithMany(w => w.PaidEarnings)
               .HasForeignKey(e => e.PaidViaWithdrawalId)
               .OnDelete(DeleteBehavior.SetNull);
    }
}
