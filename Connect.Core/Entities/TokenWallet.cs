namespace Connect.Core.Entities;

public class TokenWallet
{
    public int TokenWalletId { get; set; }
    public int UserId { get; set; }
    public int Balance { get; set; }
    public DateTime UpdatedAt { get; set; }

    public User User { get; set; } = null!;
}
