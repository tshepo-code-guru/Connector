using Connect.Core.Enums;
using Connect.Core.Models.Auth;

namespace Connect.Core.Interfaces;

public interface IAuthService
{
    Task<AuthResult> AuthenticateAsync(OAuthProvider provider, string token, int siteId, CancellationToken ct = default);
}
