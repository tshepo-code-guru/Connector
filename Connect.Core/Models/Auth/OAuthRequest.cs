namespace Connect.Core.Models.Auth;

public class OAuthRequest
{
    /// <summary>
    /// ID token (Google, Apple) or access token (Facebook) from the client-side OAuth flow.
    /// </summary>
    public string Token { get; set; } = string.Empty;
}
