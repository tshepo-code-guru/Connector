using Connect.Core.Enums;
using Connect.Core.Interfaces;
using Connect.Core.Models.Auth;
using Microsoft.AspNetCore.Mvc;

namespace Connect.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IAuthService authService) : ControllerBase
{
    private const int DefaultSiteId = 1;

    /// <summary>Authenticate with a Google ID token obtained client-side.</summary>
    [HttpPost("google")]
    public Task<IActionResult> Google([FromBody] OAuthRequest request, CancellationToken ct)
        => AuthenticateAsync(OAuthProvider.Google, request.Token, ct);

    /// <summary>Authenticate with an Apple ID token obtained client-side.</summary>
    [HttpPost("apple")]
    public Task<IActionResult> Apple([FromBody] OAuthRequest request, CancellationToken ct)
        => AuthenticateAsync(OAuthProvider.Apple, request.Token, ct);

    /// <summary>Authenticate with a Facebook access token obtained client-side.</summary>
    [HttpPost("facebook")]
    public Task<IActionResult> Facebook([FromBody] OAuthRequest request, CancellationToken ct)
        => AuthenticateAsync(OAuthProvider.Facebook, request.Token, ct);

    private async Task<IActionResult> AuthenticateAsync(OAuthProvider provider, string token, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(token))
            return BadRequest(new { error = "Token is required." });

        try
        {
            var result = await authService.AuthenticateAsync(provider, token, DefaultSiteId, ct);
            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { error = ex.Message });
        }
    }
}
