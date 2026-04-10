using System.Security.Claims;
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
    /// <summary>Returns a single host's public profile.</summary>
    [HttpGet("hosts/{hostId:int}")]
    public async Task<IActionResult> GetHost(int hostId, CancellationToken ct)
    {
        var viewerIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier)
                       ?? User.FindFirstValue("sub");
        int.TryParse(viewerIdStr, out var viewerId);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var onlineThreshold = DateTime.UtcNow.AddMinutes(-2);

        var raw = await db.UserProfiles
            .Where(p =>
                p.UserId == hostId &&
                p.IsHostApproved &&
                p.User.Role == UserRole.Host &&
                p.User.IsActive)
            .Select(p => new
            {
                p.User.UserId,
                p.User.DisplayName,
                p.User.DateOfBirth,
                p.Bio,
                p.TokenRatePerMinute,
                Photos = p.User.Photos
                    .Where(ph => ph.IsApproved)
                    .OrderBy(ph => ph.IsProfilePhoto ? 0 : 1)
                    .ThenBy(ph => ph.SortOrder)
                    .Select(ph => ph.ImageUrl)
                    .ToList(),
                FollowerCount = p.User.Followers.Count,
                IsFollowed    = viewerId > 0 && p.User.Followers.Any(f => f.FollowerId == viewerId),
                IsOnline      = p.User.LastSeenAt != null && p.User.LastSeenAt >= onlineThreshold,
                IsInSession   = p.User.HostSessions.Any(s => s.Status == SessionStatus.Active)
            })
            .FirstOrDefaultAsync(ct);

        if (raw is null) return NotFound(new { error = "Host not found." });

        return Ok(new
        {
            raw.UserId,
            raw.DisplayName,
            Age = today.Year - raw.DateOfBirth.Year -
                  (today < raw.DateOfBirth.AddYears(today.Year - raw.DateOfBirth.Year) ? 1 : 0),
            raw.Bio,
            raw.TokenRatePerMinute,
            ProfilePhotoUrl = raw.Photos.FirstOrDefault(),
            raw.Photos,
            raw.FollowerCount,
            raw.IsFollowed,
            raw.IsOnline,
            raw.IsInSession
        });
    }

    /// <summary>Returns approved hosts with profile info, follow status, and follower count.</summary>
    [HttpGet("hosts")]
    public async Task<IActionResult> GetHosts(CancellationToken ct)
    {
        var viewerIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier)
                       ?? User.FindFirstValue("sub");
        int.TryParse(viewerIdStr, out var viewerId);

        var onlineThreshold = DateTime.UtcNow.AddMinutes(-2);
        var today           = DateOnly.FromDateTime(DateTime.UtcNow);

        // Load the viewer's follow list once for efficient lookup
        var followedHostIds = viewerId > 0
            ? await db.UserFollows
                .Where(f => f.FollowerId == viewerId)
                .Select(f => f.FollowedId)
                .ToHashSetAsync(ct)
            : [];

        var raw = await db.UserProfiles
            .Where(p =>
                p.IsHostApproved &&
                p.User.Role == UserRole.Host &&
                p.User.IsActive)
            .OrderBy(p => p.User.DisplayName)
            .Select(p => new
            {
                p.User.UserId,
                p.User.DisplayName,
                p.User.DateOfBirth,
                p.Bio,
                p.TokenRatePerMinute,
                Photos = p.User.Photos
                    .Where(ph => ph.IsApproved)
                    .OrderBy(ph => ph.IsProfilePhoto ? 0 : 1)
                    .ThenBy(ph => ph.SortOrder)
                    .Select(ph => ph.ImageUrl)
                    .ToList(),
                FollowerCount = p.User.Followers.Count,
                IsOnline    = p.User.LastSeenAt != null && p.User.LastSeenAt >= onlineThreshold,
                IsInSession = p.User.HostSessions.Any(s => s.Status == SessionStatus.Active)
            })
            .ToListAsync(ct);

        // Calculate age in .NET (not translatable to SQL)
        var hosts = raw.Select(h => new
        {
            h.UserId,
            h.DisplayName,
            Age = today.Year - h.DateOfBirth.Year -
                  (today < h.DateOfBirth.AddYears(today.Year - h.DateOfBirth.Year) ? 1 : 0),
            h.Bio,
            h.TokenRatePerMinute,
            ProfilePhotoUrl = h.Photos.FirstOrDefault(),
            h.Photos,
            h.FollowerCount,
            IsFollowed  = followedHostIds.Contains(h.UserId),
            h.IsOnline,
            h.IsInSession
        });

        return Ok(hosts);
    }
}
