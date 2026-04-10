using System.Security.Claims;
using Connect.Core.Entities;
using Connect.Core.Enums;
using Connect.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Connect.Api.Controllers;

[ApiController]
[Route("api/follows")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class FollowsController(ConnectDbContext db) : ControllerBase
{
    /// <summary>Returns the list of host IDs the current user follows.</summary>
    [HttpGet]
    public async Task<IActionResult> GetFollows(CancellationToken ct)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();

        var follows = await db.UserFollows
            .Where(f => f.FollowerId == userId)
            .Select(f => f.FollowedId)
            .ToListAsync(ct);

        return Ok(follows);
    }

    /// <summary>Follow a host.</summary>
    [HttpPost("{hostId:int}")]
    public async Task<IActionResult> Follow(int hostId, CancellationToken ct)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();
        if (userId == hostId) return BadRequest(new { error = "You cannot follow yourself." });

        var hostExists = await db.Users.AnyAsync(u =>
            u.UserId == hostId && u.Role == UserRole.Host && u.IsActive, ct);
        if (!hostExists) return NotFound(new { error = "Host not found." });

        var already = await db.UserFollows.AnyAsync(f =>
            f.FollowerId == userId && f.FollowedId == hostId, ct);
        if (already) return Ok(new { message = "Already following." });

        db.UserFollows.Add(new UserFollow
        {
            FollowerId = userId.Value,
            FollowedId = hostId,
            FollowedAt = DateTime.UtcNow
        });

        await db.SaveChangesAsync(ct);
        return Ok(new { message = "Followed." });
    }

    /// <summary>Unfollow a host.</summary>
    [HttpDelete("{hostId:int}")]
    public async Task<IActionResult> Unfollow(int hostId, CancellationToken ct)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();

        var follow = await db.UserFollows
            .FirstOrDefaultAsync(f => f.FollowerId == userId && f.FollowedId == hostId, ct);

        if (follow is null) return Ok(new { message = "Not following." });

        db.UserFollows.Remove(follow);
        await db.SaveChangesAsync(ct);
        return Ok(new { message = "Unfollowed." });
    }

    private int? GetUserId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier)
                 ?? User.FindFirstValue("sub");
        return int.TryParse(claim, out var id) ? id : null;
    }
}
