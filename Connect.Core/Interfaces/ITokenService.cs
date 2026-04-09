using Connect.Core.Models.Tokens;

namespace Connect.Core.Interfaces;

public interface ITokenService
{
    Task<IEnumerable<TokenPackageDto>> GetPackagesAsync(int siteId, CancellationToken ct = default);
    Task<InitiatePurchaseResult> InitiatePurchaseAsync(int userId, InitiatePurchaseRequest request, CancellationToken ct = default);
    Task HandleItnAsync(IReadOnlyDictionary<string, string> itnData, CancellationToken ct = default);
}
