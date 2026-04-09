namespace Connect.Api.Services.Video;

public class DailyCoOptions
{
    public const string Section = "DailyCo";

    public string ApiKey { get; set; } = string.Empty;

    /// <summary>How long a created room stays open in seconds. Default 4 hours.</summary>
    public int RoomExpirySeconds { get; set; } = 14_400;

    /// <summary>How long a meeting token is valid in seconds. Default 4 hours.</summary>
    public int TokenExpirySeconds { get; set; } = 14_400;

    /// <summary>Enable cloud recording for all sessions.</summary>
    public bool EnableRecording { get; set; } = true;

    /// <summary>Days to retain recordings before the cleanup worker deletes them.</summary>
    public int RecordingRetentionDays { get; set; } = 90;

    /// <summary>Webhook secret for verifying Daily.co webhook POST signatures.</summary>
    public string WebhookSecret { get; set; } = string.Empty;
}
