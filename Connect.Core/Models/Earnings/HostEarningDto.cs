namespace Connect.Core.Models.Earnings;

public class HostEarningDto
{
    public int     HostEarningId  { get; set; }
    public int?    SessionId      { get; set; }
    public int     TokensEarned   { get; set; }
    public decimal EarningRulePct { get; set; }
    public bool    IsPaid         { get; set; }
    public DateTime CreatedAt     { get; set; }
    public string  Source         { get; set; } = "Session";   // "Session" or "Tip"
}
