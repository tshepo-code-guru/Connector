namespace Connect.Api.Services.Tokens;

public class PayFastOptions
{
    public const string Section = "PayFast";

    public string MerchantId { get; set; } = string.Empty;
    public string MerchantKey { get; set; } = string.Empty;
    public string PassPhrase { get; set; } = string.Empty;

    /// <summary>Base URL of Connect.Api — PayFast will POST the ITN here.</summary>
    public string NotifyUrl { get; set; } = string.Empty;

    /// <summary>Base URL of Connect.Web — PayFast redirects the user here after payment.</summary>
    public string ReturnUrl { get; set; } = string.Empty;
    public string CancelUrl { get; set; } = string.Empty;

    public bool Sandbox { get; set; } = true;

    public string PayFastUrl => Sandbox
        ? "https://sandbox.payfast.co.za/eng/process"
        : "https://www.payfast.co.za/eng/process";
}
