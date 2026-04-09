namespace Connect.Api.Services.Storage;

public class R2Options
{
    public const string Section = "R2";

    public string AccountId { get; set; } = string.Empty;
    public string AccessKeyId { get; set; } = string.Empty;
    public string SecretAccessKey { get; set; } = string.Empty;
    public string BucketName { get; set; } = string.Empty;

    /// <summary>Public base URL for the bucket (e.g. https://pub-xxx.r2.dev or custom domain).</summary>
    public string PublicBaseUrl { get; set; } = string.Empty;

    public string ServiceUrl => $"https://{AccountId}.r2.cloudflarestorage.com";
}
