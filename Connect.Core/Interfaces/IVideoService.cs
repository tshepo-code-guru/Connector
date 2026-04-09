namespace Connect.Core.Interfaces;

public interface IVideoService
{
    Task<(string RoomName, string RoomUrl)> CreateRoomAsync(int sessionId, CancellationToken ct = default);
    Task<string> CreateMeetingTokenAsync(string roomName, int userId, string userName, bool isHost, CancellationToken ct = default);
    Task DeleteRoomAsync(string roomName, CancellationToken ct = default);
    Task DeleteRecordingAsync(string recordingId, CancellationToken ct = default);
    /// <summary>
    /// Returns the full Daily.co room URL for a given room name.
    /// If roomNameOrUrl is already a URL (contains "://") it is returned as-is.
    /// Otherwise the room is fetched from the Daily.co API.
    /// </summary>
    Task<string> GetRoomUrlAsync(string roomNameOrUrl, CancellationToken ct = default);
}
