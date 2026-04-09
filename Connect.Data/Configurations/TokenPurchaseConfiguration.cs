using Connect.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Connect.Data.Configurations;

public class TokenPurchaseConfiguration : IEntityTypeConfiguration<TokenPurchase>
{
    public void Configure(EntityTypeBuilder<TokenPurchase> builder)
    {
        builder.ToTable("TokenPurchases");
        builder.HasKey(p => p.TokenPurchaseId);

        builder.Property(p => p.AmountPaidZAR).HasColumnType("decimal(10,2)");
        builder.Property(p => p.PaymentProvider).HasConversion<byte>();
        builder.Property(p => p.PaymentReference).HasMaxLength(200);
        builder.Property(p => p.Status).HasConversion<byte>();
        builder.Property(p => p.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

        builder.HasIndex(p => p.UserId);

        builder.HasOne(p => p.User)
               .WithMany(u => u.Purchases)
               .HasForeignKey(p => p.UserId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Package)
               .WithMany(pkg => pkg.Purchases)
               .HasForeignKey(p => p.TokenPackageId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
