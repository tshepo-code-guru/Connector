using Connect.Core.Enums;

namespace Connect.Core.Entities;

public class TokenTransaction
{
    public int TokenTransactionId { get; set; }
    public int UserId { get; set; }
    public TokenTransactionType Type { get; set; }
    public int Amount { get; set; }
    public int BalanceAfter { get; set; }
    public int? RelatedEntityId { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }

    public User User { get; set; } = null!;
}
