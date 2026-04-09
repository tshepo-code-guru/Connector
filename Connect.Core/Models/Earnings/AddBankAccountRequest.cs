namespace Connect.Core.Models.Earnings;

public class AddBankAccountRequest
{
    public string BankName { get; set; } = string.Empty;
    public string AccountHolder { get; set; } = string.Empty;
    public string AccountNumber { get; set; } = string.Empty;
    public string BranchCode { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
}
