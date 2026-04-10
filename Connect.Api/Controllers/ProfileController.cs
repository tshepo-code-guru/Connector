using System.Security.Claims;
using Connect.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Connect.Api.Controllers;

[ApiController]
[Route("api/profile")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class ProfileController(ConnectDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken ct)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();

        var user = await db.Users
            .Include(u => u.Profile)
            .FirstOrDefaultAsync(u => u.UserId == userId, ct);

        if (user is null) return NotFound();

        return Ok(new
        {
            user.UserId,
            user.DisplayName,
            user.Email,
            user.IsAnonymous,
            Role = user.Role.ToString(),
            Bio  = user.Profile?.Bio,
            TokenRatePerMinute = user.Profile?.TokenRatePerMinute ?? 0,
            IsHostApproved     = user.Profile?.IsHostApproved ?? false
        });
    }

    [HttpGet("photos")]
    public async Task<IActionResult> GetPhotos(CancellationToken ct)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();

        var photos = await db.UserPhotos
            .Where(p => p.UserId == userId)
            .OrderBy(p => p.SortOrder)
            .Select(p => new { p.UserPhotoId, p.ImageUrl, p.IsProfilePhoto, p.IsApproved, p.SortOrder })
            .ToListAsync(ct);

        return Ok(photos);
    }

    /// <summary>
    /// Lightweight presence ping — call every 60 s while the user is active.
    /// Sets LastSeenAt so the browse page can show online/offline dots.
    /// </summary>
    [HttpPost("heartbeat")]
    public async Task<IActionResult> Heartbeat(CancellationToken ct)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();

        await db.Users
            .Where(u => u.UserId == userId)
            .ExecuteUpdateAsync(s => s.SetProperty(u => u.LastSeenAt, DateTime.UtcNow), ct);

        return Ok();
    }

    public record UpdateDisplayNameRequest(string DisplayName);

    [HttpPut("display-name")]
    public async Task<IActionResult> UpdateDisplayName(
        [FromBody] UpdateDisplayNameRequest request, CancellationToken ct)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();

        var name = request.DisplayName?.Trim();
        if (string.IsNullOrWhiteSpace(name) || name.Length > 50)
            return BadRequest(new { error = "Display name must be between 1 and 50 characters." });

        await db.Users
            .Where(u => u.UserId == userId)
            .ExecuteUpdateAsync(s => s.SetProperty(u => u.DisplayName, name), ct);

        return Ok(new { displayName = name });
    }

    [HttpPut("anonymous")]
    public async Task<IActionResult> SetAnonymous([FromBody] bool isAnonymous, CancellationToken ct)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();

        await db.Users
            .Where(u => u.UserId == userId)
            .ExecuteUpdateAsync(s => s.SetProperty(u => u.IsAnonymous, isAnonymous), ct);

        return Ok(new { isAnonymous });
    }

    [HttpGet("wallet")]
    public async Task<IActionResult> GetWallet(CancellationToken ct)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();

        var wallet = await db.TokenWallets
            .FirstOrDefaultAsync(w => w.UserId == userId, ct);

        return Ok(new { Balance = wallet?.Balance ?? 0 });
    }

    private int? GetUserId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier)
                 ?? User.FindFirstValue("sub");
        return int.TryParse(claim, out var id) ? id : null;
    }
}
