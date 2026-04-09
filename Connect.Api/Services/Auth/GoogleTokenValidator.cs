using Connect.Core.Models.Auth;
using Google.Apis.Auth;
using Microsoft.Extensions.Options;

namespace Connect.Api.Services.Auth;

public class GoogleTokenValidator(IOptions<AuthOptions> options)
{
    private readonly string _clientId = options.Value.Google.ClientId;

    public async Task<OAuthUserInfo> ValidateAsync(string idToken)
    {
        var settings = new GoogleJsonWebSignature.ValidationSettings
        {
            Audience = [_clientId]
        };

        GoogleJsonWebSignature.Payload payload;
        try
        {
            payload = await GoogleJsonWebSignature.ValidateAsync(idToken, settings);
        }
        catch (InvalidJwtException ex)
        {
            throw new UnauthorizedAccessException("Invalid Google ID token.", ex);
        }

        return new OAuthUserInfo
        {
            Subject     = payload.Subject,
            Email       = payload.Email,
            DisplayName = payload.Name ?? payload.Email
        };
    }
}
