namespace Connect.Core.Models.Auth;

public class AuthResult
{
    public string AccessToken { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public int UserId { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;

    /// <summary>
    /// True when the user has just been created and still needs to complete onboarding
    /// (DOB, age verification, gender). The client should redirect to the onboarding screen.
    /// </summary>
    public bool RequiresOnboarding { get; set; }
}
