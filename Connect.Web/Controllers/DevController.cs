using Connect.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Connect.Web.Controllers;

/// <summary>
/// DEV ONLY — bypasses OAuth for quick local testing.
/// All actions return 404 when not in Development.
/// </summary>
public class DevController(ApiClient api, IWebHostEnvironment env) : ConnectController(api)
{
    private IActionResult? DevGuard()
        => env.IsDevelopment() ? null : NotFound();

    // GET /Dev
    public async Task<IActionResult> Index()
    {
        if (DevGuard() is { } g) return g;

        var users = await Api.GetDevUsersAsync();
        ViewBag.Users  = users.Data ?? [];
        ViewBag.ApiError = users.Success ? null : users.Error;
        return View();
    }

    // POST /Dev/LoginAs/{id}
    [HttpPost]
    public async Task<IActionResult> LoginAs(int id)
    {
        if (DevGuard() is { } g) return g;

        var result = await Api.DevLoginAsync(id);
        if (!result.Success || result.Data is null)
            return Json(new { success = false, error = result.Error });

        HttpContext.Session.SetString("jwt",         result.Data.AccessToken);
        HttpContext.Session.SetString("userId",      result.Data.UserId.ToString());
        HttpContext.Session.SetString("displayName", result.Data.DisplayName);
        HttpContext.Session.SetString("role",        result.Data.Role);

        var redirect = result.Data.RequiresOnboarding ? "/Onboarding" : "/Browse";
        return Json(new { success = true, redirect });
    }

    // GET /Dev/Check
    [HttpGet]
    public async Task<IActionResult> Check()
    {
        if (DevGuard() is { } g) return g;
        var sessionToken = HttpContext.Session.GetString("jwt");
        var result = await Api.CheckAuthAsync();
        return Json(new
        {
            sessionHasToken = !string.IsNullOrEmpty(sessionToken),
            sessionTokenLen = sessionToken?.Length,
            apiTokenSet     = !string.IsNullOrEmpty(Api.Token),
            apiSays         = result.Data
        });
    }

    // POST /Dev/AddTokens?userId=X&amount=Y
    [HttpPost]
    public async Task<IActionResult> AddTokens(int userId, int amount = 500)
    {
        if (DevGuard() is { } g) return g;

        var result = await Api.DevAddTokensAsync(userId, amount);
        return Json(new { success = result.Success, data = result.Data, error = result.Error });
    }
}
