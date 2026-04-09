using Connect.Core.Enums;

namespace Connect.Core.Entities;

public class TokenPurchase
{
    public int TokenPurchaseId { get; set; }
    public int UserId { get; set; }
    public int TokenPackageId { get; set; }
    public int TokenAmount { get; set; }
    public decimal AmountPaidZAR { get; set; }
    public PaymentProvider PaymentProvider { get; set; }
    public string? PaymentReference { get; set; }
    public PurchaseStatus Status { get; set; } = PurchaseStatus.Pending;
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }

    public User User { get; set; } = null!;
    public TokenPackage Package { get; set; } = null!;
}
