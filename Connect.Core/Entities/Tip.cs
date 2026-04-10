namespace Connect.Core.Entities;

public class Tip
{
    public int  TipId            { get; set; }
    public int  TipperId         { get; set; }
    public int  HostId           { get; set; }
    public int? SessionId        { get; set; }
    public int  TokensAmount     { get; set; }   // tokens deducted from viewer
    public int  HostTokensEarned { get; set; }   // tokens credited to host (after platform cut)
    public string? Message       { get; set; }
    public bool IsPaid           { get; set; }
    public DateTime TippedAt     { get; set; }

    public User     Tipper  { get; set; } = null!;
    public User     Host    { get; set; } = null!;
    public Session? Session { get; set; }
}
