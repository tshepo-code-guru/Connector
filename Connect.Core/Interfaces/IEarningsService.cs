using Connect.Core.Models.Earnings;

namespace Connect.Core.Interfaces;

public interface IEarningsService
{
    Task<EarningsSummaryDto> GetSummaryAsync(int hostUserId, CancellationToken ct = default);
    Task<int> AddBankAccountAsync(int hostUserId, AddBankAccountRequest request, CancellationToken ct = default);
    Task DeleteBankAccountAsync(int hostUserId, int bankAccountId, CancellationToken ct = default);
    Task<int> RequestWithdrawalAsync(int hostUserId, RequestWithdrawalRequest request, CancellationToken ct = default);
    Task<IEnumerable<WithdrawalDto>> GetWithdrawalsAsync(int hostUserId, CancellationToken ct = default);

    // Admin actions
    Task<IEnumerable<WithdrawalDto>> GetPendingWithdrawalsAsync(CancellationToken ct = default);
    Task MarkWithdrawalPaidAsync(int withdrawalRequestId, int adminUserId, CancellationToken ct = default);
    Task RejectWithdrawalAsync(int withdrawalRequestId, int adminUserId, string? notes, CancellationToken ct = default);
}
