namespace Connect.Core.Models.Admin;

public class PendingHostDto
{
    public int UserId { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string CountryCode { get; set; } = string.Empty;
    public string? Bio { get; set; }
    public int TokenRatePerMinute { get; set; }
    public string? IdDocumentUrl { get; set; }
    public DateTime AppliedAt { get; set; }
}
