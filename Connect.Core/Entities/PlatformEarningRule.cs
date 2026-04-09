namespace Connect.Core.Entities;

public class PlatformEarningRule
{
    public int PlatformEarningRuleId { get; set; }
    public int SiteId { get; set; }
    public string? CountryCode { get; set; }
    public decimal HostEarningPct { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime EffectiveFrom { get; set; }
    public DateTime CreatedAt { get; set; }
    public int CreatedByUserId { get; set; }

    public Site Site { get; set; } = null!;
    public User CreatedByUser { get; set; } = null!;
    public ICollection<HostEarning> HostEarnings { get; set; } = [];
}
