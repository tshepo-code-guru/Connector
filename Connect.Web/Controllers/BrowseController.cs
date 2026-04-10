using Connect.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Connect.Web.Controllers;

public class BrowseController(ApiClient api) : ConnectController(api)
{
    public async Task<IActionResult> Index()
    {
        if (HttpContext.Session.GetString("jwt") is null)
            return RedirectToAction("Login", "Auth");

        var hosts  = await Api.GetHostsAsync();
        var wallet = await Api.GetWalletAsync();

        ViewBag.Balance  = wallet.Data?.Balance ?? 0;
        ViewBag.Role     = HttpContext.Session.GetString("role") ?? "";
        ViewBag.ApiError = hosts.Success ? null : hosts.Error;
        return View(hosts.Data ?? []);
    }

    [HttpPost]
    public async Task<IActionResult> StartSession([FromBody] StartSessionRequest request)
    {
        var result = await Api.StartSessionAsync(request.HostUserId);
        return result.Success
            ? Json(new { success = true, sessionId = result.Data!.SessionId, viewerToken = result.Data.ViewerMeetingToken, roomUrl = result.Data.RoomUrl, hostUserId = request.HostUserId })
            : Json(new { success = false, error = result.Error });
    }

    /// <summary>Presence ping — called by JS every 60 s while any user is on the page.</summary>
    [HttpPost]
    public async Task<IActionResult> Heartbeat()
    {
        await Api.HeartbeatAsync();
        return Ok();
    }

    /// <summary>Returns the live host list for client-side polling (viewers refresh every 30 s).</summary>
    [HttpGet]
    public async Task<IActionResult> Hosts()
    {
        var result = await Api.GetHostsAsync();
        return result.Success ? Json(result.Data) : StatusCode(500);
    }
}

public record StartSessionRequest(int HostUserId);
