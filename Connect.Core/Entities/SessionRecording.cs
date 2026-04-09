using Connect.Core.Enums;

namespace Connect.Core.Entities;

public class SessionRecording
{
    public int SessionRecordingId { get; set; }
    public int SessionId { get; set; }
    public string VideoRoomId { get; set; } = string.Empty;
    public string? RecordingId { get; set; }
    public string? RecordingUrl { get; set; }
    public RecordingStatus Status { get; set; } = RecordingStatus.Pending;
    public int? DurationSeconds { get; set; }
    public long? FileSizeBytes { get; set; }
    public DateTime CreatedAt { get; set; }

    /// <summary>When set, the recording cleanup worker will delete this recording.</summary>
    public DateTime? ExpiresAt { get; set; }

    public Session Session { get; set; } = null!;
}
