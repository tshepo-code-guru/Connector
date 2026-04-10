using Connect.Core.Enums;

namespace Connect.Core.Entities;

public class User
{
    public int UserId { get; set; }
    public int SiteId { get; set; }
    public OAuthProvider OAuthProvider { get; set; }
    public string OAuthSubject { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public Gender? Gender { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public bool AgeVerifiedSelf { get; set; }
    public string CountryCode { get; set; } = "ZA";
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }
    public DateTime? LastSeenAt { get; set; }   // updated by heartbeat — drives online/offline dot
    public bool IsAnonymous { get; set; }       // viewer preference: appear as "Anonymous" to hosts

    public Site Site { get; set; } = null!;
    public UserProfile? Profile { get; set; }
    public ICollection<UserPhoto> Photos { get; set; } = [];
    public ICollection<UserSocialLink> SocialLinks { get; set; } = [];
    public TokenWallet? Wallet { get; set; }
    public ICollection<TokenPurchase> Purchases { get; set; } = [];
    public ICollection<TokenTransaction> Transactions { get; set; } = [];
    public ICollection<Session> ViewerSessions { get; set; } = [];
    public ICollection<Session> HostSessions { get; set; } = [];
    public ICollection<HostEarning> Earnings { get; set; } = [];
    public ICollection<HostBankAccount> BankAccounts { get; set; } = [];
    public ICollection<WithdrawalRequest> WithdrawalRequests { get; set; } = [];
    public ICollection<UserFollow> Following { get; set; } = [];   // hosts this user follows
    public ICollection<UserFollow> Followers { get; set; } = [];   // viewers following this user
    public ICollection<Tip> TipsGiven    { get; set; } = [];
    public ICollection<Tip> TipsReceived { get; set; } = [];
}
