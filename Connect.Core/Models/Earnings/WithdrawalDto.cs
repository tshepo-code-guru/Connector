using Connect.Core.Enums;

namespace Connect.Core.Models.Earnings;

public class WithdrawalDto
{
    public int WithdrawalRequestId { get; set; }
    public decimal AmountZAR { get; set; }
    public WithdrawalStatus Status { get; set; }
    public string BankName { get; set; } = string.Empty;
    public string AccountHolder { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? PaidAt { get; set; }
}
