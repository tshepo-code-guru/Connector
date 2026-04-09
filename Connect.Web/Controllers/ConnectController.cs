using Connect.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Connect.Web.Controllers;

/// <summary>
/// Base controller for all Connect.Web controllers.
/// Automatically injects the session JWT into ApiClient before every action.
/// </summary>
public abstract class ConnectController(ApiClient api) : Controller
{
    protected readonly ApiClient Api = api;

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        Api.Token = HttpContext.Session.GetString("jwt");
        base.OnActionExecuting(context);
    }

    protected bool IsLoggedIn  => !string.IsNullOrEmpty(Api.Token);
    protected bool IsAdmin     => HttpContext.Session.GetString("role") == "Admin";
    protected bool IsHost      => HttpContext.Session.GetString("role") is "Host" or "Admin";

    protected IActionResult RequireLogin()
        => IsLoggedIn ? null! : RedirectToAction("Login", "Auth");

    protected IActionResult RequireAdmin()
        => IsAdmin ? null! : IsLoggedIn ? Forbid() : RedirectToAction("Login", "Auth");
}
