using Connect.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Connect.Data.Configurations;

public class HostBankAccountConfiguration : IEntityTypeConfiguration<HostBankAccount>
{
    public void Configure(EntityTypeBuilder<HostBankAccount> builder)
    {
        builder.ToTable("HostBankAccounts");
        builder.HasKey(b => b.HostBankAccountId);

        builder.Property(b => b.BankName).HasMaxLength(100).IsRequired();
        builder.Property(b => b.AccountHolder).HasMaxLength(200).IsRequired();
        builder.Property(b => b.AccountNumber).HasMaxLength(50).IsRequired();
        builder.Property(b => b.BranchCode).HasMaxLength(20).IsRequired();
        builder.Property(b => b.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

        builder.HasIndex(b => b.HostUserId);

        builder.HasOne(b => b.Host)
               .WithMany(u => u.BankAccounts)
               .HasForeignKey(b => b.HostUserId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
