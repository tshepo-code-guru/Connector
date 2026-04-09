using System.Security.Claims;
using Connect.Core.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Connect.Api.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Policy = "AdminOnly")]
public class AdminController(IAdminService adminService) : ControllerBase
{
    // ── Photos ────────────────────────────────────────────────────────────────

    [HttpGet("photos/pending")]
    public async Task<IActionResult> GetPendingPhotos(CancellationToken ct)
        => Ok(await adminService.GetPendingPhotosAsync(ct));

    [HttpPost("photos/{photoId:int}/approve")]
    public async Task<IActionResult> ApprovePhoto(int photoId, CancellationToken ct)
    {
        var adminId = GetUserId();
        if (adminId is null) return Unauthorized();

        try
        {
            await adminService.ApprovePhotoAsync(photoId, adminId.Value, ct);
            return Ok(new { message = "Photo approved." });
        }
        catch (InvalidOperationException ex) { return BadRequest(new { error = ex.Message }); }
    }

    [HttpDelete("photos/{photoId:int}/reject")]
    public async Task<IActionResult> RejectPhoto(int photoId, CancellationToken ct)
    {
        var adminId = GetUserId();
        if (adminId is null) return Unauthorized();

        try
        {
            await adminService.RejectPhotoAsync(photoId, adminId.Value, ct);
            return Ok(new { message = "Photo rejected and removed." });
        }
        catch (InvalidOperationException ex) { return BadRequest(new { error = ex.Message }); }
    }

    // ── Hosts ─────────────────────────────────────────────────────────────────

    [HttpGet("hosts/pending")]
    public async Task<IActionResult> GetPendingHosts(CancellationToken ct)
        => Ok(await adminService.GetPendingHostsAsync(ct));

    [HttpPost("hosts/{userId:int}/approve")]
    public async Task<IActionResult> ApproveHost(int userId, CancellationToken ct)
    {
        var adminId = GetUserId();
        if (adminId is null) return Unauthorized();

        try
        {
            await adminService.ApproveHostAsync(userId, adminId.Value, ct);
            return Ok(new { message = "Host approved." });
        }
        catch (InvalidOperationException ex) { return BadRequest(new { error = ex.Message }); }
    }

    [HttpPost("hosts/{userId:int}/reject")]
    public async Task<IActionResult> RejectHost(int userId, [FromBody] RejectHostRequest? request, CancellationToken ct)
    {
        var adminId = GetUserId();
        if (adminId is null) return Unauthorized();

        try
        {
            await adminService.RejectHostAsync(userId, adminId.Value, request?.Notes, ct);
            return Ok(new { message = "Host application rejected." });
        }
        catch (InvalidOperationException ex) { return BadRequest(new { error = ex.Message }); }
    }

    private int? GetUserId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier)
                 ?? User.FindFirstValue("sub");
        return int.TryParse(claim, out var id) ? id : null;
    }
}

public record RejectHostRequest(string? Notes);
