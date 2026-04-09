namespace Connect.Core.Entities;

public class HostBankAccount
{
    public int HostBankAccountId { get; set; }
    public int HostUserId { get; set; }
    public string BankName { get; set; } = string.Empty;
    public string AccountHolder { get; set; } = string.Empty;
    public string AccountNumber { get; set; } = string.Empty;
    public string BranchCode { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
    public bool IsVerified { get; set; }
    public DateTime CreatedAt { get; set; }

    public User Host { get; set; } = null!;
    public ICollection<WithdrawalRequest> WithdrawalRequests { get; set; } = [];
}
