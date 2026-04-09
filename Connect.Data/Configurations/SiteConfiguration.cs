using Connect.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Connect.Data.Configurations;

public class SiteConfiguration : IEntityTypeConfiguration<Site>
{
    public void Configure(EntityTypeBuilder<Site> builder)
    {
        builder.ToTable("Sites");
        builder.HasKey(s => s.SiteId);
        builder.Property(s => s.Name).HasMaxLength(100).IsRequired();
        builder.Property(s => s.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
    }
}
