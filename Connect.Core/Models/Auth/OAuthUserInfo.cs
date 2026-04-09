namespace Connect.Core.Models.Auth;

/// <summary>Internal model — normalized user info from any OAuth provider.</summary>
public class OAuthUserInfo
{
    public string Subject { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
}
