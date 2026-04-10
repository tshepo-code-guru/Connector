using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Connect.Web.Services;

/// <summary>
/// Typed HTTP client that proxies all calls to Connect.Api.
/// Set Token before making calls — controllers read it from HttpContext.Session.
/// </summary>
public class ApiClient
{
    private readonly HttpClient _http;

    /// <summary>Set this from the controller: api.Token = HttpContext.Session.GetString("jwt");</summary>
    public string? Token { get; set; }

    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public ApiClient(HttpClient http)
    {
        _http = http;
    }

    // ── Auth ──────────────────────────────────────────────────────────────────

    public Task<ApiResponse<AuthResult>> AuthGoogleAsync(string idToken)
        => PostAsync<AuthResult>("/api/auth/google", new { token = idToken });

    public Task<ApiResponse<AuthResult>> AuthAppleAsync(string idToken)
        => PostAsync<AuthResult>("/api/auth/apple", new { token = idToken });

    public Task<ApiResponse<AuthResult>> AuthFacebookAsync(string accessToken)
        => PostAsync<AuthResult>("/api/auth/facebook", new { token = accessToken });

    // ── Onboarding ────────────────────────────────────────────────────────────

    public Task<ApiResponse> CompleteOnboardingAsync(object request)
        => PostAsync("/api/onboarding/complete", request);

    public Task<ApiResponse> UploadPhotoAsync(Stream stream, string contentType, bool isProfilePhoto)
        => UploadFileAsync($"/api/onboarding/photos?isProfilePhoto={isProfilePhoto}", stream, contentType, "file");

    public Task<ApiResponse> DeletePhotoAsync(int photoId)
        => DeleteAsync($"/api/onboarding/photos/{photoId}");

    public Task<ApiResponse> ApplyForHostAsync(object request)
        => PostAsync("/api/onboarding/host/apply", request);

    public Task<ApiResponse> UploadIdDocumentAsync(Stream stream, string contentType)
        => UploadFileAsync("/api/onboarding/host/id-document", stream, contentType, "file");

    // ── Tokens ────────────────────────────────────────────────────────────────

    public Task<ApiResponse<List<TokenPackageDto>>> GetPackagesAsync()
        => GetAsync<List<TokenPackageDto>>("/api/tokens/packages");

    public Task<ApiResponse<PurchaseResult>> InitiatePurchaseAsync(int packageId)
        => PostAsync<PurchaseResult>("/api/tokens/purchase", new { tokenPackageId = packageId });

    public Task<ApiResponse<WalletDto>> GetWalletAsync()
        => GetAsync<WalletDto>("/api/profile/wallet");

    public Task<ApiResponse> HeartbeatAsync()
        => PostAsync("/api/profile/heartbeat", null);

    public Task<ApiResponse> UpdateDisplayNameAsync(string displayName)
        => PostAsync("/api/profile/display-name", new { displayName }, HttpMethod.Put);

    public Task<ApiResponse> SetAnonymousAsync(bool isAnonymous)
        => PostAsync("/api/profile/anonymous", isAnonymous, HttpMethod.Put);

    // ── Browse ────────────────────────────────────────────────────────────────

    public Task<ApiResponse<List<HostCardDto>>> GetHostsAsync()
        => GetAsync<List<HostCardDto>>("/api/browse/hosts");

    public Task<ApiResponse<HostCardDto>> GetHostAsync(int hostId)
        => GetAsync<HostCardDto>($"/api/browse/hosts/{hostId}");

    // ── Sessions ──────────────────────────────────────────────────────────────

    public Task<ApiResponse<SessionResult>> StartSessionAsync(int hostUserId)
        => PostAsync<SessionResult>("/api/sessions/start", new { hostUserId });

    public Task<ApiResponse> EndSessionAsync(int sessionId)
        => PostAsync($"/api/sessions/{sessionId}/end", null);

    public Task<ApiResponse<ShuffleResult>> ShuffleSessionAsync(int sessionId)
        => PostAsync<ShuffleResult>($"/api/sessions/{sessionId}/shuffle", null);

    public Task<ApiResponse<SessionDto>> GetActiveSessionAsync()
        => GetAsync<SessionDto>("/api/sessions/active");

    // ── Profile ───────────────────────────────────────────────────────────────

    public Task<ApiResponse<ProfileDto>> GetProfileAsync()
        => GetAsync<ProfileDto>("/api/profile");

    public Task<ApiResponse<List<PhotoDto>>> GetPhotosAsync()
        => GetAsync<List<PhotoDto>>("/api/profile/photos");

    // ── Follows ───────────────────────────────────────────────────────────────

    public Task<ApiResponse<List<int>>> GetFollowsAsync()
        => GetAsync<List<int>>("/api/follows");

    public Task<ApiResponse> FollowHostAsync(int hostId)
        => PostAsync($"/api/follows/{hostId}", null);

    public Task<ApiResponse> UnfollowHostAsync(int hostId)
        => DeleteAsync($"/api/follows/{hostId}");

    // ── Tips ──────────────────────────────────────────────────────────────────

    public Task<ApiResponse<TipResult>> SendTipAsync(int hostUserId, int tokensAmount, int? sessionId, string? message)
        => PostAsync<TipResult>("/api/tips", new { hostUserId, tokensAmount, sessionId, message });

    // ── Host earnings ─────────────────────────────────────────────────────────

    public Task<ApiResponse<EarningsSummaryDto>> GetEarningsSummaryAsync()
        => GetAsync<EarningsSummaryDto>("/api/earnings/summary");

    public Task<ApiResponse<List<WithdrawalDto>>> GetWithdrawalsAsync()
        => GetAsync<List<WithdrawalDto>>("/api/earnings/withdrawals");

    public Task<ApiResponse> AddBankAccountAsync(object request)
        => PostAsync("/api/earnings/bank-accounts", request);

    public Task<ApiResponse> RequestWithdrawalAsync(object request)
        => PostAsync("/api/earnings/withdrawals", request);

    // ── Admin ─────────────────────────────────────────────────────────────────

    public Task<ApiResponse<List<PendingPhotoDto>>> GetPendingPhotosAsync()
        => GetAsync<List<PendingPhotoDto>>("/api/admin/photos/pending");

    public Task<ApiResponse> ApprovePhotoAsync(int photoId)
        => PostAsync($"/api/admin/photos/{photoId}/approve", null);

    public Task<ApiResponse> RejectPhotoAsync(int photoId)
        => DeleteAsync($"/api/admin/photos/{photoId}/reject");

    public Task<ApiResponse<List<PendingHostDto>>> GetPendingHostsAsync()
        => GetAsync<List<PendingHostDto>>("/api/admin/hosts/pending");

    public Task<ApiResponse> ApproveHostAsync(int userId)
        => PostAsync($"/api/admin/hosts/{userId}/approve", null);

    public Task<ApiResponse> RejectHostAsync(int userId, string? notes = null)
        => PostAsync($"/api/admin/hosts/{userId}/reject", new { notes });

    public Task<ApiResponse<List<WithdrawalDto>>> GetPendingWithdrawalsAsync()
        => GetAsync<List<WithdrawalDto>>("/api/earnings/admin/withdrawals/pending");

    public Task<ApiResponse> MarkWithdrawalPaidAsync(int id)
        => PostAsync($"/api/earnings/admin/withdrawals/{id}/paid", null);

    public Task<ApiResponse> RejectWithdrawalAsync(int id, string? notes)
        => PostAsync($"/api/earnings/admin/withdrawals/{id}/reject", new { notes });

    // ── Dev helpers (Development only) ───────────────────────────────────────

    public Task<ApiResponse<List<DevUserDto>>> GetDevUsersAsync()
        => GetAsync<List<DevUserDto>>("/api/dev/users");

    public Task<ApiResponse<AuthResult>> DevLoginAsync(int userId)
        => PostAsync<AuthResult>($"/api/dev/login/{userId}", null);

    public Task<ApiResponse<DevTokenResult>> DevAddTokensAsync(int userId, int amount)
        => PostAsync<DevTokenResult>($"/api/dev/tokens/{userId}?amount={amount}", null);

    public Task<ApiResponse<object>> CheckAuthAsync()
        => GetAsync<object>("/api/dev/check");

    // ── Analytics (Admin God View) ────────────────────────────────────────────

    public Task<ApiResponse<AnalyticsSummaryDto>> GetAnalyticsSummaryAsync()
        => GetAsync<AnalyticsSummaryDto>("/api/analytics/summary");

    public Task<ApiResponse<List<RegionStatDto>>> GetAnalyticsByRegionAsync()
        => GetAsync<List<RegionStatDto>>("/api/analytics/by-region");

    public Task<ApiResponse<List<SessionOverTimeDto>>> GetSessionsOverTimeAsync(int days = 30)
        => GetAsync<List<SessionOverTimeDto>>($"/api/analytics/sessions-over-time?days={days}");

    public Task<ApiResponse<List<TopHostDto>>> GetTopHostsAsync()
        => GetAsync<List<TopHostDto>>("/api/analytics/top-hosts");

    // ── HTTP helpers ──────────────────────────────────────────────────────────

    private async Task<ApiResponse<T>> GetAsync<T>(string path)
    {
        try
        {
            using var req = new HttpRequestMessage(HttpMethod.Get, path);
            AttachToken(req);
            var response = await _http.SendAsync(req);
            return await ParseAsync<T>(response);
        }
        catch (Exception ex)
        {
            return new ApiResponse<T> { Success = false, Error = $"API unreachable: {ex.Message}" };
        }
    }

    private async Task<ApiResponse<T>> PostAsync<T>(string path, object? body)
    {
        try
        {
            using var req = new HttpRequestMessage(HttpMethod.Post, path);
            AttachToken(req);
            if (body is not null) req.Content = Serialize(body);
            var response = await _http.SendAsync(req);
            return await ParseAsync<T>(response);
        }
        catch (Exception ex)
        {
            return new ApiResponse<T> { Success = false, Error = $"API unreachable: {ex.Message}" };
        }
    }

    private async Task<ApiResponse> PostAsync(string path, object? body)
    {
        try
        {
            using var req = new HttpRequestMessage(HttpMethod.Post, path);
            AttachToken(req);
            if (body is not null) req.Content = Serialize(body);
            var response = await _http.SendAsync(req);
            return await ParseBaseAsync(response);
        }
        catch (Exception ex)
        {
            return new ApiResponse { Success = false, Error = $"API unreachable: {ex.Message}" };
        }
    }

    private async Task<ApiResponse> PostAsync(string path, object? body, HttpMethod method)
    {
        try
        {
            using var req = new HttpRequestMessage(method, path);
            AttachToken(req);
            if (body is not null) req.Content = Serialize(body);
            var response = await _http.SendAsync(req);
            return await ParseBaseAsync(response);
        }
        catch (Exception ex)
        {
            return new ApiResponse { Success = false, Error = $"API unreachable: {ex.Message}" };
        }
    }

    private async Task<ApiResponse> DeleteAsync(string path)
    {
        try
        {
            using var req = new HttpRequestMessage(HttpMethod.Delete, path);
            AttachToken(req);
            var response = await _http.SendAsync(req);
            return await ParseBaseAsync(response);
        }
        catch (Exception ex)
        {
            return new ApiResponse { Success = false, Error = $"API unreachable: {ex.Message}" };
        }
    }

    private async Task<ApiResponse> UploadFileAsync(string path, Stream stream, string contentType, string fieldName)
    {
        try
        {
            using var req  = new HttpRequestMessage(HttpMethod.Post, path);
            AttachToken(req);
            var form        = new MultipartFormDataContent();
            var fileContent = new StreamContent(stream);
            fileContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);
            form.Add(fileContent, fieldName, $"upload.{contentType.Split('/')[1]}");
            req.Content = form;
            var response = await _http.SendAsync(req);
            return await ParseBaseAsync(response);
        }
        catch (Exception ex)
        {
            return new ApiResponse { Success = false, Error = $"API unreachable: {ex.Message}" };
        }
    }

    private void AttachToken(HttpRequestMessage req)
    {
        if (!string.IsNullOrEmpty(Token))
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", Token);
    }

    private static StringContent Serialize(object body)
        => new(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

    private static async Task<ApiResponse<T>> ParseAsync<T>(HttpResponseMessage response)
    {
        var json = await response.Content.ReadAsStringAsync();
        if (response.IsSuccessStatusCode)
        {
            var data = JsonSerializer.Deserialize<T>(json, JsonOpts);
            return new ApiResponse<T> { Success = true, Data = data };
        }
        var error = TryExtractError(json, response.StatusCode);
        return new ApiResponse<T> { Success = false, Error = error };
    }

    private static async Task<ApiResponse> ParseBaseAsync(HttpResponseMessage response)
    {
        var json  = await response.Content.ReadAsStringAsync();
        var error = response.IsSuccessStatusCode ? null : TryExtractError(json, response.StatusCode);
        return new ApiResponse { Success = response.IsSuccessStatusCode, Error = error };
    }

    private static string TryExtractError(string json, System.Net.HttpStatusCode status)
    {
        try
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            // Our own error format
            if (root.TryGetProperty("error", out var e) && e.GetString() is { } msg)
                return $"[{(int)status}] {msg}";
            // ASP.NET ProblemDetails format
            if (root.TryGetProperty("detail", out var d) && d.GetString() is { } detail)
                return $"[{(int)status}] {detail}";
            if (root.TryGetProperty("title", out var t) && t.GetString() is { } title)
                return $"[{(int)status}] {title}";
        }
        catch { }
        return $"[{(int)status}] An error occurred.";
    }
}

// ── Response wrapper ─────────────────────────────────────────────────────────

public class ApiResponse
{
    public bool   Success { get; set; }
    public string? Error  { get; set; }
}

public class ApiResponse<T> : ApiResponse
{
    public T? Data { get; set; }
}

// ── DTOs used in Web views ────────────────────────────────────────────────────

public record AuthResult(
    string AccessToken, DateTime ExpiresAt, int UserId,
    string DisplayName, string Role, bool RequiresOnboarding);

public record TokenPackageDto(int TokenPackageId, string Name, int TokenAmount, decimal PriceZAR);
public record PurchaseResult(string PayFastUrl, Dictionary<string, string> FormFields, int TokenPurchaseId);
public record WalletDto(int Balance);
public record HostCardDto(int UserId, string DisplayName, int Age, string? Bio, int TokenRatePerMinute, string? ProfilePhotoUrl, List<string> Photos, int FollowerCount = 0, bool IsFollowed = false, bool IsOnline = false, bool IsInSession = false);
public record TipResult(string Message, int NewBalance, int HostTokensEarned);
public record ShuffleResult(bool Shuffled, int? SessionId, string? RoomUrl, string? ViewerToken);
public record SessionResult(int SessionId, string RoomUrl, string ViewerMeetingToken, string HostMeetingToken, int TokenRatePerMinute, int ViewerBalance);
public record SessionDto(int SessionId, int ViewerUserId, int HostUserId, string HostDisplayName, int TokenRatePerMinute, int TokensSpent, string Status, DateTime StartedAt, string? RoomUrl, string? MeetingToken, bool IsHost);
public record ProfileDto(int UserId, string DisplayName, string Email, bool IsAnonymous, string Role, string? Bio, int TokenRatePerMinute, bool IsHostApproved);
public record PhotoDto(int UserPhotoId, string ImageUrl, bool IsProfilePhoto, bool IsApproved, byte SortOrder);
public record EarningsSummaryDto(int TotalTokensEarned, int UnpaidTokens, int PaidTokens, List<EarningDto> RecentEarnings);
public record EarningDto(int HostEarningId, int? SessionId, int TokensEarned, decimal EarningRulePct, bool IsPaid, DateTime CreatedAt, string Source = "Session");
public record WithdrawalDto(int WithdrawalRequestId, decimal AmountZAR, string Status, string BankName, string AccountHolder, DateTime CreatedAt, DateTime? PaidAt);
public record PendingPhotoDto(int UserPhotoId, int UserId, string UserDisplayName, string ImageUrl, bool IsProfilePhoto, DateTime UploadedAt);
public record PendingHostDto(int UserId, string DisplayName, string Email, string CountryCode, string? Bio, int TokenRatePerMinute, string? IdDocumentUrl, DateTime AppliedAt);
public record DevUserDto(int UserId, string DisplayName, string Email, string Role, string CountryCode, bool AgeVerifiedSelf);
public record DevTokenResult(int UserId, int NewBalance, int Credited);
public record AnalyticsSummaryDto(int TotalUsers, int TotalHosts, int TotalSessions, int ActiveSessions, int SessionsToday, int SessionsWeek, int SessionsMonth, long TokensSpentTotal, long TokensSpentMonth, double TotalWithdrawnZar);
public record RegionStatDto(string CountryCode, int UserCount, int SessionCount, long TokensSpent);
public record SessionOverTimeDto(string Date, int Count, long TokensSpent);
public record TopHostDto(int HostUserId, string DisplayName, string CountryCode, int SessionCount, long TokensEarned);
