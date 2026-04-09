namespace Connect.Api.Services.Auth;

public class AuthOptions
{
    public const string Section = "Auth";

    public JwtOptions Jwt { get; set; } = new();
    public GoogleOptions Google { get; set; } = new();
    public AppleOptions Apple { get; set; } = new();
    public FacebookOptions Facebook { get; set; } = new();
}

public class JwtOptions
{
    public string Secret { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int ExpiryMinutes { get; set; } = 60;
}

public class GoogleOptions
{
    public string ClientId { get; set; } = string.Empty;
}

public class AppleOptions
{
    public string ClientId { get; set; } = string.Empty;
}

public class FacebookOptions
{
    public string AppId { get; set; } = string.Empty;
    public string AppSecret { get; set; } = string.Empty;
}
