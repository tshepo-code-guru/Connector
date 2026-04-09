using System.Security.Claims;
using Connect.Core.Interfaces;
using Connect.Core.Models.Earnings;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Connect.Api.Controllers;

[ApiController]
[Route("api/earnings")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class EarningsController(IEarningsService earningsService) : ControllerBase
{
    // ── Host: summary ─────────────────────────────────────────────────────────

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary(CancellationToken ct)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();
        return Ok(await earningsService.GetSummaryAsync(userId.Value, ct));
    }

    // ── Host: bank accounts ───────────────────────────────────────────────────

    [HttpPost("bank-accounts")]
    public async Task<IActionResult> AddBankAccount([FromBody] AddBankAccountRequest request, CancellationToken ct)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();

        try
        {
            var id = await earningsService.AddBankAccountAsync(userId.Value, request, ct);
            return Ok(new { hostBankAccountId = id });
        }
        catch (InvalidOperationException ex) { return BadRequest(new { error = ex.Message }); }
    }

    [HttpDelete("bank-accounts/{bankAccountId:int}")]
    public async Task<IActionResult> DeleteBankAccount(int bankAccountId, CancellationToken ct)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();

        try
        {
            await earningsService.DeleteBankAccountAsync(userId.Value, bankAccountId, ct);
            return Ok(new { message = "Bank account removed." });
        }
        catch (InvalidOperationException ex) { return BadRequest(new { error = ex.Message }); }
    }

    // ── Host: withdrawals ─────────────────────────────────────────────────────

    [HttpGet("withdrawals")]
    public async Task<IActionResult> GetWithdrawals(CancellationToken ct)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();
        return Ok(await earningsService.GetWithdrawalsAsync(userId.Value, ct));
    }

    [HttpPost("withdrawals")]
    public async Task<IActionResult> RequestWithdrawal([FromBody] RequestWithdrawalRequest request, CancellationToken ct)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();

        try
        {
            var id = await earningsService.RequestWithdrawalAsync(userId.Value, request, ct);
            return Ok(new { withdrawalRequestId = id, message = "Withdrawal request submitted." });
        }
        catch (InvalidOperationException ex) { return BadRequest(new { error = ex.Message }); }
    }

    // ── Admin: withdrawal management ──────────────────────────────────────────

    [HttpGet("admin/withdrawals/pending")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> GetPendingWithdrawals(CancellationToken ct)
        => Ok(await earningsService.GetPendingWithdrawalsAsync(ct));

    [HttpPost("admin/withdrawals/{id:int}/paid")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> MarkPaid(int id, CancellationToken ct)
    {
        var adminId = GetUserId();
        if (adminId is null) return Unauthorized();

        try
        {
            await earningsService.MarkWithdrawalPaidAsync(id, adminId.Value, ct);
            return Ok(new { message = "Withdrawal marked as paid." });
        }
        catch (InvalidOperationException ex) { return BadRequest(new { error = ex.Message }); }
    }

    [HttpPost("admin/withdrawals/{id:int}/reject")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> RejectWithdrawal(
        int id, [FromBody] RejectWithdrawalRequest? request, CancellationToken ct)
    {
        var adminId = GetUserId();
        if (adminId is null) return Unauthorized();

        try
        {
            await earningsService.RejectWithdrawalAsync(id, adminId.Value, request?.Notes, ct);
            return Ok(new { message = "Withdrawal rejected." });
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

public record RejectWithdrawalRequest(string? Notes);
