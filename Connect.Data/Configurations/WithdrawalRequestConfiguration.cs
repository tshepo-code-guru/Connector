using Connect.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Connect.Data.Configurations;

public class WithdrawalRequestConfiguration : IEntityTypeConfiguration<WithdrawalRequest>
{
    public void Configure(EntityTypeBuilder<WithdrawalRequest> builder)
    {
        builder.ToTable("WithdrawalRequests");
        builder.HasKey(w => w.WithdrawalRequestId);

        builder.Property(w => w.AmountZAR).HasColumnType("decimal(10,2)");
        builder.Property(w => w.Status).HasConversion<byte>();
        builder.Property(w => w.Notes).HasMaxLength(500);
        builder.Property(w => w.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

        builder.ToTable(t => t.HasCheckConstraint("CK_WithdrawalRequests_Amount", "[AmountZAR] > 0"));

        builder.HasIndex(w => w.HostUserId);
        builder.HasIndex(w => w.Status);

        builder.HasOne(w => w.Host)
               .WithMany(u => u.WithdrawalRequests)
               .HasForeignKey(w => w.HostUserId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(w => w.BankAccount)
               .WithMany(b => b.WithdrawalRequests)
               .HasForeignKey(w => w.HostBankAccountId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(w => w.ReviewedByUser)
               .WithMany()
               .HasForeignKey(w => w.ReviewedByUserId)
               .OnDelete(DeleteBehavior.SetNull);
    }
}
