using Connect.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Connect.Web.Controllers;

public class TokensController(ApiClient api) : ConnectController(api)
{
    public async Task<IActionResult> Index()
    {
        if (HttpContext.Session.GetString("jwt") is null)
            return RedirectToAction("Login", "Auth");

        var packages = await Api.GetPackagesAsync();
        var wallet   = await Api.GetWalletAsync();
        ViewBag.Balance = wallet.Data?.Balance ?? 0;
        return View(packages.Data ?? []);
    }

    [HttpPost]
    public async Task<IActionResult> Buy([FromBody] BuyRequest request)
    {
        var result = await Api.InitiatePurchaseAsync(request.PackageId);
        return result.Success
            ? Json(new { success = true, payFastUrl = result.Data!.PayFastUrl, formFields = result.Data.FormFields })
            : Json(new { success = false, error = result.Error });
    }

    [HttpGet]
    public async Task<IActionResult> Balance()
    {
        var wallet = await Api.GetWalletAsync();
        return Json(new { balance = wallet.Data?.Balance ?? 0 });
    }

    public IActionResult Success() => View();
    public IActionResult Cancel()  => RedirectToAction("Index");
}

public record BuyRequest(int PackageId);
