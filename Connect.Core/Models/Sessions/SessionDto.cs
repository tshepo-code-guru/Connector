using Connect.Core.Enums;

namespace Connect.Core.Models.Sessions;

public class SessionDto
{
    public int SessionId { get; set; }
    public int ViewerUserId { get; set; }
    public int HostUserId { get; set; }
    public string HostDisplayName { get; set; } = string.Empty;
    public int TokenRatePerMinute { get; set; }
    public int TokensSpent { get; set; }
    public SessionStatus Status { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }

    // Populated by GetActiveAsync — lets the caller join the room directly
    public string? RoomUrl      { get; set; }
    public string? MeetingToken { get; set; }
    public bool    IsHost       { get; set; }
}
