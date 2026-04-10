using System.Security.Claims;
using Connect.Core.Entities;
using Connect.Core.Enums;
using Connect.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Connect.Api.Controllers;

[ApiController]
[Route("api/tips")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class TipsController(ConnectDbContext db) : ControllerBase
{
    public record SendTipRequest(int HostUserId, int TokensAmount, int? SessionId, string? Message);

    /// <summary>Send a token tip to a host. Deducts from viewer's wallet.</summary>
    [HttpPost]
    public async Task<IActionResult> SendTip([FromBody] SendTipRequest request, CancellationToken ct)
    {
        var viewerId = GetUserId();
        if (viewerId is null) return Unauthorized();

        if (request.TokensAmount <= 0)
            return BadRequest(new { error = "Tip amount must be greater than zero." });

        if (request.TokensAmount > 10_000)
            return BadRequest(new { error = "Tip cannot exceed 10,000 tokens." });

        // Load viewer wallet
        var wallet = await db.TokenWallets
            .FirstOrDefaultAsync(w => w.UserId == viewerId, ct);
        if (wallet is null || wallet.Balance < request.TokensAmount)
            return BadRequest(new { error = "Insufficient token balance." });

        // Validate host
        var host = await db.Users
            .Include(u => u.Profile)
            .FirstOrDefaultAsync(u =>
                u.UserId == request.HostUserId &&
                u.Role == UserRole.Host &&
                u.IsActive, ct);
        if (host is null || host.Profile is null || !host.Profile.IsHostApproved)
            return BadRequest(new { error = "Host not found or not approved." });

        // Find applicable earning rule to determine host's cut
        var rule = await db.PlatformEarningRules
            .Where(r =>
                r.IsActive &&
                r.EffectiveFrom <= DateTime.UtcNow &&
                (r.CountryCode == host.CountryCode || r.CountryCode == null))
            .OrderByDescending(r => r.CountryCode)
            .ThenByDescending(r => r.EffectiveFrom)
            .FirstOrDefaultAsync(ct);

        var hostTokensEarned = rule is null
            ? request.TokensAmount                                                     // no rule: host gets 100%
            : (int)Math.Floor(request.TokensAmount * (rule.HostEarningPct / 100m));

        // Deduct from viewer's wallet
        wallet.Balance -= request.TokensAmount;

        var txn = new TokenTransaction
        {
            UserId          = viewerId.Value,
            Type            = TokenTransactionType.Tip,
            Amount          = -request.TokensAmount,
            BalanceAfter    = wallet.Balance,
            RelatedEntityId = request.HostUserId,
            Notes           = $"Tip to {host.DisplayName}",
            CreatedAt       = DateTime.UtcNow
        };
        db.TokenTransactions.Add(txn);

        // Record the tip
        var tip = new Tip
        {
            TipperId         = viewerId.Value,
            HostId           = request.HostUserId,
            SessionId        = request.SessionId,
            TokensAmount     = request.TokensAmount,
            HostTokensEarned = hostTokensEarned,
            Message          = request.Message?.Trim(),
            IsPaid           = false,
            TippedAt         = DateTime.UtcNow
        };
        db.Tips.Add(tip);

        await db.SaveChangesAsync(ct);

        return Ok(new
        {
            message          = $"Tipped {request.TokensAmount} tokens!",
            newBalance       = wallet.Balance,
            hostTokensEarned
        });
    }

    private int? GetUserId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier)
                 ?? User.FindFirstValue("sub");
        return int.TryParse(claim, out var id) ? id : null;
    }
}
