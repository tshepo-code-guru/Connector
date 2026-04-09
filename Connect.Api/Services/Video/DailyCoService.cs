using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Connect.Core.Interfaces;
using Microsoft.Extensions.Options;

namespace Connect.Api.Services.Video;

public class DailyCoService(IOptions<DailyCoOptions> options, IHttpClientFactory httpClientFactory) : IVideoService
{
    private const string BaseUrl = "https://api.daily.co/v1";
    private readonly DailyCoOptions _opts = options.Value;

    public async Task<(string RoomName, string RoomUrl)> CreateRoomAsync(int sessionId, CancellationToken ct = default)
    {
        var expiry   = DateTimeOffset.UtcNow.AddSeconds(_opts.RoomExpirySeconds).ToUnixTimeSeconds();
        var roomName = $"connect-{sessionId}-{Guid.NewGuid():N}";

        // Build properties dict so enable_recording is omitted entirely when not enabled.
        // Daily.co rejects the string "none" — the field must simply be absent.
        var props = new Dictionary<string, object>
        {
            ["exp"]                = expiry,
            ["enable_screenshare"] = false,
            ["enable_prejoin_ui"]  = false   // skip the camera/mic test screen
        };
        if (_opts.EnableRecording)
            props["enable_recording"] = "cloud";

        var body = new { name = roomName, privacy = "private", properties = props };

        var response = await PostAsync<DailyCoRoomResponse>("/rooms", body, ct);
        return (response.Name, response.Url);
    }

    public async Task<string> CreateMeetingTokenAsync(
        string roomName, int userId, string userName, bool isHost, CancellationToken ct = default)
    {
        var expiry = DateTimeOffset.UtcNow.AddSeconds(_opts.TokenExpirySeconds).ToUnixTimeSeconds();

        var body = new
        {
            properties = new
            {
                room_name = roomName,
                user_id   = userId.ToString(),
                user_name = userName,           // pre-fills the name prompt in Daily.co UI
                exp       = expiry,
                is_owner  = isHost
            }
        };

        var response = await PostAsync<DailyCoTokenResponse>("/meeting-tokens", body, ct);
        return response.Token;
    }

    public async Task DeleteRoomAsync(string roomName, CancellationToken ct = default)
    {
        var client = CreateClient();
        await client.DeleteAsync($"{BaseUrl}/rooms/{roomName}", ct);
    }

    public async Task DeleteRecordingAsync(string recordingId, CancellationToken ct = default)
    {
        var client   = CreateClient();
        var response = await client.DeleteAsync($"{BaseUrl}/recordings/{recordingId}", ct);

        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            throw new InvalidOperationException(
                $"Daily.co DELETE /recordings/{recordingId} returned {(int)response.StatusCode}: {body}");
        }
    }

    public async Task<string> GetRoomUrlAsync(string roomNameOrUrl, CancellationToken ct = default)
    {
        // Already a full URL — nothing to do
        if (roomNameOrUrl.Contains("://"))
            return roomNameOrUrl;

        // Legacy session: VideoRoomId is only the room name.
        // Call Daily.co and extract "url" directly from the JSON so we don't
        // depend on record-deserialization + naming-policy attribute interactions.
        var client   = CreateClient();
        var response = await client.GetAsync($"{BaseUrl}/rooms/{roomNameOrUrl}", ct);
        var json     = await response.Content.ReadAsStringAsync(ct);

        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException(
                $"Daily.co GET /rooms/{roomNameOrUrl} returned {(int)response.StatusCode}: {json}");

        using var doc = JsonDocument.Parse(json);
        if (doc.RootElement.TryGetProperty("url", out var urlElem))
        {
            var url = urlElem.GetString();
            if (!string.IsNullOrEmpty(url))
                return url;
        }

        throw new InvalidOperationException(
            $"Daily.co room '{roomNameOrUrl}' response has no 'url' field. Body: {json}");
    }

    private async Task<T> PostAsync<T>(string path, object body, CancellationToken ct)
    {
        var client  = CreateClient();
        var json    = JsonSerializer.Serialize(body, JsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response     = await client.PostAsync($"{BaseUrl}{path}", content, ct);
        var responseJson = await response.Content.ReadAsStringAsync(ct);

        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException(
                $"Daily.co {path} returned {(int)response.StatusCode}: {responseJson}");

        return JsonSerializer.Deserialize<T>(responseJson, JsonOptions)
            ?? throw new InvalidOperationException($"Failed to deserialize Daily.co response from {path}.");
    }

    private HttpClient CreateClient()
    {
        var client = httpClientFactory.CreateClient("DailyCo");
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", _opts.ApiKey);
        return client;
    }

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    };

    private record DailyCoRoomResponse(
        [property: JsonPropertyName("name")] string Name,
        [property: JsonPropertyName("url")]  string Url);

    private record DailyCoTokenResponse(
        [property: JsonPropertyName("token")] string Token);
}
