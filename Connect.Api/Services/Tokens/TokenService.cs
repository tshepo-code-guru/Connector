using Connect.Core.Entities;
using Connect.Core.Enums;
using Connect.Core.Interfaces;
using Connect.Core.Models.Tokens;
using Connect.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Connect.Api.Services.Tokens;

public class TokenService(
    ConnectDbContext db,
    PayFastService payFast,
    IOptions<PayFastOptions> payFastOptions) : ITokenService
{
    private readonly PayFastOptions _pfOpts = payFastOptions.Value;

    public async Task<IEnumerable<TokenPackageDto>> GetPackagesAsync(int siteId, CancellationToken ct = default)
    {
        return await db.TokenPackages
            .Where(p => p.SiteId == siteId && p.IsActive)
            .OrderBy(p => p.PriceZAR)
            .Select(p => new TokenPackageDto
            {
                TokenPackageId = p.TokenPackageId,
                Name           = p.Name,
                TokenAmount    = p.TokenAmount,
                PriceZAR       = p.PriceZAR
            })
            .ToListAsync(ct);
    }

    public async Task<InitiatePurchaseResult> InitiatePurchaseAsync(
        int userId, InitiatePurchaseRequest request, CancellationToken ct = default)
    {
        var user = await db.Users.FindAsync([userId], ct)
            ?? throw new InvalidOperationException("User not found.");

        var package = await db.TokenPackages
            .FirstOrDefaultAsync(p => p.TokenPackageId == request.TokenPackageId && p.IsActive, ct)
            ?? throw new InvalidOperationException("Token package not found or inactive.");

        var purchase = new TokenPurchase
        {
            UserId          = userId,
            TokenPackageId  = package.TokenPackageId,
            TokenAmount     = package.TokenAmount,
            AmountPaidZAR   = package.PriceZAR,
            PaymentProvider = PaymentProvider.PayFast,
            Status          = PurchaseStatus.Pending,
            CreatedAt       = DateTime.UtcNow
        };

        db.TokenPurchases.Add(purchase);
        await db.SaveChangesAsync(ct);

        var fields = payFast.BuildPaymentFields(
            purchaseId: purchase.TokenPurchaseId,
            amountZar:  package.PriceZAR,
            itemName:   $"Connect — {package.Name} ({package.TokenAmount} tokens)",
            buyerEmail: user.Email);

        return new InitiatePurchaseResult
        {
            PayFastUrl     = _pfOpts.PayFastUrl,
            FormFields     = fields,
            TokenPurchaseId = purchase.TokenPurchaseId
        };
    }

    public async Task HandleItnAsync(IReadOnlyDictionary<string, string> itnData, CancellationToken ct = default)
    {
        if (!itnData.TryGetValue("m_payment_id", out var purchaseIdStr)
            || !int.TryParse(purchaseIdStr, out var purchaseId))
            throw new InvalidOperationException("ITN missing m_payment_id.");

        var purchase = await db.TokenPurchases
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.TokenPurchaseId == purchaseId, ct)
            ?? throw new InvalidOperationException($"Purchase {purchaseId} not found.");

        // Guard against duplicate ITN delivery
        if (purchase.Status == PurchaseStatus.Completed)
            return;

        var paymentRef = itnData.GetValueOrDefault("pf_payment_id");

        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        try
        {
            // Mark purchase complete
            purchase.Status           = PurchaseStatus.Completed;
            purchase.PaymentReference = paymentRef;
            purchase.CompletedAt      = DateTime.UtcNow;

            // Credit wallet
            var wallet = await db.TokenWallets
                .FirstOrDefaultAsync(w => w.UserId == purchase.UserId, ct)
                ?? throw new InvalidOperationException("Wallet not found.");

            wallet.Balance   += purchase.TokenAmount;
            wallet.UpdatedAt  = DateTime.UtcNow;

            // Write transaction log
            db.TokenTransactions.Add(new TokenTransaction
            {
                UserId          = purchase.UserId,
                Type            = TokenTransactionType.Purchase,
                Amount          = purchase.TokenAmount,
                BalanceAfter    = wallet.Balance,
                RelatedEntityId = purchase.TokenPurchaseId,
                Notes           = $"PayFast ref: {paymentRef}",
                CreatedAt       = DateTime.UtcNow
            });

            await db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }
        catch
        {
            await transaction.RollbackAsync(ct);
            throw;
        }
    }
}
