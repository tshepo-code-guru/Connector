using Connect.Core.Enums;

namespace Connect.Core.Entities;

public class WithdrawalRequest
{
    public int WithdrawalRequestId { get; set; }
    public int HostUserId { get; set; }
    public int HostBankAccountId { get; set; }
    public decimal AmountZAR { get; set; }
    public WithdrawalStatus Status { get; set; } = WithdrawalStatus.Pending;
    public int? ReviewedByUserId { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public DateTime? PaidAt { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }

    public User Host { get; set; } = null!;
    public HostBankAccount BankAccount { get; set; } = null!;
    public User? ReviewedByUser { get; set; }
    public ICollection<HostEarning> PaidEarnings { get; set; } = [];
}
