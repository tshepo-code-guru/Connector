using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Connect.Api.Services.Auth;
using Connect.Core.Enums;
using Connect.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Connect.Api.Controllers;

/// <summary>
/// DEV ONLY — bypasses OAuth and payment for local testing.
/// All endpoints return 404 when ASPNETCORE_ENVIRONMENT != Development.
/// </summary>
[ApiController]
[Route("api/dev")]
public class DevController(
    ConnectDbContext db,
    IOptions<AuthOptions> authOptions,
    IWebHostEnvironment env) : ControllerBase
{
    private IActionResult DevOnly()
        => env.IsDevelopment() ? null! : NotFound();

    // ── GET /api/dev/check ────────────────────────────────────────────────────
    /// <summary>
    /// Shows exactly what Authorization header the API received,
    /// and whether the JWT validates with the current config.
    /// </summary>
    [HttpGet("check")]
    [AllowAnonymous]
    public IActionResult Check()
    {
        if (DevOnly() is { } guard) return guard;

        var authHeader = Request.Headers.Authorization.ToString();
        var hasHeader  = !string.IsNullOrEmpty(authHeader);
        var isBearer   = authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase);
        var rawToken   = isBearer ? authHeader["Bearer ".Length..].Trim() : null;

        string? validationError = null;
        Dictionary<string, string>? claims = null;

        if (rawToken is not null)
        {
            try
            {
                var jwt    = authOptions.Value.Jwt;
                var key    = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Secret));
                var handler = new JwtSecurityTokenHandler();
                var result = handler.ValidateToken(rawToken, new TokenValidationParameters
                {
                    ValidateIssuer           = true,
                    ValidateAudience         = true,
                    ValidateLifetime         = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer              = jwt.Issuer,
                    ValidAudience            = jwt.Audience,
                    IssuerSigningKey         = key,
                    ClockSkew                = TimeSpan.Zero
                }, out _);
                claims = result.Claims.ToDictionary(c => c.Type, c => c.Value);
            }
            catch (Exception ex)
            {
                validationError = ex.Message;
            }
        }

        return Ok(new
        {
            hasHeader,
            isBearer,
            tokenPreview  = rawToken is null ? null : rawToken[..Math.Min(rawToken.Length, 40)] + "...",
            tokenLength   = rawToken?.Length,
            validationOk  = validationError is null && claims is not null,
            validationError,
            claims,
            configIssuer   = authOptions.Value.Jwt.Issuer,
            configAudience = authOptions.Value.Jwt.Audience,
            configSecretLen = authOptions.Value.Jwt.Secret.Length
        });
    }

    // ── GET /api/dev/users ─────────────────────────────────────────────────────
    /// <summary>Returns all seed users so the login page can list them.</summary>
    [HttpGet("users")]
    public async Task<IActionResult> GetUsers(CancellationToken ct)
    {
        if (DevOnly() is { } guard) return guard;

        var users = await db.Users
            .Where(u => u.OAuthSubject.StartsWith("seed-"))
            .OrderBy(u => u.Role)
            .ThenBy(u => u.UserId)
            .Select(u => new
            {
                u.UserId,
                u.DisplayName,
                u.Email,
                Role        = u.Role.ToString(),
                u.CountryCode,
                u.AgeVerifiedSelf
            })
            .ToListAsync(ct);

        return Ok(users);
    }

    // ── POST /api/dev/login/{userId} ──────────────────────────────────────────
    /// <summary>Generates a real JWT for any existing user — no OAuth required.</summary>
    [HttpPost("login/{userId:int}")]
    public async Task<IActionResult> DevLogin(int userId, CancellationToken ct)
    {
        if (DevOnly() is { } guard) return guard;

        var user = await db.Users.FindAsync([userId], ct);
        if (user is null)
            return NotFound(new { error = $"User {userId} not found." });

        user.LastLoginAt = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);

        var requiresOnboarding = !user.AgeVerifiedSelf || user.Gender is null;
        var (token, expiresAt) = GenerateJwt(user, requiresOnboarding);

        return Ok(new
        {
            accessToken        = token,
            expiresAt,
            userId             = user.UserId,
            displayName        = user.DisplayName,
            role               = user.Role.ToString(),
            requiresOnboarding
        });
    }

    // ── POST /api/dev/tokens/{userId}?amount=500 ───────────────────────────────
    /// <summary>Credits tokens directly to a wallet — bypasses PayFast.</summary>
    [HttpPost("tokens/{userId:int}")]
    public async Task<IActionResult> AddTokens(int userId, [FromQuery] int amount = 500, CancellationToken ct = default)
    {
        if (DevOnly() is { } guard) return guard;

        if (amount <= 0 || amount > 100_000)
            return BadRequest(new { error = "Amount must be between 1 and 100,000." });

        var wallet = await db.TokenWallets.FirstOrDefaultAsync(w => w.UserId == userId, ct);
        if (wallet is null)
            return NotFound(new { error = $"Wallet for user {userId} not found." });

        wallet.Balance   += amount;
        wallet.UpdatedAt  = DateTime.UtcNow;

        // Record the transaction
        db.TokenTransactions.Add(new Connect.Core.Entities.TokenTransaction
        {
            UserId       = userId,
            Type         = TokenTransactionType.AdminAdjust,
            Amount       = amount,
            BalanceAfter = wallet.Balance,
            Notes        = $"[DEV] Manual credit of {amount} tokens",
            CreatedAt    = DateTime.UtcNow
        });

        await db.SaveChangesAsync(ct);

        return Ok(new { userId, newBalance = wallet.Balance, credited = amount });
    }

    // ── JWT generation (mirrors AuthService logic) ────────────────────────────

    private (string token, DateTime expiresAt) GenerateJwt(Connect.Core.Entities.User user, bool requiresOnboarding)
    {
        var jwt       = authOptions.Value.Jwt;
        var key       = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Secret));
        var creds     = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiresAt = DateTime.UtcNow.AddMinutes(jwt.ExpiryMinutes);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub,    user.UserId.ToString()),
            new Claim(JwtRegisteredClaimNames.Email,  user.Email),
            new Claim(JwtRegisteredClaimNames.Jti,    Guid.NewGuid().ToString()),
            new Claim("siteId",             user.SiteId.ToString()),
            new Claim("role",               user.Role.ToString()),
            new Claim("requiresOnboarding", requiresOnboarding.ToString().ToLower())
        };

        var jwtToken = new JwtSecurityToken(
            issuer:             jwt.Issuer,
            audience:           jwt.Audience,
            claims:             claims,
            expires:            expiresAt,
            signingCredentials: creds
        );

        return (new JwtSecurityTokenHandler().WriteToken(jwtToken), expiresAt);
    }
}
