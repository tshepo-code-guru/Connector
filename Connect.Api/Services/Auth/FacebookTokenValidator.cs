using System.Text.Json;
using Connect.Core.Models.Auth;
using Microsoft.Extensions.Options;

namespace Connect.Api.Services.Auth;

public class FacebookTokenValidator(IOptions<AuthOptions> options, IHttpClientFactory httpClientFactory)
{
    private readonly string _appId     = options.Value.Facebook.AppId;
    private readonly string _appSecret = options.Value.Facebook.AppSecret;

    public async Task<OAuthUserInfo> ValidateAsync(string accessToken)
    {
        var client = httpClientFactory.CreateClient();

        // First verify the token is genuine and belongs to our app
        var appToken  = $"{_appId}|{_appSecret}";
        var debugUrl  = $"https://graph.facebook.com/debug_token?input_token={accessToken}&access_token={appToken}";
        var debugJson = await client.GetStringAsync(debugUrl);
        var debug     = JsonSerializer.Deserialize<FacebookDebugResponse>(debugJson);

        if (debug?.Data is null || !debug.Data.IsValid || debug.Data.AppId != _appId)
            throw new UnauthorizedAccessException("Invalid Facebook access token.");

        // Then fetch profile
        var profileUrl  = $"https://graph.facebook.com/me?fields=id,name,email&access_token={accessToken}";
        var profileJson = await client.GetStringAsync(profileUrl);
        var profile     = JsonSerializer.Deserialize<FacebookProfileResponse>(profileJson)
            ?? throw new UnauthorizedAccessException("Failed to fetch Facebook profile.");

        return new OAuthUserInfo
        {
            Subject     = profile.Id,
            Email       = profile.Email ?? string.Empty,
            DisplayName = profile.Name ?? profile.Email ?? profile.Id
        };
    }

    private record FacebookDebugResponse(FacebookDebugData? Data);
    private record FacebookDebugData(
        [property: System.Text.Json.Serialization.JsonPropertyName("is_valid")] bool IsValid,
        [property: System.Text.Json.Serialization.JsonPropertyName("app_id")]   string AppId);
    private record FacebookProfileResponse(string Id, string? Name, string? Email);
}
