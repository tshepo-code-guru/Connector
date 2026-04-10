using Connect.Core.Entities;
using Connect.Core.Enums;
using Connect.Core.Interfaces;
using Connect.Core.Models.Earnings;
using Connect.Data;
using Microsoft.EntityFrameworkCore;

namespace Connect.Api.Services.Earnings;

public class EarningsService(ConnectDbContext db) : IEarningsService
{
    // ── Host: summary ─────────────────────────────────────────────────────────

    public async Task<EarningsSummaryDto> GetSummaryAsync(int hostUserId, CancellationToken ct = default)
    {
        var earnings = await db.HostEarnings
            .Where(e => e.HostUserId == hostUserId)
            .OrderByDescending(e => e.CreatedAt)
            .ToListAsync(ct);

        var tips = await db.Tips
            .Where(t => t.HostId == hostUserId)
            .OrderByDescending(t => t.TippedAt)
            .ToListAsync(ct);

        var tipTokensTotal  = tips.Sum(t => t.HostTokensEarned);
        var tipTokensUnpaid = tips.Where(t => !t.IsPaid).Sum(t => t.HostTokensEarned);
        var tipTokensPaid   = tips.Where(t => t.IsPaid).Sum(t => t.HostTokensEarned);

        // Combine session earnings + tip earnings as a unified recent list
        var recentEarnings = earnings.Select(e => new HostEarningDto
        {
            HostEarningId  = e.HostEarningId,
            SessionId      = e.SessionId,
            TokensEarned   = e.TokensEarned,
            EarningRulePct = e.EarningRulePctSnapshot,
            IsPaid         = e.IsPaid,
            CreatedAt      = e.CreatedAt,
            Source         = "Session"
        })
        .Concat(tips.Select(t => new HostEarningDto
        {
            HostEarningId  = t.TipId,
            SessionId      = t.SessionId,
            TokensEarned   = t.HostTokensEarned,
            EarningRulePct = 0,
            IsPaid         = t.IsPaid,
            CreatedAt      = t.TippedAt,
            Source         = "Tip"
        }))
        .OrderByDescending(e => e.CreatedAt)
        .Take(20);

        return new EarningsSummaryDto
        {
            TotalTokensEarned = earnings.Sum(e => e.TokensEarned) + tipTokensTotal,
            UnpaidTokens      = earnings.Where(e => !e.IsPaid).Sum(e => e.TokensEarned) + tipTokensUnpaid,
            PaidTokens        = earnings.Where(e => e.IsPaid).Sum(e => e.TokensEarned) + tipTokensPaid,
            RecentEarnings    = recentEarnings
        };
    }

    // ── Host: bank accounts ───────────────────────────────────────────────────

    public async Task<int> AddBankAccountAsync(
        int hostUserId, AddBankAccountRequest request, CancellationToken ct = default)
    {
        if (request.IsDefault)
        {
            // Demote existing default
            var existing = await db.HostBankAccounts
                .Where(b => b.HostUserId == hostUserId && b.IsDefault)
                .ToListAsync(ct);
            existing.ForEach(b => b.IsDefault = false);
        }

        var account = new HostBankAccount
        {
            HostUserId      = hostUserId,
            BankName        = request.BankName,
            AccountHolder   = request.AccountHolder,
            AccountNumber   = request.AccountNumber,
            BranchCode      = request.BranchCode,
            IsDefault       = request.IsDefault,
            IsVerified      = false,
            CreatedAt       = DateTime.UtcNow
        };

        db.HostBankAccounts.Add(account);
        await db.SaveChangesAsync(ct);
        return account.HostBankAccountId;
    }

    public async Task DeleteBankAccountAsync(int hostUserId, int bankAccountId, CancellationToken ct = default)
    {
        var account = await db.HostBankAccounts
            .FirstOrDefaultAsync(b => b.HostBankAccountId == bankAccountId && b.HostUserId == hostUserId, ct)
            ?? throw new InvalidOperationException("Bank account not found.");

        var hasLinkedWithdrawals = await db.WithdrawalRequests
            .AnyAsync(w => w.HostBankAccountId == bankAccountId &&
                           (w.Status == WithdrawalStatus.Pending || w.Status == WithdrawalStatus.Approved), ct);

        if (hasLinkedWithdrawals)
            throw new InvalidOperationException("Cannot delete a bank account with pending withdrawals.");

        db.HostBankAccounts.Remove(account);
        await db.SaveChangesAsync(ct);
    }

    // ── Host: withdrawal requests ─────────────────────────────────────────────

    public async Task<int> RequestWithdrawalAsync(
        int hostUserId, RequestWithdrawalRequest request, CancellationToken ct = default)
    {
        if (request.AmountZAR <= 0)
            throw new InvalidOperationException("Withdrawal amount must be greater than zero.");

        var bankAccount = await db.HostBankAccounts
            .FirstOrDefaultAsync(b =>
                b.HostBankAccountId == request.HostBankAccountId &&
                b.HostUserId == hostUserId, ct)
            ?? throw new InvalidOperationException("Bank account not found.");

        // Prevent duplicate pending requests
        var hasPending = await db.WithdrawalRequests.AnyAsync(w =>
            w.HostUserId == hostUserId &&
            (w.Status == WithdrawalStatus.Pending || w.Status == WithdrawalStatus.Approved), ct);

        if (hasPending)
            throw new InvalidOperationException("You already have a pending withdrawal request.");

        var withdrawal = new WithdrawalRequest
        {
            HostUserId        = hostUserId,
            HostBankAccountId = request.HostBankAccountId,
            AmountZAR         = request.AmountZAR,
            Status            = WithdrawalStatus.Pending,
            CreatedAt         = DateTime.UtcNow
        };

        db.WithdrawalRequests.Add(withdrawal);
        await db.SaveChangesAsync(ct);
        return withdrawal.WithdrawalRequestId;
    }

    public async Task<IEnumerable<WithdrawalDto>> GetWithdrawalsAsync(int hostUserId, CancellationToken ct = default)
    {
        return await db.WithdrawalRequests
            .Where(w => w.HostUserId == hostUserId)
            .OrderByDescending(w => w.CreatedAt)
            .Select(w => new WithdrawalDto
            {
                WithdrawalRequestId = w.WithdrawalRequestId,
                AmountZAR           = w.AmountZAR,
                Status              = w.Status,
                BankName            = w.BankAccount.BankName,
                AccountHolder       = w.BankAccount.AccountHolder,
                CreatedAt           = w.CreatedAt,
                PaidAt              = w.PaidAt
            })
            .ToListAsync(ct);
    }

    // ── Admin: withdrawal management ──────────────────────────────────────────

    public async Task<IEnumerable<WithdrawalDto>> GetPendingWithdrawalsAsync(CancellationToken ct = default)
    {
        return await db.WithdrawalRequests
            .Where(w => w.Status == WithdrawalStatus.Pending || w.Status == WithdrawalStatus.Approved)
            .OrderBy(w => w.CreatedAt)
            .Select(w => new WithdrawalDto
            {
                WithdrawalRequestId = w.WithdrawalRequestId,
                AmountZAR           = w.AmountZAR,
                Status              = w.Status,
                BankName            = w.BankAccount.BankName,
                AccountHolder       = w.BankAccount.AccountHolder,
                CreatedAt           = w.CreatedAt,
                PaidAt              = w.PaidAt
            })
            .ToListAsync(ct);
    }

    public async Task MarkWithdrawalPaidAsync(
        int withdrawalRequestId, int adminUserId, CancellationToken ct = default)
    {
        var withdrawal = await db.WithdrawalRequests
            .Include(w => w.PaidEarnings)
            .FirstOrDefaultAsync(w => w.WithdrawalRequestId == withdrawalRequestId, ct)
            ?? throw new InvalidOperationException("Withdrawal request not found.");

        if (withdrawal.Status == WithdrawalStatus.Paid)
            throw new InvalidOperationException("Withdrawal already marked as paid.");

        withdrawal.Status           = WithdrawalStatus.Paid;
        withdrawal.ReviewedByUserId = adminUserId;
        withdrawal.ReviewedAt       = DateTime.UtcNow;
        withdrawal.PaidAt           = DateTime.UtcNow;

        // Mark all unpaid session earnings as paid
        var unpaidEarnings = await db.HostEarnings
            .Where(e => e.HostUserId == withdrawal.HostUserId && !e.IsPaid)
            .ToListAsync(ct);

        foreach (var earning in unpaidEarnings)
        {
            earning.IsPaid              = true;
            earning.PaidViaWithdrawalId = withdrawalRequestId;
        }

        // Mark all unpaid tips as paid
        var unpaidTips = await db.Tips
            .Where(t => t.HostId == withdrawal.HostUserId && !t.IsPaid)
            .ToListAsync(ct);

        foreach (var tip in unpaidTips)
            tip.IsPaid = true;

        await db.SaveChangesAsync(ct);
    }

    public async Task RejectWithdrawalAsync(
        int withdrawalRequestId, int adminUserId, string? notes, CancellationToken ct = default)
    {
        var withdrawal = await db.WithdrawalRequests
            .FirstOrDefaultAsync(w => w.WithdrawalRequestId == withdrawalRequestId, ct)
            ?? throw new InvalidOperationException("Withdrawal request not found.");

        withdrawal.Status           = WithdrawalStatus.Rejected;
        withdrawal.ReviewedByUserId = adminUserId;
        withdrawal.ReviewedAt       = DateTime.UtcNow;
        withdrawal.Notes            = notes;

        await db.SaveChangesAsync(ct);
    }
}
