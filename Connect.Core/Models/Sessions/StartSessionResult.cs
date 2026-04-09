namespace Connect.Core.Models.Sessions;

public class StartSessionResult
{
    public int SessionId { get; set; }
    public string RoomUrl { get; set; } = string.Empty;

    /// <summary>Daily.co meeting token for the viewer — use this to join the room.</summary>
    public string ViewerMeetingToken { get; set; } = string.Empty;

    /// <summary>Daily.co meeting token for the host — sent to the host via a push/socket event.</summary>
    public string HostMeetingToken { get; set; } = string.Empty;

    public int TokenRatePerMinute { get; set; }
    public int ViewerBalance { get; set; }
}
