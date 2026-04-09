using Connect.Core.Models.Sessions;

namespace Connect.Core.Interfaces;

public interface ISessionService
{
    Task<StartSessionResult> StartAsync(int viewerUserId, StartSessionRequest request, CancellationToken ct = default);
    Task EndAsync(int sessionId, int requestingUserId, CancellationToken ct = default);
    Task<StartSessionResult?> ShuffleAsync(int sessionId, int viewerUserId, CancellationToken ct = default);
    Task<SessionDto?> GetActiveAsync(int userId, CancellationToken ct = default);
}
