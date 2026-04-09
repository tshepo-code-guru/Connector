using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Connect.Core.Entities;
using Connect.Core.Enums;
using Connect.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Connect.Api.Services.Video;

namespace Connect.Api.Controllers;

/// <summary>
/// Receives Daily.co webhook events for recording lifecycle.
/// Daily.co docs: https://docs.daily.co/reference/rest-api/webhooks
/// </summary>
[ApiController]
[Route("api/recordings")]
public class RecordingController(ConnectDbContext db, IOptions<DailyCoOptions> options) : ControllerBase
{
    private readonly DailyCoOptions _opts = options.Value;

    /// <summary>Daily.co webhook endpoint — receives recording events.</summary>
    [HttpPost("webhook")]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> Webhook(CancellationToken ct)
    {
        var body = await ReadBodyAsync();
        if (!VerifySignature(body)) return Unauthorized();

        using var doc   = JsonDocument.Parse(body);
        var root        = doc.RootElement;
        var eventType   = root.GetProperty("action").GetString();
        var properties  = root.GetProperty("properties");

        return eventType switch
        {
            "recording.started"  => await HandleStarted(properties, ct),
            "recording.stopped"  => await HandleStopped(properties, ct),
            "recording.ready"    => await HandleReady(properties, ct),
            "recording.error"    => await HandleError(properties, ct),
            _                    => Ok()
        };
    }

    private async Task<IActionResult> HandleStarted(JsonElement props, CancellationToken ct)
    {
        var roomName    = props.GetProperty("room_name").GetString() ?? "";
        var recordingId = props.GetProperty("recording_id").GetString();

        var session = await db.Sessions
            .FirstOrDefaultAsync(s => s.VideoRoomId == roomName, ct);

        if (session is null) return Ok();

        db.SessionRecordings.Add(new SessionRecording
        {
            SessionId   = session.SessionId,
            VideoRoomId = roomName,
            RecordingId = recordingId,
            Status      = RecordingStatus.Pending,
            CreatedAt   = DateTime.UtcNow,
            ExpiresAt   = DateTime.UtcNow.AddDays(_opts.RecordingRetentionDays)
        });

        await db.SaveChangesAsync(ct);
        return Ok();
    }

    private async Task<IActionResult> HandleStopped(JsonElement props, CancellationToken ct)
    {
        var recordingId = props.GetProperty("recording_id").GetString();
        var duration    = props.TryGetProperty("duration", out var d) ? (int?)d.GetInt32() : null;

        var recording = await db.SessionRecordings
            .FirstOrDefaultAsync(r => r.RecordingId == recordingId, ct);

        if (recording is null) return Ok();

        recording.DurationSeconds = duration;
        await db.SaveChangesAsync(ct);
        return Ok();
    }

    private async Task<IActionResult> HandleReady(JsonElement props, CancellationToken ct)
    {
        var recordingId  = props.GetProperty("recording_id").GetString();
        var downloadUrl  = props.TryGetProperty("download_url", out var u) ? u.GetString() : null;
        var fileSizeBytes = props.TryGetProperty("file_size_bytes", out var s) ? (long?)s.GetInt64() : null;

        var recording = await db.SessionRecordings
            .FirstOrDefaultAsync(r => r.RecordingId == recordingId, ct);

        if (recording is null) return Ok();

        recording.Status        = RecordingStatus.Available;
        recording.RecordingUrl  = downloadUrl;
        recording.FileSizeBytes = fileSizeBytes;

        await db.SaveChangesAsync(ct);
        return Ok();
    }

    private async Task<IActionResult> HandleError(JsonElement props, CancellationToken ct)
    {
        var recordingId = props.TryGetProperty("recording_id", out var r) ? r.GetString() : null;
        if (recordingId is null) return Ok();

        var recording = await db.SessionRecordings
            .FirstOrDefaultAsync(r => r.RecordingId == recordingId, ct);

        if (recording is null) return Ok();

        recording.Status = RecordingStatus.Failed;
        await db.SaveChangesAsync(ct);
        return Ok();
    }

    // ── Admin: list recordings for a session ──────────────────────────────────

    [HttpGet("session/{sessionId:int}")]
    [Microsoft.AspNetCore.Authorization.Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> GetForSession(int sessionId, CancellationToken ct)
    {
        var recordings = await db.SessionRecordings
            .Where(r => r.SessionId == sessionId)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new
            {
                r.SessionRecordingId,
                r.SessionId,
                r.RecordingId,
                r.RecordingUrl,
                Status = r.Status.ToString(),
                r.DurationSeconds,
                r.FileSizeBytes,
                r.CreatedAt,
                r.ExpiresAt
            })
            .ToListAsync(ct);

        return Ok(recordings);
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    private async Task<string> ReadBodyAsync()
    {
        Request.EnableBuffering();
        using var reader = new StreamReader(Request.Body, Encoding.UTF8, leaveOpen: true);
        var body = await reader.ReadToEndAsync();
        Request.Body.Position = 0;
        return body;
    }

    private bool VerifySignature(string body)
    {
        if (string.IsNullOrEmpty(_opts.WebhookSecret)) return true; // skip in dev if not configured

        if (!Request.Headers.TryGetValue("x-webhook-signature", out var sigHeader))
            return false;

        var expected = Convert.ToHexString(
            HMACSHA256.HashData(Encoding.UTF8.GetBytes(_opts.WebhookSecret), Encoding.UTF8.GetBytes(body))
        ).ToLowerInvariant();

        return string.Equals(sigHeader.ToString(), $"sha256={expected}", StringComparison.OrdinalIgnoreCase);
    }
}
