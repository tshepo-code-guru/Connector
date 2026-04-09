using Connect.Core.Models.Admin;

namespace Connect.Core.Interfaces;

public interface IAdminService
{
    // Photos
    Task<IEnumerable<PendingPhotoDto>> GetPendingPhotosAsync(CancellationToken ct = default);
    Task ApprovePhotoAsync(int photoId, int adminUserId, CancellationToken ct = default);
    Task RejectPhotoAsync(int photoId, int adminUserId, CancellationToken ct = default);

    // Hosts
    Task<IEnumerable<PendingHostDto>> GetPendingHostsAsync(CancellationToken ct = default);
    Task ApproveHostAsync(int userId, int adminUserId, CancellationToken ct = default);
    Task RejectHostAsync(int userId, int adminUserId, string? notes, CancellationToken ct = default);
}
