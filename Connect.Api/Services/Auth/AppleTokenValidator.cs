using System.IdentityModel.Tokens.Jwt;
using System.Text.Json;
using Connect.Core.Models.Auth;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Connect.Api.Services.Auth;

public class AppleTokenValidator(IOptions<AuthOptions> options, IHttpClientFactory httpClientFactory)
{
    private const string AppleKeysUrl = "https://appleid.apple.com/auth/keys";
    private readonly string _clientId = options.Value.Apple.ClientId;

    public async Task<OAuthUserInfo> ValidateAsync(string idToken)
    {
        var keys = await FetchApplePublicKeysAsync();

        var handler   = new JwtSecurityTokenHandler();
        var validationParams = new TokenValidationParameters
        {
            ValidIssuer      = "https://appleid.apple.com",
            ValidAudience    = _clientId,
            IssuerSigningKeys = keys,
            ValidateLifetime  = true
        };

        JwtSecurityToken jwt;
        try
        {
            handler.ValidateToken(idToken, validationParams, out var validated);
            jwt = (JwtSecurityToken)validated;
        }
        catch (SecurityTokenException ex)
        {
            throw new UnauthorizedAccessException("Invalid Apple ID token.", ex);
        }

        var subject = jwt.Subject
            ?? throw new UnauthorizedAccessException("Apple token missing subject.");
        var email = jwt.Claims.FirstOrDefault(c => c.Type == "email")?.Value ?? string.Empty;

        return new OAuthUserInfo
        {
            Subject     = subject,
            Email       = email,
            DisplayName = email
        };
    }

    private async Task<IEnumerable<JsonWebKey>> FetchApplePublicKeysAsync()
    {
        var client   = httpClientFactory.CreateClient();
        var response = await client.GetStringAsync(AppleKeysUrl);
        var jwks     = JsonSerializer.Deserialize<JsonWebKeySet>(response)
            ?? throw new InvalidOperationException("Failed to deserialize Apple JWKS.");
        return jwks.Keys;
    }
}
