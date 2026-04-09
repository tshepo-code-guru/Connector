using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Connect.Core.Entities;
using Connect.Core.Enums;
using Connect.Core.Interfaces;
using Connect.Core.Models.Auth;
using Connect.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Connect.Api.Services.Auth;

public class AuthService(
    ConnectDbContext db,
    GoogleTokenValidator googleValidator,
    AppleTokenValidator appleValidator,
    FacebookTokenValidator facebookValidator,
    IOptions<AuthOptions> options) : IAuthService
{
    private readonly JwtOptions _jwt = options.Value.Jwt;

    public async Task<AuthResult> AuthenticateAsync(OAuthProvider provider, string token, int siteId, CancellationToken ct = default)
    {
        var userInfo = provider switch
        {
            OAuthProvider.Google   => await googleValidator.ValidateAsync(token),
            OAuthProvider.Apple    => await appleValidator.ValidateAsync(token),
            OAuthProvider.Facebook => await facebookValidator.ValidateAsync(token),
            _                      => throw new ArgumentOutOfRangeException(nameof(provider))
        };

        var (user, isNew) = await FindOrCreateUserAsync(userInfo, provider, siteId, ct);

        user.LastLoginAt = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);

        var requiresOnboarding = isNew || !user.AgeVerifiedSelf || user.Gender is null;
        var (accessToken, expiresAt) = GenerateJwt(user, requiresOnboarding);

        return new AuthResult
        {
            AccessToken       = accessToken,
            ExpiresAt         = expiresAt,
            UserId            = user.UserId,
            DisplayName       = user.DisplayName,
            Role              = user.Role.ToString(),
            RequiresOnboarding = requiresOnboarding
        };
    }

    private async Task<(User user, bool isNew)> FindOrCreateUserAsync(
        OAuthUserInfo info, OAuthProvider provider, int siteId, CancellationToken ct)
    {
        var existing = await db.Users
            .FirstOrDefaultAsync(u => u.OAuthProvider == provider && u.OAuthSubject == info.Subject, ct);

        if (existing is not null)
            return (existing, false);

        var user = new User
        {
            SiteId        = siteId,
            OAuthProvider = provider,
            OAuthSubject  = info.Subject,
            Email         = info.Email,
            DisplayName   = info.DisplayName,
            Role          = UserRole.Viewer,
            DateOfBirth   = DateOnly.MinValue, // placeholder — collected during onboarding
            CreatedAt     = DateTime.UtcNow
        };

        db.Users.Add(user);
        await db.SaveChangesAsync(ct); // need UserId before creating wallet + profile

        db.TokenWallets.Add(new TokenWallet
        {
            UserId    = user.UserId,
            Balance   = 0,
            UpdatedAt = DateTime.UtcNow
        });

        db.UserProfiles.Add(new UserProfile
        {
            UserId    = user.UserId,
            UpdatedAt = DateTime.UtcNow
        });

        await db.SaveChangesAsync(ct);

        return (user, true);
    }

    private (string token, DateTime expiresAt) GenerateJwt(User user, bool requiresOnboarding)
    {
        var key       = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Secret));
        var creds     = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiresAt = DateTime.UtcNow.AddMinutes(_jwt.ExpiryMinutes);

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
            issuer:             _jwt.Issuer,
            audience:           _jwt.Audience,
            claims:             claims,
            expires:            expiresAt,
            signingCredentials: creds
        );

        return (new JwtSecurityTokenHandler().WriteToken(jwtToken), expiresAt);
    }
}
