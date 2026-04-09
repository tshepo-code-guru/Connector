using Connect.Core.Entities;
using Connect.Core.Enums;
using Connect.Data;
using Microsoft.EntityFrameworkCore;

namespace Connect.Worker.Workers;

/// <summary>
/// Runs every 30 seconds. For each active session, calculates how many tokens
/// should have been spent based on elapsed time and drains them from the viewer's wallet.
/// Ends sessions where the wallet hits zero.
/// </summary>
public class TokenDrainWorker(IServiceScopeFactory scopeFactory, ILogger<TokenDrainWorker> logger)
    : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(30);

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        logger.LogInformation("TokenDrainWorker started.");

        while (!ct.IsCancellationRequested)
        {
            await Task.Delay(Interval, ct);

            try
            {
                await DrainActiveSessionsAsync(ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Error during token drain cycle.");
            }
        }
    }

    private async Task DrainActiveSessionsAsync(CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ConnectDbContext>();

        var activeSessions = await db.Sessions
            .Where(s => s.Status == SessionStatus.Active)
            .Include(s => s.Viewer).ThenInclude(v => v.Wallet)
            .ToListAsync(ct);

        if (activeSessions.Count == 0)
            return;

        logger.LogDebug("Draining {Count} active session(s).", activeSessions.Count);

        foreach (var session in activeSessions)
        {
            try
            {
                await DrainSessionAsync(db, session, ct);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error draining session {SessionId}.", session.SessionId);
            }
        }
    }

    private async Task DrainSessionAsync(ConnectDbContext db, Session session, CancellationToken ct)
    {
        var wallet = session.Viewer?.Wallet;
        if (wallet is null)
        {
            logger.LogWarning("Session {SessionId} has no viewer wallet — ending.", session.SessionId);
            await EndSessionAsync(db, session, SessionEndReason.TokensDepleted, ct);
            return;
        }

        var elapsedMinutes   = (DateTime.UtcNow - session.StartedAt).TotalMinutes;
        var expectedSpend    = (int)Math.Floor(elapsedMinutes * session.TokenRatePerMinute);
        var tokensToDeduct   = expectedSpend - session.TokensSpent;

        if (tokensToDeduct <= 0)
            return;

        await using var tx = await db.Database.BeginTransactionAsync(ct);
        try
        {
            if (wallet.Balance <= 0)
            {
                await EndSessionAsync(db, session, SessionEndReason.TokensDepleted, ct);
                await tx.CommitAsync(ct);
                return;
            }

            // Clamp deduction to available balance
            var actualDeduction = Math.Min(tokensToDeduct, wallet.Balance);

            wallet.Balance      -= actualDeduction;
            wallet.UpdatedAt     = DateTime.UtcNow;
            session.TokensSpent += actualDeduction;

            db.TokenTransactions.Add(new TokenTransaction
            {
                UserId          = session.ViewerUserId,
                Type            = TokenTransactionType.SessionSpend,
                Amount          = -actualDeduction,
                BalanceAfter    = wallet.Balance,
                RelatedEntityId = session.SessionId,
                CreatedAt       = DateTime.UtcNow
            });

            await db.SaveChangesAsync(ct);

            // End session if wallet is now empty
            if (wallet.Balance == 0)
                await EndSessionAsync(db, session, SessionEndReason.TokensDepleted, ct);

            await tx.CommitAsync(ct);

            logger.LogDebug(
                "Session {SessionId}: drained {Tokens} tokens. Wallet balance: {Balance}.",
                session.SessionId, actualDeduction, wallet.Balance);
        }
        catch
        {
            await tx.RollbackAsync(ct);
            throw;
        }
    }

    private static async Task EndSessionAsync(
        ConnectDbContext db, Session session, SessionEndReason reason, CancellationToken ct)
    {
        session.Status    = SessionStatus.Ended;
        session.EndedAt   = DateTime.UtcNow;
        session.EndReason = reason;

        // Resolve earning rule
        var userCountry = await db.Users
            .Where(u => u.UserId == session.HostUserId)
            .Select(u => u.CountryCode)
            .FirstOrDefaultAsync(ct) ?? "ZA";

        var rule = await db.PlatformEarningRules
            .Where(r =>
                r.SiteId == session.SiteId &&
                r.IsActive &&
                r.EffectiveFrom <= DateTime.UtcNow &&
                (r.CountryCode == userCountry || r.CountryCode == null))
            .OrderByDescending(r => r.CountryCode)
            .ThenByDescending(r => r.EffectiveFrom)
            .FirstOrDefaultAsync(ct);

        if (rule is not null)
        {
            var tokensEarned = (int)Math.Floor(session.TokensSpent * (rule.HostEarningPct / 100m));

            db.HostEarnings.Add(new HostEarning
            {
                HostUserId             = session.HostUserId,
                SessionId              = session.SessionId,
                PlatformEarningRuleId  = rule.PlatformEarningRuleId,
                TokensEarned           = tokensEarned,
                EarningRulePctSnapshot = rule.HostEarningPct,
                IsPaid                 = false,
                CreatedAt              = DateTime.UtcNow
            });
        }

        await db.SaveChangesAsync(ct);
    }
}
