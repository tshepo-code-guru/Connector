using Connect.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Connect.Web.Controllers;

public class HostController(ApiClient api) : ConnectController(api)
{
    /// <summary>Public host profile — viewable by any logged-in user.</summary>
    public async Task<IActionResult> Profile(int id)
    {
        if (HttpContext.Session.GetString("jwt") is null)
            return RedirectToAction("Login", "Auth");

        var result = await Api.GetHostAsync(id);
        if (!result.Success || result.Data is null)
            return RedirectToAction("Index", "Browse");

        ViewBag.Role = HttpContext.Session.GetString("role") ?? "";
        return View(result.Data);
    }

    public IActionResult Apply()
    {
        if (HttpContext.Session.GetString("jwt") is null)
            return RedirectToAction("Login", "Auth");
        return View();
    }

    public async Task<IActionResult> Earnings()
    {
        if (HttpContext.Session.GetString("jwt") is null)
            return RedirectToAction("Login", "Auth");

        var summary     = await Api.GetEarningsSummaryAsync();
        var withdrawals = await Api.GetWithdrawalsAsync();
        ViewBag.Withdrawals = withdrawals.Data ?? [];
        return View(summary.Data);
    }

    [HttpPost]
    public async Task<IActionResult> AddBankAccount([FromBody] AddBankAccountRequest request)
    {
        var result = await Api.AddBankAccountAsync(request);
        return result.Success
            ? Json(new { success = true })
            : Json(new { success = false, error = result.Error });
    }

    [HttpPost]
    public async Task<IActionResult> RequestWithdrawal([FromBody] WithdrawalRequest request)
    {
        var result = await Api.RequestWithdrawalAsync(request);
        return result.Success
            ? Json(new { success = true })
            : Json(new { success = false, error = result.Error });
    }
}

public record AddBankAccountRequest(string BankName, string AccountHolder, string AccountNumber, string BranchCode, bool IsDefault);
public record WithdrawalRequest(int HostBankAccountId, decimal AmountZAR);
