using System.Security.Claims;
using Connect.Core.Interfaces;
using Connect.Core.Models.Sessions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Connect.Api.Controllers;

[ApiController]
[Route("api/sessions")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class SessionsController(ISessionService sessionService) : ControllerBase
{
    /// <summary>Start a video session with a host.</summary>
    [HttpPost("start")]
    public async Task<IActionResult> Start([FromBody] StartSessionRequest request, CancellationToken ct)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();

        try
        {
            var result = await sessionService.StartAsync(userId.Value, request, ct);
            return Ok(result);
        }
        catch (InvalidOperationException ex) { return BadRequest(new { error = ex.Message }); }
        catch (UnauthorizedAccessException ex) { return Forbid(ex.Message); }
    }

    /// <summary>End an active session. Can be called by either the viewer or the host.</summary>
    [HttpPost("{sessionId:int}/end")]
    public async Task<IActionResult> End(int sessionId, CancellationToken ct)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();

        try
        {
            await sessionService.EndAsync(sessionId, userId.Value, ct);
            return Ok(new { message = "Session ended." });
        }
        catch (InvalidOperationException ex)  { return BadRequest(new { error = ex.Message }); }
        catch (UnauthorizedAccessException ex) { return Forbid(ex.Message); }
    }

    /// <summary>
    /// Ends the current session and immediately starts a new one with a random available host.
    /// Returns 200 with the new session if a host was found, or 200 with shuffled:false if none available.
    /// </summary>
    [HttpPost("{sessionId:int}/shuffle")]
    public async Task<IActionResult> Shuffle(int sessionId, CancellationToken ct)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();

        try
        {
            var result = await sessionService.ShuffleAsync(sessionId, userId.Value, ct);
            return result is null
                ? Ok(new { shuffled = false })
                : Ok(new { shuffled = true, sessionId = result.SessionId, roomUrl = result.RoomUrl, viewerToken = result.ViewerMeetingToken });
        }
        catch (InvalidOperationException ex)  { return BadRequest(new { error = ex.Message }); }
        catch (UnauthorizedAccessException ex) { return Forbid(ex.Message); }
    }

    /// <summary>Get the caller's current active session, if any.</summary>
    [HttpGet("active")]
    public async Task<IActionResult> GetActive(CancellationToken ct)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();

        var session = await sessionService.GetActiveAsync(userId.Value, ct);
        return session is null ? NoContent() : Ok(session);
    }

    private int? GetUserId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier)
                 ?? User.FindFirstValue("sub");
        return int.TryParse(claim, out var id) ? id : null;
    }
}
