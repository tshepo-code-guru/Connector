namespace Connect.Core.Entities;

public class Site
{
    public int SiteId { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }

    public ICollection<User> Users { get; set; } = [];
    public ICollection<TokenPackage> TokenPackages { get; set; } = [];
    public ICollection<PlatformEarningRule> EarningRules { get; set; } = [];
    public ICollection<Session> Sessions { get; set; } = [];
}
