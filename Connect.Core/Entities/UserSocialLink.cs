using Connect.Core.Enums;

namespace Connect.Core.Entities;

public class UserSocialLink
{
    public int UserSocialLinkId { get; set; }
    public int UserId { get; set; }
    public SocialPlatform Platform { get; set; }
    public string Url { get; set; } = string.Empty;

    public User User { get; set; } = null!;
}
