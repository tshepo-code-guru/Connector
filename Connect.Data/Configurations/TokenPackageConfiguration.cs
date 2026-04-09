using Connect.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Connect.Data.Configurations;

public class TokenPackageConfiguration : IEntityTypeConfiguration<TokenPackage>
{
    public void Configure(EntityTypeBuilder<TokenPackage> builder)
    {
        builder.ToTable("TokenPackages");
        builder.HasKey(p => p.TokenPackageId);

        builder.Property(p => p.Name).HasMaxLength(100).IsRequired();
        builder.Property(p => p.PriceZAR).HasColumnType("decimal(10,2)");

        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_TokenPackages_TokenAmount", "[TokenAmount] > 0");
            t.HasCheckConstraint("CK_TokenPackages_PriceZAR", "[PriceZAR] > 0");
        });

        builder.HasOne(p => p.Site)
               .WithMany(s => s.TokenPackages)
               .HasForeignKey(p => p.SiteId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
