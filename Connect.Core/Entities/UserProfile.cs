namespace Connect.Core.Entities;

public class UserProfile
{
    public int UserProfileId { get; set; }
    public int UserId { get; set; }
    public string? Bio { get; set; }
    public bool IsHostApproved { get; set; }
    public DateTime? HostApprovedAt { get; set; }
    public int? HostApprovedByUserId { get; set; }
    public string? IdDocumentUrl { get; set; }
    public DateTime? IdVerifiedAt { get; set; }
    public int TokenRatePerMinute { get; set; } = 10;
    public DateTime UpdatedAt { get; set; }

    public User User { get; set; } = null!;
    public User? ApprovedByUser { get; set; }
}
