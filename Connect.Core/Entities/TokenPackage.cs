namespace Connect.Core.Entities;

public class TokenPackage
{
    public int TokenPackageId { get; set; }
    public int SiteId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int TokenAmount { get; set; }
    public decimal PriceZAR { get; set; }
    public bool IsActive { get; set; } = true;

    public Site Site { get; set; } = null!;
    public ICollection<TokenPurchase> Purchases { get; set; } = [];
}
