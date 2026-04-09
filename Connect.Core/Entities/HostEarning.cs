namespace Connect.Core.Entities;

public class HostEarning
{
    public int HostEarningId { get; set; }
    public int HostUserId { get; set; }
    public int SessionId { get; set; }
    public int PlatformEarningRuleId { get; set; }
    public int TokensEarned { get; set; }
    public decimal EarningRulePctSnapshot { get; set; }
    public bool IsPaid { get; set; }
    public int? PaidViaWithdrawalId { get; set; }
    public DateTime CreatedAt { get; set; }

    public User Host { get; set; } = null!;
    public Session Session { get; set; } = null!;
    public PlatformEarningRule EarningRule { get; set; } = null!;
    public WithdrawalRequest? PaidViaWithdrawal { get; set; }
}
