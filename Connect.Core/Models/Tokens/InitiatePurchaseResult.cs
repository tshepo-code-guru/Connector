namespace Connect.Core.Models.Tokens;

public class InitiatePurchaseResult
{
    /// <summary>The URL the client should POST the PayFast form to.</summary>
    public string PayFastUrl { get; set; } = string.Empty;

    /// <summary>Key/value fields the client must include in the PayFast form POST.</summary>
    public Dictionary<string, string> FormFields { get; set; } = [];

    public int TokenPurchaseId { get; set; }
}
