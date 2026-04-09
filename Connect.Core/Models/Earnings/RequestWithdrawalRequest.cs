namespace Connect.Core.Models.Earnings;

public class RequestWithdrawalRequest
{
    public int HostBankAccountId { get; set; }
    public decimal AmountZAR { get; set; }
}
