using Connect.Core.Enums;
using Connect.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Connect.Api.Controllers;

[ApiController]
[Route("api/browse")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class BrowseController(ConnectDbContext db) : ControllerBase
{
    /// <summary>Returns approved hosts with profile info and optional profile photo.</summary>
    [HttpGet("hosts")]
    public async Task<IActionResult> GetHosts(CancellationToken ct)
    {
        var onlineThreshold = DateTime.UtcNow.AddMinutes(-2);

        var hosts = await db.UserProfiles
            .Where(p =>
                p.IsHostApproved &&
                p.User.Role == UserRole.Host &&
                p.User.IsActive)
            .OrderBy(p => p.User.DisplayName)
            .Select(p => new
            {
                p.User.UserId,
                p.User.DisplayName,
                p.Bio,
                p.TokenRatePerMinute,
                ProfilePhotoUrl = p.User.Photos
                    .Where(ph => ph.IsProfilePhoto && ph.IsApproved)
                    .Select(ph => ph.ImageUrl)
                    .FirstOrDefault(),
                IsOnline    = p.User.LastSeenAt != null && p.User.LastSeenAt >= onlineThreshold,
                IsInSession = p.User.HostSessions.Any(s => s.Status == SessionStatus.Active)
            })
            .ToListAsync(ct);

        return Ok(hosts);
    }
}
