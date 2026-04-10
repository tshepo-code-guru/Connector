using Connect.Core.Entities;
using Connect.Core.Enums;
using Connect.Core.Interfaces;
using Connect.Core.Models.Sessions;
using Connect.Data;
using Microsoft.EntityFrameworkCore;

namespace Connect.Api.Services.Sessions;

public class SessionService(ConnectDbContext db, IVideoService videoService) : ISessionService
{
    private const int DefaultSiteId = 1;

    public async Task<StartSessionResult> StartAsync(
        int viewerUserId, StartSessionRequest request, CancellationToken ct = default)
    {
        // Validate viewer
        var viewer = await db.Users
            .Include(u => u.Wallet)
            .FirstOrDefaultAsync(u => u.UserId == viewerUserId && u.IsActive, ct)
            ?? throw new InvalidOperationException("Viewer not found.");

        if (viewer.Wallet is null || viewer.Wallet.Balance <= 0)
            throw new InvalidOperationException("Insufficient token balance.");

        // Validate host
        var host = await db.Users
            .Include(u => u.Profile)
            .FirstOrDefaultAsync(u =>
                u.UserId == request.HostUserId &&
                u.Role == UserRole.Host &&
                u.IsActive, ct)
            ?? throw new InvalidOperationException("Host not found.");

        if (host.Profile is null || !host.Profile.IsHostApproved)
            throw new InvalidOperationException("Host is not approved.");

        var tokenRate = host.Profile.TokenRatePerMinute;

        // Must have enough tokens for at least 1 minute
        if (viewer.Wallet.Balance < tokenRate)
            throw new InvalidOperationException(
                $"Insufficient tokens. This host charges {tokenRate} tokens/min. " +
                $"Your balance is {viewer.Wallet.Balance}.");

        // Ensure viewer is not already in an active session
        var viewerHasActive = await db.Sessions.AnyAsync(s =>
            s.ViewerUserId == viewerUserId && s.Status == SessionStatus.Active, ct);
        if (viewerHasActive)
            throw new InvalidOperationException("You are already in an active session.");

        // Ensure host is not already in an active session
        var hostHasActive = await db.Sessions.AnyAsync(s =>
            s.HostUserId == request.HostUserId && s.Status == SessionStatus.Active, ct);
        if (hostHasActive)
            throw new InvalidOperationException("Host is currently in another session.");

        // Create the session record first to get a SessionId for the room name
        var session = new Session
        {
            SiteId             = DefaultSiteId,
            ViewerUserId       = viewerUserId,
            HostUserId         = request.HostUserId,
            VideoRoomId        = string.Empty, // filled after room creation
            TokenRatePerMinute = tokenRate,
            Status             = SessionStatus.Active,
            StartedAt          = DateTime.UtcNow
        };

        db.Sessions.Add(session);
        await db.SaveChangesAsync(ct);

        // Create Daily.co room — roll back the session row if this fails
        string roomName, roomUrl, viewerToken, hostToken;
        try
        {
            (roomName, roomUrl) = await videoService.CreateRoomAsync(session.SessionId, ct);
            // Store the full URL — room name is the last path segment and can be extracted
            // when needed (DeleteRoom, CreateMeetingToken). This avoids a separate lookup.
            session.VideoRoomId = roomUrl;

            var viewerName = viewer.IsAnonymous ? "Anonymous" : viewer.DisplayName;
        viewerToken = await videoService.CreateMeetingTokenAsync(roomName, viewerUserId,      viewerName, isHost: false, ct);
            hostToken   = await videoService.CreateMeetingTokenAsync(roomName, request.HostUserId, host.DisplayName,   isHost: true,  ct);
        }
        catch
        {
            db.Sessions.Remove(session);
            await db.SaveChangesAsync(CancellationToken.None);
            throw;
        }

        await db.SaveChangesAsync(ct);

        return new StartSessionResult
        {
            SessionId          = session.SessionId,
            RoomUrl            = roomUrl,
            ViewerMeetingToken = viewerToken,
            HostMeetingToken   = hostToken,
            TokenRatePerMinute = tokenRate,
            ViewerBalance      = viewer.Wallet.Balance
        };
    }

    public async Task EndAsync(int sessionId, int requestingUserId, CancellationToken ct = default)
    {
        var session = await db.Sessions
            .FirstOrDefaultAsync(s => s.SessionId == sessionId && s.Status == SessionStatus.Active, ct)
            ?? throw new InvalidOperationException("Active session not found.");

        // Only the viewer or host may end the session
        if (session.ViewerUserId != requestingUserId && session.HostUserId != requestingUserId)
            throw new UnauthorizedAccessException("You are not a participant in this session.");

        var endReason = requestingUserId == session.ViewerUserId
            ? SessionEndReason.UserEnded
            : SessionEndReason.HostEnded;

        await FinaliseSessionAsync(session, endReason, ct);
    }

    public async Task<StartSessionResult?> ShuffleAsync(
        int sessionId, int viewerUserId, CancellationToken ct = default)
    {
        // Load and validate the current session
        var current = await db.Sessions
            .FirstOrDefaultAsync(s =>
                s.SessionId     == sessionId &&
                s.ViewerUserId  == viewerUserId &&
                s.Status        == SessionStatus.Active, ct)
            ?? throw new InvalidOperationException("Active session not found.");

        var currentHostId = current.HostUserId;

        // End the current session before starting a new one
        await FinaliseSessionAsync(current, SessionEndReason.UserEnded, ct);

        // Find a random available host — online in last 2 min, not in a session, not the same host
        var onlineThreshold = DateTime.UtcNow.AddMinutes(-2);

        var availableHostIds = await db.UserProfiles
            .Where(p =>
                p.IsHostApproved &&
                p.User.Role         == UserRole.Host &&
                p.User.IsActive     &&
                p.User.UserId       != currentHostId &&
                p.User.LastSeenAt   != null &&
                p.User.LastSeenAt   >= onlineThreshold &&
                !p.User.HostSessions.Any(s => s.Status == SessionStatus.Active))
            .Select(p => p.UserId)
            .ToListAsync(ct);

        if (availableHostIds.Count == 0)
            return null;   // caller will redirect to browse

        // Pick one at random
        var nextHostId = availableHostIds[Random.Shared.Next(availableHostIds.Count)];

        // Re-use StartAsync for the new session (validates wallet, creates room, mints tokens)
        return await StartAsync(viewerUserId, new StartSessionRequest { HostUserId = nextHostId }, ct);
    }

    public async Task<SessionDto?> GetActiveAsync(int userId, CancellationToken ct = default)
    {
        var row = await db.Sessions
            .Where(s =>
                (s.ViewerUserId == userId || s.HostUserId == userId) &&
                s.Status == SessionStatus.Active)
            .Select(s => new
            {
                s.SessionId, s.ViewerUserId, s.HostUserId,
                HostDisplayName      = s.Host.DisplayName,
                ViewerDisplayName   = s.Viewer.DisplayName,
                ViewerIsAnonymous   = s.Viewer.IsAnonymous,
                s.TokenRatePerMinute, s.TokensSpent,
                s.Status, s.StartedAt, s.EndedAt,
                s.VideoRoomId   // stored as full URL
            })
            .FirstOrDefaultAsync(ct);

        if (row is null) return null;

        var isHost = row.HostUserId == userId;

        // Resolve the full room URL.
        // New sessions store the URL directly; legacy sessions only stored the room name.
        string roomUrl, roomName;
        try
        {
            roomUrl  = await videoService.GetRoomUrlAsync(row.VideoRoomId, ct);
            roomName = roomUrl.Split('/').Last();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Session] Could not resolve room URL for session {row.SessionId}: {ex.Message}");
            return null;   // can't join without a valid URL
        }

        // Generate a fresh Daily.co meeting token for whoever is requesting
        string? meetingToken = null;
        try
        {
            var displayName = isHost
            ? row.HostDisplayName
            : (row.ViewerIsAnonymous ? "Anonymous" : row.ViewerDisplayName);
            meetingToken = await videoService.CreateMeetingTokenAsync(roomName, userId, displayName, isHost, ct);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Session] Failed to generate meeting token for session {row.SessionId}: {ex.Message}");
        }

        return new SessionDto
        {
            SessionId          = row.SessionId,
            ViewerUserId       = row.ViewerUserId,
            HostUserId         = row.HostUserId,
            HostDisplayName    = row.HostDisplayName,
            TokenRatePerMinute = row.TokenRatePerMinute,
            TokensSpent        = row.TokensSpent,
            Status             = row.Status,
            StartedAt          = row.StartedAt,
            EndedAt            = row.EndedAt,
            RoomUrl            = roomUrl,
            MeetingToken       = meetingToken,
            IsHost             = isHost
        };
    }

    /// <summary>
    /// Called internally by SessionService.EndAsync and by the TokenDrainWorker.
    /// Closes the session, writes the HostEarning, and deletes the Daily.co room.
    /// The caller is responsible for any token deductions already applied.
    /// </summary>
    public async Task FinaliseSessionAsync(
        Session session, SessionEndReason reason, CancellationToken ct)
    {
        session.Status    = SessionStatus.Ended;
        session.EndedAt   = DateTime.UtcNow;
        session.EndReason = reason;

        // ── 1. Mark session ended — always save this first ───────────────────
        await db.SaveChangesAsync(ct);

        // ── 2. Clean up the Daily.co room (fire-and-forget) ──────────────────
        // VideoRoomId is stored as the full URL; room name is the last path segment.
        var roomName = session.VideoRoomId.Split('/').Last();
        _ = videoService.DeleteRoomAsync(roomName, CancellationToken.None);

        // ── 3. Record host earnings — separate save so a failure doesn't undo
        //       the session end above ─────────────────────────────────────────
        try
        {
            var userCountry = await db.Users
                .Where(u => u.UserId == session.HostUserId)
                .Select(u => u.CountryCode)
                .FirstOrDefaultAsync(CancellationToken.None) ?? "ZA";

            var rule = await db.PlatformEarningRules
                .Where(r =>
                    r.SiteId == session.SiteId &&
                    r.IsActive &&
                    r.EffectiveFrom <= DateTime.UtcNow &&
                    (r.CountryCode == userCountry || r.CountryCode == null))
                .OrderByDescending(r => r.CountryCode)
                .ThenByDescending(r => r.EffectiveFrom)
                .FirstOrDefaultAsync(CancellationToken.None);

            if (rule is null)
            {
                Console.WriteLine($"[Earnings] No active earning rule found for session {session.SessionId} (country={userCountry}).");
                return;
            }

            var tokensEarned = (int)Math.Floor(session.TokensSpent * (rule.HostEarningPct / 100m));

            db.HostEarnings.Add(new HostEarning
            {
                HostUserId              = session.HostUserId,
                SessionId               = session.SessionId,
                PlatformEarningRuleId   = rule.PlatformEarningRuleId,
                TokensEarned            = tokensEarned,
                EarningRulePctSnapshot  = rule.HostEarningPct,
                IsPaid                  = false,
                CreatedAt               = DateTime.UtcNow
            });

            await db.SaveChangesAsync(CancellationToken.None);
        }
        catch (Exception ex)
        {
            // Log but don't rethrow — session is already ended.
            // The FK constraint name appears in ex.InnerException.Message.
            Console.WriteLine($"[Earnings] Failed to record earnings for session {session.SessionId}: {ex.Message}");
            if (ex.InnerException is not null)
                Console.WriteLine($"[Earnings] Inner: {ex.InnerException.Message}");
        }
    }
}
