using Connect.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Connect.Data.Configurations;

public class TokenWalletConfiguration : IEntityTypeConfiguration<TokenWallet>
{
    public void Configure(EntityTypeBuilder<TokenWallet> builder)
    {
        builder.ToTable("TokenWallets");
        builder.HasKey(w => w.TokenWalletId);

        builder.Property(w => w.Balance).HasDefaultValue(0);
        builder.Property(w => w.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");

        builder.ToTable(t => t.HasCheckConstraint("CK_TokenWallets_Balance", "[Balance] >= 0"));

        builder.HasIndex(w => w.UserId).IsUnique();

        builder.HasOne(w => w.User)
               .WithOne(u => u.Wallet)
               .HasForeignKey<TokenWallet>(w => w.UserId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
