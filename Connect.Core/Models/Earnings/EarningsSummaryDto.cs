namespace Connect.Core.Models.Earnings;

public class EarningsSummaryDto
{
    public int TotalTokensEarned { get; set; }
    public int UnpaidTokens { get; set; }
    public int PaidTokens { get; set; }
    public IEnumerable<HostEarningDto> RecentEarnings { get; set; } = [];
}
