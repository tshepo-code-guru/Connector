namespace Connect.Core.Models.Tokens;

public class TokenPackageDto
{
    public int TokenPackageId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int TokenAmount { get; set; }
    public decimal PriceZAR { get; set; }
}
