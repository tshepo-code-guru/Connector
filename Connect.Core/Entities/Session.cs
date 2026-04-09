using Connect.Core.Enums;

namespace Connect.Core.Entities;

public class Session
{
    public int SessionId { get; set; }
    public int SiteId { get; set; }
    public int ViewerUserId { get; set; }
    public int HostUserId { get; set; }
    public string VideoRoomId { get; set; } = string.Empty;
    public int TokenRatePerMinute { get; set; }
    public int TokensSpent { get; set; }
    public SessionStatus Status { get; set; } = SessionStatus.Active;
    public DateTime StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
    public SessionEndReason? EndReason { get; set; }

    public Site Site { get; set; } = null!;
    public User Viewer { get; set; } = null!;
    public User Host { get; set; } = null!;
    public HostEarning? Earning { get; set; }
}
