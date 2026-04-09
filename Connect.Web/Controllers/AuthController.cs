using Connect.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Connect.Web.Controllers;

public class AuthController(ApiClient api, IConfiguration config) : Controller
{
    private readonly string _cookieName = config["Auth:CookieName"] ?? "connect_token";

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (HttpContext.Session.GetString("jwt") is not null)
            return Redirect(returnUrl ?? "/");

        ViewBag.ReturnUrl      = returnUrl;
        ViewBag.GoogleClientId = config["Auth:Google:ClientId"];
        ViewBag.FacebookAppId  = config["Auth:Facebook:AppId"];
        ViewBag.AppleClientId  = config["Auth:Apple:ClientId"];
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Google([FromBody] OAuthTokenRequest request)
        => await HandleOAuth(await api.AuthGoogleAsync(request.Token));

    [HttpPost]
    public async Task<IActionResult> Apple([FromBody] OAuthTokenRequest request)
        => await HandleOAuth(await api.AuthAppleAsync(request.Token));

    [HttpPost]
    public async Task<IActionResult> Facebook([FromBody] OAuthTokenRequest request)
        => await HandleOAuth(await api.AuthFacebookAsync(request.Token));

    [HttpPost]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }

    private Task<IActionResult> HandleOAuth(ApiResponse<AuthResult> result)
    {
        if (!result.Success || result.Data is null)
            return Task.FromResult<IActionResult>(Json(new { success = false, error = result.Error }));

        HttpContext.Session.SetString("jwt",         result.Data.AccessToken);
        HttpContext.Session.SetString("userId",      result.Data.UserId.ToString());
        HttpContext.Session.SetString("displayName", result.Data.DisplayName);
        HttpContext.Session.SetString("role",        result.Data.Role);

        var redirect = result.Data.RequiresOnboarding ? "/Onboarding" : "/";
        return Task.FromResult<IActionResult>(Json(new { success = true, redirect }));
    }
}

public record OAuthTokenRequest(string Token);
