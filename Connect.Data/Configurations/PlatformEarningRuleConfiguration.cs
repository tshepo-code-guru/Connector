using Connect.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Connect.Data.Configurations;

public class PlatformEarningRuleConfiguration : IEntityTypeConfiguration<PlatformEarningRule>
{
    public void Configure(EntityTypeBuilder<PlatformEarningRule> builder)
    {
        builder.ToTable("PlatformEarningRules");
        builder.HasKey(r => r.PlatformEarningRuleId);

        builder.Property(r => r.CountryCode).HasMaxLength(2).IsFixedLength();
        builder.Property(r => r.HostEarningPct).HasColumnType("decimal(5,2)");
        builder.Property(r => r.EffectiveFrom).HasDefaultValueSql("GETUTCDATE()");
        builder.Property(r => r.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

        builder.ToTable(t => t.HasCheckConstraint("CK_PlatformEarningRules_Pct", "[HostEarningPct] BETWEEN 0 AND 100"));

        builder.HasIndex(r => new { r.SiteId, r.CountryCode });

        builder.HasOne(r => r.Site)
               .WithMany(s => s.EarningRules)
               .HasForeignKey(r => r.SiteId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.CreatedByUser)
               .WithMany()
               .HasForeignKey(r => r.CreatedByUserId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
