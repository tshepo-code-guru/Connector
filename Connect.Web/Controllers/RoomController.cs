using Connect.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Connect.Web.Controllers;

public class RoomController(ApiClient api) : ConnectController(api)
{
    /// <summary>
    /// Renders the video room.
    /// Works for both viewer (token from StartSession) and host (token from ActiveSession poll).
    /// </summary>
    public IActionResult Index(int sessionId, string token, string roomUrl, int hostUserId = 0)
    {
        if (HttpContext.Session.GetString("jwt") is null)
            return RedirectToAction("Login", "Auth");

        ViewBag.SessionId  = sessionId;
        ViewBag.Token      = token;
        ViewBag.RoomUrl    = roomUrl;
        ViewBag.HostUserId = hostUserId;   // 0 for hosts joining their own session
        return View();
    }

    /// <summary>
    /// Polled by hosts on the Browse page every 5 s.
    /// Returns active session details including a fresh Daily.co meeting token.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> ActiveSession()
    {
        var result = await Api.GetActiveSessionAsync();
        if (!result.Success || result.Data is null)
            return Json(new { found = false });

        var s = result.Data;
        return Json(new
        {
            found     = true,
            sessionId = s.SessionId,
            token     = s.MeetingToken,
            roomUrl   = s.RoomUrl,
            isHost    = s.IsHost
        });
    }

    [HttpPost]
    public async Task<IActionResult> End([FromBody] EndSessionRequest request)
    {
        var result = await Api.EndSessionAsync(request.SessionId);
        return result.Success
            ? Json(new { success = true })
            : Json(new { success = false, error = result.Error });
    }

    /// <summary>
    /// Called by navigator.sendBeacon on page close — fire-and-forget, no response needed.
    /// sendBeacon sends Content-Type: text/plain so we read the body manually.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> EndBeacon()
    {
        try
        {
            using var reader = new System.IO.StreamReader(Request.Body);
            var body         = await reader.ReadToEndAsync();
            var req          = System.Text.Json.JsonSerializer.Deserialize<EndSessionRequest>(
                                   body,
                                   new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (req is not null)
                await Api.EndSessionAsync(req.SessionId);
        }
        catch { /* swallow — browser doesn't wait for this response */ }

        return Ok();
    }

    [HttpPost]
    public async Task<IActionResult> Shuffle([FromBody] EndSessionRequest request)
    {
        var result = await Api.ShuffleSessionAsync(request.SessionId);
        if (!result.Success)
            return Json(new { shuffled = false, error = result.Error });

        var d = result.Data!;
        return Json(new { shuffled = d.Shuffled, sessionId = d.SessionId, roomUrl = d.RoomUrl, viewerToken = d.ViewerToken });
    }
}

public record EndSessionRequest(int SessionId);
