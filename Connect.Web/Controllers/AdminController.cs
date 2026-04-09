using Connect.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Connect.Web.Controllers;

public class AdminController(ApiClient api) : ConnectController(api)
{
    public async Task<IActionResult> Index()
    {
        var guard = RequireAdmin();
        if (guard is not null) return guard;

        var photos      = await Api.GetPendingPhotosAsync();
        var hosts       = await Api.GetPendingHostsAsync();
        var withdrawals = await Api.GetPendingWithdrawalsAsync();

        ViewBag.Photos      = photos.Data      ?? [];
        ViewBag.Hosts       = hosts.Data       ?? [];
        ViewBag.Withdrawals = withdrawals.Data ?? [];
        return View();
    }

    public async Task<IActionResult> GodView([FromQuery] int days = 30)
    {
        var guard = RequireAdmin();
        if (guard is not null) return guard;

        var summary   = await Api.GetAnalyticsSummaryAsync();
        var byRegion  = await Api.GetAnalyticsByRegionAsync();
        var overTime  = await Api.GetSessionsOverTimeAsync(days);
        var topHosts  = await Api.GetTopHostsAsync();

        ViewBag.Summary  = summary.Data;
        ViewBag.ByRegion = byRegion.Data  ?? [];
        ViewBag.OverTime = overTime.Data  ?? [];
        ViewBag.TopHosts = topHosts.Data  ?? [];
        ViewBag.Days     = days;
        return View();
    }

    [HttpPost] public async Task<IActionResult> ApprovePhoto(int id)     => Json(new { success = (await Api.ApprovePhotoAsync(id)).Success });
    [HttpPost] public async Task<IActionResult> RejectPhoto(int id)      => Json(new { success = (await Api.RejectPhotoAsync(id)).Success });
    [HttpPost] public async Task<IActionResult> ApproveHost(int id)      => Json(new { success = (await Api.ApproveHostAsync(id)).Success });
    [HttpPost] public async Task<IActionResult> RejectHost(int id)       => Json(new { success = (await Api.RejectHostAsync(id)).Success });
    [HttpPost] public async Task<IActionResult> MarkPaid(int id)         => Json(new { success = (await Api.MarkWithdrawalPaidAsync(id)).Success });
    [HttpPost] public async Task<IActionResult> RejectWithdrawal(int id) => Json(new { success = (await Api.RejectWithdrawalAsync(id, null)).Success });
}
