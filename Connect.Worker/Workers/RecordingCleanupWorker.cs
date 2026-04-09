using Connect.Core.Enums;
using Connect.Data;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Headers;

namespace Connect.Worker.Workers;

/// <summary>
/// Runs daily. Finds recordings whose ExpiresAt has passed, deletes them from
/// Daily.co cloud storage, then marks them as Deleted in the database.
/// </summary>
public class RecordingCleanupWorker(
    IServiceScopeFactory scopeFactory,
    IHttpClientFactory   httpClientFactory,
    IConfiguration       configuration,
    ILogger<RecordingCleanupWorker> logger)
    : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromHours(24);

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        logger.LogInformation("RecordingCleanupWorker started.");

        while (!ct.IsCancellationRequested)
        {
            await Task.Delay(Interval, ct);

            try
            {
                await CleanupExpiredRecordingsAsync(ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Error during recording cleanup.");
            }
        }
    }

    private async Task CleanupExpiredRecordingsAsync(CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ConnectDbContext>();

        var expired = await db.SessionRecordings
            .Where(r =>
                r.ExpiresAt != null &&
                r.ExpiresAt <= DateTime.UtcNow &&
                r.Status != RecordingStatus.Deleted)
            .ToListAsync(ct);

        if (expired.Count == 0) return;

        logger.LogInformation("Cleaning up {Count} expired recording(s).", expired.Count);

        var apiKey = configuration["DailyCo:ApiKey"];
        var http   = httpClientFactory.CreateClient();
        http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", apiKey);

        foreach (var rec in expired)
        {
            // Delete the recording file from Daily.co cloud storage
            if (!string.IsNullOrEmpty(rec.RecordingId))
            {
                try
                {
                    var response = await http.DeleteAsync(
                        $"https://api.daily.co/v1/recordings/{rec.RecordingId}",
                        CancellationToken.None);

                    if (response.IsSuccessStatusCode)
                        logger.LogInformation("Deleted Daily.co recording {RecordingId}.", rec.RecordingId);
                    else
                    {
                        var body = await response.Content.ReadAsStringAsync(CancellationToken.None);
                        logger.LogWarning(
                            "Daily.co returned {Status} when deleting recording {RecordingId}: {Body}",
                            (int)response.StatusCode, rec.RecordingId, body);
                    }
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Failed to delete Daily.co recording {RecordingId}.", rec.RecordingId);
                }
            }

            // Mark as deleted in DB regardless — we don't want to retry forever on API errors
            rec.Status = RecordingStatus.Deleted;
        }

        await db.SaveChangesAsync(CancellationToken.None);
        logger.LogInformation("Recording cleanup complete — {Count} record(s) marked Deleted.", expired.Count);
    }
}
